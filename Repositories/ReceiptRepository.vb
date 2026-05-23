Imports MySql.Data.MySqlClient

''' <summary>
''' Repository for managing receipt database operations
''' </summary>
Public Class ReceiptRepository

    ''' <summary>
    ''' Inserts receipt header into sales_receipts table
    ''' </summary>
    Public Function InsertReceiptHeader(orderID As Integer, orderNumber As String, totalAmount As Decimal,
                                       paymentMethod As String, amountGiven As Decimal, changeAmount As Decimal,
                                       orderDate As DateTime, orderTime As TimeSpan,
                                       Optional cashierName As String = "POS Cashier",
                                       Optional customerName As String = "Walk-in Customer",
                                       Optional customerType As String = "Walk-in",
                                       Optional orderSource As String = "POS") As Integer
        Try
            Dim query As String = "
                INSERT INTO sales_receipts (
                    OrderNumber, ReceiptDate, ReceiptTime, CashierName, CustomerName, CustomerType,
                    Subtotal, TaxAmount, TotalAmount, PaymentMethod, AmountGiven, ChangeAmount,
                    OrderSource, TransactionStatus, CreatedDate
                ) VALUES (
                    @OrderNumber, @ReceiptDate, @ReceiptTime, @CashierName, @CustomerName, @CustomerType,
                    @Subtotal, @TaxAmount, @TotalAmount, @PaymentMethod, @AmountGiven, @ChangeAmount,
                    @OrderSource, @TransactionStatus, @CreatedDate
                )"

            Using conn As New MySqlConnection(modDB.ConnectionString)
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@OrderNumber", orderNumber)
                    cmd.Parameters.AddWithValue("@ReceiptDate", orderDate.Date)
                    cmd.Parameters.AddWithValue("@ReceiptTime", orderTime)
                    cmd.Parameters.AddWithValue("@CashierName", cashierName)
                    cmd.Parameters.AddWithValue("@CustomerName", customerName)
                    cmd.Parameters.AddWithValue("@CustomerType", customerType)
                    cmd.Parameters.AddWithValue("@Subtotal", totalAmount)
                    cmd.Parameters.AddWithValue("@TaxAmount", 0)
                    cmd.Parameters.AddWithValue("@TotalAmount", totalAmount)
                    cmd.Parameters.AddWithValue("@PaymentMethod", paymentMethod)
                    cmd.Parameters.AddWithValue("@AmountGiven", amountGiven)
                    cmd.Parameters.AddWithValue("@ChangeAmount", changeAmount)
                    cmd.Parameters.AddWithValue("@OrderSource", orderSource)
                    cmd.Parameters.AddWithValue("@TransactionStatus", "Completed")
                    cmd.Parameters.AddWithValue("@CreatedDate", DateTime.Now)
                    cmd.ExecuteNonQuery()
                End Using

                Using cmdID As New MySqlCommand("SELECT LAST_INSERT_ID()", conn)
                    Dim result = cmdID.ExecuteScalar()
                    If result IsNot Nothing AndAlso IsNumeric(result) Then
                        Return Convert.ToInt32(result)
                    End If
                End Using
            End Using

            Return 0
        Catch ex As Exception
            Throw New Exception($"Error inserting receipt header: {ex.Message}", ex)
        End Try
    End Function

    ''' <summary>
    ''' Inserts receipt line items with batch information
    ''' </summary>
    Public Sub InsertReceiptItems(receiptID As Integer, orderID As Integer, orderItems As List(Of OrderItem))
        Try
            Using conn As New MySqlConnection(modDB.ConnectionString)
                conn.Open()
                For Each item In orderItems
                    ' Get batch information for this product from recent inventory deductions
                    Dim batchInfo = GetBatchInfoInternal(item.ProductName, orderID, conn)

                    Dim query As String = "
                        INSERT INTO receipt_items (
                            ReceiptID, ItemName, ProductID, Quantity, UnitPrice, LineTotal,
                            BatchNumber, QtyDeducted, ItemCategory, ItemType, CreatedDate
                        ) VALUES (
                            @ReceiptID, @ItemName, @ProductID, @Quantity, @UnitPrice, @LineTotal,
                            @BatchNumber, @QtyDeducted, @ItemCategory, @ItemType, @CreatedDate
                        )"

                    Using cmd As New MySqlCommand(query, conn)
                        cmd.Parameters.AddWithValue("@ReceiptID", receiptID)
                        cmd.Parameters.AddWithValue("@ItemName", item.ProductName)
                        cmd.Parameters.AddWithValue("@ProductID", If(item.ProductID > 0, item.ProductID, DBNull.Value))
                        cmd.Parameters.AddWithValue("@Quantity", item.Quantity)
                        cmd.Parameters.AddWithValue("@UnitPrice", item.UnitPrice)
                        cmd.Parameters.AddWithValue("@LineTotal", item.UnitPrice * item.Quantity)
                        cmd.Parameters.AddWithValue("@BatchNumber", If(String.IsNullOrEmpty(batchInfo), DBNull.Value, batchInfo))
                        cmd.Parameters.AddWithValue("@QtyDeducted", item.Quantity)
                        cmd.Parameters.AddWithValue("@ItemCategory", If(String.IsNullOrEmpty(item.Category), DBNull.Value, item.Category))
                        cmd.Parameters.AddWithValue("@ItemType", "Single")
                        cmd.Parameters.AddWithValue("@CreatedDate", DateTime.Now)
                        cmd.ExecuteNonQuery()
                    End Using
                Next
            End Using
        Catch ex As Exception
            Throw New Exception($"Error inserting receipt items: {ex.Message}", ex)
        End Try
    End Sub

    ''' <summary>
    ''' Internal helper to get batch info using existing connection
    ''' </summary>
    Private Function GetBatchInfoInternal(productName As String, orderID As Integer, conn As MySqlConnection) As String
        Try
            Dim query As String = "
                SELECT DISTINCT ReferenceNumber
                FROM inventory_movement_log
                WHERE OrderID = @OrderID
                AND ChangeType = 'DEDUCT'
                AND Notes LIKE CONCAT('%', @ProductName, '%')
                LIMIT 1"

            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@OrderID", orderID)
                cmd.Parameters.AddWithValue("@ProductName", productName)
                Dim result = cmd.ExecuteScalar()
                If result IsNot Nothing Then
                    Return result.ToString()
                End If
            End Using
            Return "N/A"
        Catch ex As Exception
            Return "N/A"
        End Try
    End Function

    ''' <summary>
    ''' Gets batch information for a product from inventory movement log
    ''' </summary>
    Private Function GetBatchInfoForProduct(productName As String, orderID As Integer) As String
        Try
            Using conn As New MySqlConnection(modDB.ConnectionString)
                conn.Open()
                Return GetBatchInfoInternal(productName, orderID, conn)
            End Using
        Catch ex As Exception
            Return "N/A"
        End Try
    End Function

    ''' <summary>
    ''' Records a payment entry into the payments table
    ''' </summary>
    Public Sub RecordPayment(orderID As Integer, reservationID As Integer?, amount As Decimal,
                             paymentMethod As String, paymentSource As String,
                             Optional transactionID As String = "",
                             Optional notes As String = "")
        Try
            ' burger_system_schema.sql uses table `payment` (singular) with no ReservationID column.
            ' PaymentMethod enum: ('Cash','GCash'); PaymentSource is a VARCHAR (default 'Website').
            Dim normalizedMethod As String = "Cash"
            If Not String.IsNullOrWhiteSpace(paymentMethod) AndAlso paymentMethod.ToUpper().Contains("GCASH") Then
                normalizedMethod = "GCash"
            End If

            Dim normalizedSource As String = If(Not String.IsNullOrWhiteSpace(paymentSource) AndAlso paymentSource.ToUpper() = "WEBSITE", "Website", "POS")

            Dim query As String = "
                INSERT INTO payment (
                    OrderID, PaymentDate, PaymentMethod, PaymentStatus,
                    AmountPaid, PaymentSource, Notes, TransactionID
                ) VALUES (
                    @OrderID, @PaymentDate, @PaymentMethod, @PaymentStatus,
                    @AmountPaid, @PaymentSource, @Notes, @TransactionID
                )"

            Using conn As New MySqlConnection(modDB.ConnectionString)
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@OrderID", orderID)
                    cmd.Parameters.AddWithValue("@PaymentDate", DateTime.Now)
                    cmd.Parameters.AddWithValue("@PaymentMethod", normalizedMethod)
                    cmd.Parameters.AddWithValue("@PaymentStatus", "Completed")
                    cmd.Parameters.AddWithValue("@AmountPaid", amount)
                    cmd.Parameters.AddWithValue("@PaymentSource", normalizedSource)
                    cmd.Parameters.AddWithValue("@TransactionID", If(String.IsNullOrEmpty(transactionID), DBNull.Value, transactionID))
                    cmd.Parameters.AddWithValue("@Notes", If(String.IsNullOrEmpty(notes), DBNull.Value, notes))
                    cmd.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine($"Error recording payment for Order #{orderID}: {ex.Message}")
        End Try
    End Sub

    ''' <summary>
    ''' Gets complete receipt details for PDF generation
    ''' </summary>
    Public Function GetReceiptDetails(receiptID As Integer) As ReceiptData
        Try
            Using conn As New MySqlConnection(modDB.ConnectionString)
                conn.Open()
                
                ' Get receipt header
                Dim headerQuery As String = "
                    SELECT 
                        ReceiptID, OrderNumber, ReceiptDate, ReceiptTime, CashierName,
                        CustomerName, Subtotal, TaxAmount, TotalAmount, PaymentMethod,
                        AmountGiven, ChangeAmount
                    FROM sales_receipts
                    WHERE ReceiptID = @ReceiptID"

                Dim receipt As ReceiptData = Nothing
                Using cmdHeader As New MySqlCommand(headerQuery, conn)
                    cmdHeader.Parameters.AddWithValue("@ReceiptID", receiptID)
                    Using reader = cmdHeader.ExecuteReader()
                        If reader.Read() Then
                            receipt = New ReceiptData With {
                                .ReceiptID = receiptID,
                                .OrderNumber = reader("OrderNumber").ToString(),
                                .ReceiptDate = Convert.ToDateTime(reader("ReceiptDate")),
                                .ReceiptTime = CType(reader("ReceiptTime"), TimeSpan),
                                .CashierName = reader("CashierName").ToString(),
                                .CustomerName = reader("CustomerName").ToString(),
                                .Subtotal = Convert.ToDecimal(reader("Subtotal")),
                                .TaxAmount = Convert.ToDecimal(reader("TaxAmount")),
                                .TotalAmount = Convert.ToDecimal(reader("TotalAmount")),
                                .PaymentMethod = reader("PaymentMethod").ToString(),
                                .AmountGiven = Convert.ToDecimal(reader("AmountGiven")),
                                .ChangeAmount = Convert.ToDecimal(reader("ChangeAmount")),
                                .Items = New List(Of ReceiptItemData)
                            }
                        End If
                    End Using
                End Using

                If receipt Is Nothing Then Return Nothing

                ' Get receipt items
                Dim itemsQuery As String = "
                    SELECT 
                        ItemName, Quantity, UnitPrice, LineTotal, BatchNumber, QtyDeducted
                    FROM receipt_items
                    WHERE ReceiptID = @ReceiptID
                    ORDER BY ReceiptItemID"

                Using cmdItems As New MySqlCommand(itemsQuery, conn)
                    cmdItems.Parameters.AddWithValue("@ReceiptID", receiptID)
                    Using reader = cmdItems.ExecuteReader()
                        While reader.Read()
                            receipt.Items.Add(New ReceiptItemData With {
                                .ItemName = reader("ItemName").ToString(),
                                .Quantity = Convert.ToInt32(reader("Quantity")),
                                .UnitPrice = Convert.ToDecimal(reader("UnitPrice")),
                                .LineTotal = Convert.ToDecimal(reader("LineTotal")),
                                .BatchNumber = If(IsDBNull(reader("BatchNumber")), "N/A", reader("BatchNumber").ToString()),
                                .QtyDeducted = Convert.ToInt32(reader("QtyDeducted"))
                            })
                        End While
                    End Using
                End Using

                Return receipt
            End Using
        Catch ex As Exception
            Throw New Exception($"Error retrieving receipt details: {ex.Message}", ex)
        End Try
    End Function
End Class

''' <summary>
''' Data class for receipt header information
''' </summary>
Public Class ReceiptData
    Public Property ReceiptID As Integer
    Public Property OrderNumber As String
    Public Property ReceiptDate As DateTime
    Public Property ReceiptTime As TimeSpan
    Public Property CashierName As String
    Public Property CustomerName As String
    Public Property Subtotal As Decimal
    Public Property TaxAmount As Decimal
    Public Property TotalAmount As Decimal
    Public Property PaymentMethod As String
    Public Property AmountGiven As Decimal
    Public Property ChangeAmount As Decimal
    Public Property Items As List(Of ReceiptItemData)
End Class

''' <summary>
''' Data class for receipt line item information
''' </summary>
Public Class ReceiptItemData
    Public Property ItemName As String
    Public Property Quantity As Integer
    Public Property UnitPrice As Decimal
    Public Property LineTotal As Decimal
    Public Property BatchNumber As String
    Public Property QtyDeducted As Integer
End Class
