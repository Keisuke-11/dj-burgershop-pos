Imports MySql.Data.MySqlClient
Imports System.Collections.Generic
Imports System.Linq

Public Class InventoryService
    Private ReadOnly _hasProductIngredients As Boolean
    Private ReadOnly _hasInventoryBatches As Boolean

    Public Sub New()
        ' Cache existence checks to avoid repeated information_schema hits.
        _hasProductIngredients = modDB.TableExists("product_ingredients")
        _hasInventoryBatches = modDB.TableExists("inventory_batches")
    End Sub

    ''' <summary>
    ''' Validates inventory for an order and returns items that should be removed due to insufficient stock.
    ''' This logic remains manual because the stored procedure doesn't support a "dry run" / validation-only mode.
    ''' </summary>
    Public Function ValidateInventoryForOrder(items As List(Of OrderItem)) As InventoryValidationResult
        Dim result As New InventoryValidationResult()

        ' If schema doesn't support ingredient/batch tracking, don't block POS flow.
        If Not _hasProductIngredients OrElse Not _hasInventoryBatches Then
            result.IsValid = True
            Return result
        End If

        For Each item In items
            ' Get product ingredients
            Dim ingredients = GetProductIngredientsByProductId(item.ProductID)

            ' If no ingredients mapped, skip validation (e.g., bottled drinks)
            If ingredients.Count = 0 Then
                Continue For
            End If

            ' Check if sufficient inventory exists for all ingredients
            Dim insufficientIngredients As New List(Of String)

            For Each ingredient In ingredients
                Dim requiredQuantity = ingredient.QuantityUsed * item.Quantity
                Dim availableQuantity = GetAvailableQuantity(ingredient.IngredientID)

                If availableQuantity < requiredQuantity Then
                    insufficientIngredients.Add($"{ingredient.IngredientName} (need {requiredQuantity:F2} {ingredient.UnitType}, have {availableQuantity:F2})")
                End If
            Next

            ' If any ingredient is insufficient, mark this item for removal
            If insufficientIngredients.Count > 0 Then
                result.ItemsToRemove.Add(item.ProductName)
                Dim detail = $"{item.ProductName} × {item.Quantity}: Insufficient " & String.Join(", ", insufficientIngredients)
                result.RemovedItemDetails.Add(detail)
            End If
        Next

        ' Build warning message if items need to be removed
        If result.ItemsToRemove.Count > 0 Then
            result.IsValid = False
            result.WarningMessage = "The following items have insufficient inventory and will be removed from your order:" & vbCrLf & vbCrLf
            result.WarningMessage &= String.Join(vbCrLf, result.RemovedItemDetails)
        End If

        Return result
    End Function

    ''' <summary>
    ''' Deducts inventory for a completed POS order using the stored procedure.
    ''' </summary>
    Public Function DeductInventoryForOrder(orderID As Integer, items As List(Of OrderItem)) As Boolean
        ' burger_system_schema.sql does not include the stored procedure.
        ' We perform FIFO deduction directly against inventory_batches.
        If Not _hasProductIngredients OrElse Not _hasInventoryBatches Then Return True

        Try
            Using conn As New MySqlConnection(modDB.ConnectionString)
                conn.Open()
                Using tx = conn.BeginTransaction()
                    For Each item In items
                        If item Is Nothing OrElse item.ProductID <= 0 OrElse item.Quantity <= 0 Then Continue For

                        Dim requirements = GetProductIngredientsByProductId(item.ProductID, conn, tx)
                        If requirements.Count = 0 Then Continue For

                        For Each req In requirements
                            Dim remaining As Decimal = req.QuantityUsed * item.Quantity
                            If remaining <= 0 Then Continue For

                            ' FIFO: oldest active batches first
                            Dim batchQuery As String =
                                "SELECT BatchID, StockQuantity " &
                                "FROM inventory_batches " &
                                "WHERE IngredientID = @ingredientID AND BatchStatus = 'Active' AND StockQuantity > 0 " &
                                "ORDER BY PurchaseDate ASC, BatchID ASC"

                            Using batchCmd As New MySqlCommand(batchQuery, conn, tx)
                                batchCmd.Parameters.AddWithValue("@ingredientID", req.IngredientID)
                                Using reader = batchCmd.ExecuteReader()
                                    Dim batches As New List(Of (BatchID As Integer, Stock As Decimal))()
                                    While reader.Read()
                                        batches.Add((Convert.ToInt32(reader("BatchID")), Convert.ToDecimal(reader("StockQuantity"))))
                                    End While
                                    reader.Close()

                                    For Each b In batches
                                        If remaining <= 0 Then Exit For

                                        Dim deduct As Decimal = Math.Min(b.Stock, remaining)
                                        Dim stockAfter As Decimal = b.Stock - deduct

                                        Dim updateQuery As String =
                                            "UPDATE inventory_batches " &
                                            "SET StockQuantity = StockQuantity - @deduct, " &
                                            "    BatchStatus = CASE WHEN (StockQuantity - @deduct) <= 0 THEN 'Depleted' ELSE BatchStatus END " &
                                            "WHERE BatchID = @batchID"

                                        Using updCmd As New MySqlCommand(updateQuery, conn, tx)
                                            updCmd.Parameters.AddWithValue("@deduct", deduct)
                                            updCmd.Parameters.AddWithValue("@batchID", b.BatchID)
                                            updCmd.ExecuteNonQuery()
                                        End Using

                                        ' Log the deduction to inventory_movement
                                        Dim logQuery As String =
                                            "INSERT INTO inventory_movement " &
                                            "(IngredientID, BatchID, ChangeType, QuantityChanged, StockBefore, StockAfter, " &
                                            " UnitType, Reason, Source, OrderID, MovementDate) " &
                                            "VALUES (@ingID, @batchID, 'DEDUCT', @qty, @before, @after, " &
                                            " @unit, @reason, 'POS', @orderID, NOW())"
                                        Using logCmd As New MySqlCommand(logQuery, conn, tx)
                                            logCmd.Parameters.AddWithValue("@ingID", req.IngredientID)
                                            logCmd.Parameters.AddWithValue("@batchID", b.BatchID)
                                            logCmd.Parameters.AddWithValue("@qty", -deduct)
                                            logCmd.Parameters.AddWithValue("@before", b.Stock)
                                            logCmd.Parameters.AddWithValue("@after", stockAfter)
                                            logCmd.Parameters.AddWithValue("@unit", req.UnitType)
                                            logCmd.Parameters.AddWithValue("@reason", $"POS Order #{orderID} - {item.ProductName}")
                                            logCmd.Parameters.AddWithValue("@orderID", orderID)
                                            logCmd.ExecuteNonQuery()
                                        End Using

                                        remaining -= deduct
                                    Next
                                End Using
                            End Using

                            ' If we couldn't fulfill, rollback - inventory is inconsistent
                            If remaining > 0 Then
                                Throw New Exception($"Insufficient batch stock for IngredientID={req.IngredientID}. Missing {remaining:F3} {req.UnitType}.")
                            End If
                        Next
                    Next

                    tx.Commit()
                End Using
            End Using

            Return True
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine($"Inventory deduction error for Order #{orderID}: {ex.Message}")
            Return False
        End Try
    End Function

    ''' <summary>
    ''' Deducts inventory for a completed reservation.
    ''' Refactored to use manual FIFO logic since the stored procedure may be missing.
    ''' </summary>
    Public Function DeductInventoryForReservation(reservationID As Integer) As Boolean
        If Not _hasProductIngredients OrElse Not _hasInventoryBatches Then Return True

        Try
            ' Get the reservation items
            Dim reservationRepo As New ReservationRepository()
            Dim items = reservationRepo.GetReservationItems(reservationID)
            
            If items Is Nothing OrElse items.Count = 0 Then Return True

            Using conn As New MySqlConnection(modDB.ConnectionString)
                conn.Open()
                Using tx = conn.BeginTransaction()
                    For Each item In items
                        If item Is Nothing OrElse item.ProductID <= 0 OrElse item.Quantity <= 0 Then Continue For

                        Dim requirements = GetProductIngredientsByProductId(item.ProductID, conn, tx)
                        If requirements.Count = 0 Then Continue For

                        For Each req In requirements
                            Dim remaining As Decimal = req.QuantityUsed * item.Quantity
                            If remaining <= 0 Then Continue For

                            ' FIFO: oldest active batches first
                            Dim batchQuery As String =
                                "SELECT BatchID, StockQuantity " &
                                "FROM inventory_batches " &
                                "WHERE IngredientID = @ingredientID AND BatchStatus = 'Active' AND StockQuantity > 0 " &
                                "ORDER BY PurchaseDate ASC, BatchID ASC"

                            Using batchCmd As New MySqlCommand(batchQuery, conn, tx)
                                batchCmd.Parameters.AddWithValue("@ingredientID", req.IngredientID)
                                Using reader = batchCmd.ExecuteReader()
                                    Dim batches As New List(Of (BatchID As Integer, Stock As Decimal))()
                                    While reader.Read()
                                        batches.Add((Convert.ToInt32(reader("BatchID")), Convert.ToDecimal(reader("StockQuantity"))))
                                    End While
                                    reader.Close()

                                    For Each b In batches
                                        If remaining <= 0 Then Exit For

                                        Dim deduct As Decimal = Math.Min(b.Stock, remaining)
                                        Dim stockAfter As Decimal = b.Stock - deduct

                                        Dim updateQuery As String =
                                            "UPDATE inventory_batches " &
                                            "SET StockQuantity = StockQuantity - @deduct, " &
                                            "    BatchStatus = CASE WHEN (StockQuantity - @deduct) <= 0 THEN 'Depleted' ELSE BatchStatus END " &
                                            "WHERE BatchID = @batchID"

                                        Using updCmd As New MySqlCommand(updateQuery, conn, tx)
                                            updCmd.Parameters.AddWithValue("@deduct", deduct)
                                            updCmd.Parameters.AddWithValue("@batchID", b.BatchID)
                                            updCmd.ExecuteNonQuery()
                                        End Using

                                        ' Log the deduction to inventory_movement
                                        Dim logQuery As String =
                                            "INSERT INTO inventory_movement " &
                                            "(IngredientID, BatchID, ChangeType, QuantityChanged, StockBefore, StockAfter, " &
                                            " UnitType, Reason, Source, ReservationID, MovementDate) " &
                                            "VALUES (@ingID, @batchID, 'DEDUCT', @qty, @before, @after, " &
                                            " @unit, @reason, 'WEBSITE', @resID, NOW())"
                                        Using logCmd As New MySqlCommand(logQuery, conn, tx)
                                            logCmd.Parameters.AddWithValue("@ingID", req.IngredientID)
                                            logCmd.Parameters.AddWithValue("@batchID", b.BatchID)
                                            logCmd.Parameters.AddWithValue("@qty", -deduct)
                                            logCmd.Parameters.AddWithValue("@before", b.Stock)
                                            logCmd.Parameters.AddWithValue("@after", stockAfter)
                                            logCmd.Parameters.AddWithValue("@unit", req.UnitType)
                                            logCmd.Parameters.AddWithValue("@reason", $"Reservation #{reservationID} - {item.ProductName}")
                                            logCmd.Parameters.AddWithValue("@resID", reservationID)
                                            logCmd.ExecuteNonQuery()
                                        End Using

                                        remaining -= deduct
                                    Next
                                End Using
                            End Using

                            ' If we couldn't fulfill, rollback
                            If remaining > 0 Then
                                Throw New Exception($"Insufficient batch stock for IngredientID={req.IngredientID}. Missing {remaining:F3} {req.UnitType}.")
                            End If
                        Next
                    Next

                    tx.Commit()
                End Using
            End Using

            Return True
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine($"Inventory deduction error for Reservation #{reservationID}: {ex.Message}")
            ' Re-throw to show in UI if needed, but the current UI just logs it.
            ' Actually, the caller might benefit from the error message.
            Throw New Exception($"Inventory Error: {ex.Message}")
        End Try
    End Function

    ''' <summary>
    ''' Adds a new inventory batch using the stored procedure.
    ''' </summary>
    Public Function AddInventoryBatch(ingredientID As Integer, quantity As Decimal, unitType As String, costPerUnit As Decimal, expirationDate As Date, storageLocation As String, notes As String) As Boolean
        Try
            Dim query As String = "CALL AddInventoryBatch(@ingredientID, @quantity, @unitType, @costPerUnit, @expirationDate, @storageLocation, @notes, @batchID, @batchNumber)"

            Dim pBatchID As New MySqlParameter("@batchID", MySqlDbType.Int32)
            pBatchID.Direction = ParameterDirection.Output

            Dim pBatchNumber As New MySqlParameter("@batchNumber", MySqlDbType.VarChar, 50)
            pBatchNumber.Direction = ParameterDirection.Output

            Dim parameters As MySqlParameter() = {
                New MySqlParameter("@ingredientID", ingredientID),
                New MySqlParameter("@quantity", quantity),
                New MySqlParameter("@unitType", unitType),
                New MySqlParameter("@costPerUnit", costPerUnit),
                New MySqlParameter("@expirationDate", expirationDate),
                New MySqlParameter("@storageLocation", storageLocation),
                New MySqlParameter("@notes", notes),
                pBatchID,
                pBatchNumber
            }

            modDB.ExecuteNonQuery(query, parameters)
            Return True
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine($"Error adding batch: {ex.Message}")
            Return False
        End Try
    End Function

    ''' <summary>
    ''' Discards a batch using the stored procedure.
    ''' </summary>
    Public Function DiscardBatch(batchID As Integer, reason As String, notes As String) As Boolean
        Try
            Dim query As String = "CALL DiscardBatch(@batchID, @reason, @notes)"
            Dim parameters As MySqlParameter() = {
                New MySqlParameter("@batchID", batchID),
                New MySqlParameter("@reason", reason),
                New MySqlParameter("@notes", notes)
            }

            modDB.ExecuteNonQuery(query, parameters)
            Return True
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine($"Error discarding batch #{batchID}: {ex.Message}")
            Return False
        End Try
    End Function

    ''' <summary>
    ''' Logs a manual edit to a batch using the stored procedure.
    ''' </summary>
    Public Function LogBatchEdit(batchID As Integer, ingredientID As Integer, oldQty As Decimal, newQty As Decimal, unitType As String, batchNumber As String, ingredientName As String, reason As String, notes As String) As Boolean
        Try
            Dim query As String = "CALL LogBatchEdit(@batchID, @ingredientID, @oldQty, @newQty, @unitType, @batchNumber, @ingredientName, @reason, @notes)"
            Dim parameters As MySqlParameter() = {
                New MySqlParameter("@batchID", batchID),
                New MySqlParameter("@ingredientID", ingredientID),
                New MySqlParameter("@oldQty", oldQty),
                New MySqlParameter("@newQty", newQty),
                New MySqlParameter("@unitType", unitType),
                New MySqlParameter("@batchNumber", batchNumber),
                New MySqlParameter("@ingredientName", ingredientName),
                New MySqlParameter("@reason", reason),
                New MySqlParameter("@notes", notes)
            }

            modDB.ExecuteNonQuery(query, parameters)
            Return True
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine($"Error logging batch edit #{batchID}: {ex.Message}")
            Return False
        End Try
    End Function

    ''' <summary>
    ''' Gets all ingredients required for a product.
    ''' </summary>
    ''' <summary>
    ''' Gets all ingredients required for a product.
    ''' </summary>
    ''' <summary>
    ''' Gets all ingredients required for a product.
    ''' </summary>
    Private Function GetProductIngredients(productName As String) As List(Of ProductIngredient)
        ' Logic refactored to remove legacy DataCacheService dependency.
        ' Direct database query ensures real-time accuracy.

        Dim ingredients As New List(Of ProductIngredient)

        If Not _hasProductIngredients Then Return ingredients

        Dim query As String = "SELECT pi.ProductIngredientID, pi.ProductID, pi.IngredientID, pi.QuantityUsed, pi.UnitType, i.IngredientName " &
                              "FROM product_ingredients pi " &
                              "JOIN products p ON pi.ProductID = p.ProductID " &
                              "JOIN ingredients i ON pi.IngredientID = i.IngredientID " &
                              "WHERE p.ProductName = @productName"

        Dim parameters As MySqlParameter() = {
            New MySqlParameter("@productName", productName)
        }

        Dim table As DataTable = modDB.ExecuteQuery(query, parameters, silent:=True)
        If table IsNot Nothing Then
            For Each row As DataRow In table.Rows
                ingredients.Add(New ProductIngredient With {
                    .ProductIngredientID = Convert.ToInt32(row("ProductIngredientID")),
                    .ProductID = Convert.ToInt32(row("ProductID")),
                    .IngredientID = Convert.ToInt32(row("IngredientID")),
                    .QuantityUsed = Convert.ToDecimal(row("QuantityUsed")),
                    .UnitType = row("UnitType").ToString(),
                    .IngredientName = row("IngredientName").ToString()
                })
            Next
        End If

        Return ingredients
    End Function

    Private Function GetProductIngredientsByProductId(productId As Integer, Optional conn As MySqlConnection = Nothing, Optional tx As MySqlTransaction = Nothing) As List(Of ProductIngredient)
        Dim ingredients As New List(Of ProductIngredient)
        If productId <= 0 Then Return ingredients
        If Not _hasProductIngredients Then Return ingredients

        Dim query As String =
            "SELECT pi.ProductIngredientID, pi.ProductID, pi.IngredientID, pi.QuantityUsed, pi.UnitType, i.IngredientName " &
            "FROM product_ingredients pi " &
            "JOIN ingredients i ON pi.IngredientID = i.IngredientID " &
            "WHERE pi.ProductID = @productId"

        Dim parameters As MySqlParameter() = {New MySqlParameter("@productId", productId)}

        If conn Is Nothing Then
            Dim table As DataTable = modDB.ExecuteQuery(query, parameters, silent:=True)
            If table Is Nothing Then Return ingredients
            For Each row As DataRow In table.Rows
                ingredients.Add(New ProductIngredient With {
                    .ProductIngredientID = Convert.ToInt32(row("ProductIngredientID")),
                    .ProductID = Convert.ToInt32(row("ProductID")),
                    .IngredientID = Convert.ToInt32(row("IngredientID")),
                    .QuantityUsed = Convert.ToDecimal(row("QuantityUsed")),
                    .UnitType = row("UnitType").ToString(),
                    .IngredientName = row("IngredientName").ToString()
                })
            Next
            Return ingredients
        End If

        Using cmd As New MySqlCommand(query, conn, tx)
            cmd.Parameters.AddWithValue("@productId", productId)
            Using reader = cmd.ExecuteReader()
                While reader.Read()
                    ingredients.Add(New ProductIngredient With {
                        .ProductIngredientID = Convert.ToInt32(reader("ProductIngredientID")),
                        .ProductID = Convert.ToInt32(reader("ProductID")),
                        .IngredientID = Convert.ToInt32(reader("IngredientID")),
                        .QuantityUsed = Convert.ToDecimal(reader("QuantityUsed")),
                        .UnitType = reader("UnitType").ToString(),
                        .IngredientName = reader("IngredientName").ToString()
                    })
                End While
            End Using
        End Using

        Return ingredients
    End Function

    ''' <summary>
    ''' Gets total available quantity for an ingredient across all active batches.
    ''' </summary>
    Private Function GetAvailableQuantity(ingredientID As Integer) As Decimal
        If Not _hasInventoryBatches Then Return 0

        Dim query As String = "SELECT COALESCE(SUM(StockQuantity), 0) AS TotalStock " &
                              "FROM inventory_batches " &
                              "WHERE IngredientID = @ingredientID AND BatchStatus = 'Active' AND StockQuantity > 0"

        Dim parameters As MySqlParameter() = {
            New MySqlParameter("@ingredientID", ingredientID)
        }

        Dim result As Object = modDB.ExecuteScalar(query, parameters, silent:=True)
        If result IsNot Nothing AndAlso IsNumeric(result) Then
            Return Convert.ToDecimal(result)
        End If

        Return 0
    End Function

    ''' <summary>
    ''' Efficiently checks inventory for a list of products and updates their HasSufficientInventory property.
    ''' Uses bulk queries to avoid N+1 problem.
    ''' </summary>
    Public Sub CheckInventoryForProducts(products As List(Of Product))
        Try
            If Not _hasProductIngredients OrElse Not _hasInventoryBatches Then
                ' Inventory tables not present; assume available to avoid blocking sales.
                For Each product In products
                    product.HasSufficientInventory = True
                Next
                Return
            End If

            ' 1. Fetch total stock for all ingredients
            Dim stockQuery As String = "SELECT IngredientID, SUM(StockQuantity) as TotalStock FROM inventory_batches WHERE BatchStatus = 'Active' GROUP BY IngredientID"
            Dim stockTable As DataTable = modDB.ExecuteQuery(stockQuery, silent:=True)
            Dim stockMap As New Dictionary(Of Integer, Decimal)

            If stockTable IsNot Nothing Then
                For Each row As DataRow In stockTable.Rows
                    stockMap(Convert.ToInt32(row("IngredientID"))) = Convert.ToDecimal(row("TotalStock"))
                Next
            End If

            ' 2. Fetch all product ingredients
            Dim ingQuery As String = "SELECT ProductID, IngredientID, QuantityUsed FROM product_ingredients"
            Dim ingTable As DataTable = modDB.ExecuteQuery(ingQuery, silent:=True)
            Dim productIngredients As New Dictionary(Of Integer, List(Of ProductIngredient))

            If ingTable IsNot Nothing Then
                For Each row As DataRow In ingTable.Rows
                    Dim pid As Integer = Convert.ToInt32(row("ProductID"))
                    If Not productIngredients.ContainsKey(pid) Then
                        productIngredients(pid) = New List(Of ProductIngredient)
                    End If

                    productIngredients(pid).Add(New ProductIngredient With {
                        .IngredientID = Convert.ToInt32(row("IngredientID")),
                        .QuantityUsed = Convert.ToDecimal(row("QuantityUsed"))
                    })
                Next
            End If

            ' 3. Check each product
            For Each product In products
                ' Default to true / uncapped
                product.HasSufficientInventory = True
                product.MaxServings = 9999

                ' If product has ingredients, check them
                If productIngredients.ContainsKey(product.ProductID) Then
                    Dim minServings As Integer = Integer.MaxValue

                    For Each req In productIngredients(product.ProductID)
                        Dim available As Decimal = 0
                        If stockMap.ContainsKey(req.IngredientID) Then
                            available = stockMap(req.IngredientID)
                        End If

                        ' Servings this ingredient can support
                        Dim servingsFromThis As Integer
                        If req.QuantityUsed <= 0 Then
                            servingsFromThis = 9999
                        Else
                            servingsFromThis = CInt(Math.Floor(available / req.QuantityUsed))
                        End If

                        If servingsFromThis < minServings Then
                            minServings = servingsFromThis
                        End If

                        ' If any ingredient is insufficient for even 1 serving, mark unavailable
                        If available < req.QuantityUsed Then
                            product.HasSufficientInventory = False
                        End If
                    Next

                    product.MaxServings = If(minServings = Integer.MaxValue, 9999, minServings)
                End If
            Next

        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine($"Error checking inventory: {ex.Message}")
            ' On error, assume available to avoid blocking sales unnecessarily
        End Try
    End Sub

End Class
