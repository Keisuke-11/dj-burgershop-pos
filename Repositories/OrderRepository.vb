Imports MySql.Data.MySqlClient
Imports System.Collections.Generic
Imports System.Linq

Public Class OrderRepository
    Public Function CreateOrder(order As Order, items As List(Of OrderItem)) As Integer
        ' Calculate Total Prep Time (Estimate) based on items
        Dim totalPrepTime As Integer = 0
        If items IsNot Nothing Then
            For Each item In items
                ' Use the maximum prep time of any item in the order as the estimate
                totalPrepTime = Math.Max(totalPrepTime, item.PrepTime)
            Next
        End If

        ' Align with burger_system_schema.sql
        ' orders columns: CustomerID, OrderType, ReceiptNumber, NumberOfDiners, OrderDate, OrderTime,
        '                EmployeeID, ItemsOrderedCount, TotalAmount, OrderStatus, Remarks,
        '                OrderPriority, PreparationTimeEstimate, SpecialRequestFlag
        Dim query As String = "INSERT INTO orders (CustomerID, EmployeeID, OrderType, ReceiptNumber, NumberOfDiners, OrderDate, OrderTime, ItemsOrderedCount, TotalAmount, OrderStatus, Remarks, OrderPriority, PreparationTimeEstimate, SpecialRequestFlag) VALUES (@customerID, @employeeID, @orderType, @receiptNumber, @numberOfDiners, @orderDate, @orderTime, @itemsCount, @totalAmount, @orderStatus, @remarks, @orderPriority, @prepTime, @specialRequestFlag)"
        
        Dim normalizedOrderType As String = NormalizeOrderType(order.OrderType)
        Dim specialRequestFlag As Integer = 0
        If items IsNot Nothing AndAlso items.Any(Function(i) i IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(i.SpecialInstructions)) Then
            specialRequestFlag = 1
        End If
        
        Dim parameters As MySqlParameter() = {
            New MySqlParameter("@customerID", If(order.CustomerID.HasValue, order.CustomerID.Value, DBNull.Value)),
            New MySqlParameter("@employeeID", If(order.EmployeeID.HasValue, order.EmployeeID.Value, DBNull.Value)),
            New MySqlParameter("@orderType", normalizedOrderType),
            New MySqlParameter("@receiptNumber", If(String.IsNullOrEmpty(order.ReceiptNumber), DBNull.Value, order.ReceiptNumber)),
            New MySqlParameter("@numberOfDiners", If(order.NumberOfDiners.HasValue, order.NumberOfDiners.Value, DBNull.Value)),
            New MySqlParameter("@orderDate", order.OrderDate),
            New MySqlParameter("@orderTime", order.OrderTime),
            New MySqlParameter("@itemsCount", order.ItemsOrderedCount),
            New MySqlParameter("@totalAmount", order.TotalAmount),
            New MySqlParameter("@orderStatus", If(String.IsNullOrEmpty(order.OrderStatus), "Preparing", order.OrderStatus)),
            New MySqlParameter("@remarks", If(String.IsNullOrEmpty(order.Remarks), DBNull.Value, order.Remarks)),
            New MySqlParameter("@orderPriority", "Normal"),
            New MySqlParameter("@prepTime", If(totalPrepTime > 0, totalPrepTime, CType(DBNull.Value, Object))),
            New MySqlParameter("@specialRequestFlag", specialRequestFlag)
        }

        ' Use raw connection to handle potential errors gracefully
        Dim orderID As Integer = 0
        
        Try
            Using conn As New MySqlConnection(modDB.ConnectionString)
                conn.Open()
                
                ' 1. Insert Order
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddRange(parameters)
                    cmd.ExecuteNonQuery()
                End Using
                
                ' 2. Get Last ID
                Using cmdID As New MySqlCommand("SELECT LAST_INSERT_ID()", conn)
                    Dim result = cmdID.ExecuteScalar()
                    If result IsNot Nothing AndAlso IsNumeric(result) Then
                        orderID = CInt(result)
                    End If
                End Using
                
                If orderID > 0 Then
                    ' 3. Insert Items
                    For Each item In items
                        Using cmdItem As New MySqlCommand("INSERT INTO orderdetails (OrderID, ProductID, Quantity, UnitPrice, TotalPrice) VALUES (@orderID, @productID, @quantity, @unitPrice, @totalPrice)", conn)
                            cmdItem.Parameters.AddWithValue("@orderID", orderID)
                            cmdItem.Parameters.AddWithValue("@productID", item.ProductID)
                            cmdItem.Parameters.AddWithValue("@quantity", item.Quantity)
                            cmdItem.Parameters.AddWithValue("@unitPrice", item.UnitPrice)
                            cmdItem.Parameters.AddWithValue("@totalPrice", item.UnitPrice * item.Quantity)
                            cmdItem.ExecuteNonQuery()
                        End Using
                    Next
                End If
            End Using
            
            If orderID > 0 Then
                ' Automatically deduct inventory if created as Completed (common for POS)
                If order.OrderStatus = "Completed" Then
                    Try
                        Dim invService As New InventoryService()
                        invService.DeductInventoryForOrder(orderID, items)
                    Catch ex As Exception
                        System.Diagnostics.Debug.WriteLine($"Inventory deduction failed for new Order #{orderID}: {ex.Message}")
                    End Try
                End If
                Return orderID
            End If
            
        Catch ex As Exception
            ' Debugging: Show the specific error to the user
            MessageBox.Show($"Order creation failed details: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        
        Return 0
    End Function

    Private Function NormalizeOrderType(orderType As String) As String
        If String.IsNullOrWhiteSpace(orderType) Then Return "Dine-in"
        Dim t = orderType.Trim()
        If t.Equals("Takeout", StringComparison.OrdinalIgnoreCase) OrElse t.Equals("Take-out", StringComparison.OrdinalIgnoreCase) OrElse t.Equals("Take out", StringComparison.OrdinalIgnoreCase) Then
            Return "Take out"
        End If
        Return "Dine-in"
    End Function

    Public Function GetActiveOrders() As List(Of Order)
        Dim orders As New List(Of Order)
        ' Fetch all orders for today join with customers name
        Dim query As String = "SELECT o.OrderID, o.CustomerID, o.OrderType, o.OrderDate, o.OrderTime, o.TotalAmount, o.OrderStatus, o.PreparationTimeEstimate, " &
                              "CONCAT(c.FirstName, ' ', c.LastName) AS CustomerName " &
                              "FROM orders o " &
                              "LEFT JOIN customer c ON o.CustomerID = c.CustomerID " &
                              "WHERE DATE(o.OrderDate) = CURDATE() " &
                              "ORDER BY o.OrderDate DESC, o.OrderTime DESC"
        
        Try
            Using conn As New MySqlConnection(modDB.ConnectionString)
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    Using adapter As New MySqlDataAdapter(cmd)
                        Dim table As New DataTable()
                        adapter.Fill(table)
                        
                        For Each row As DataRow In table.Rows
                            Dim order As New Order()
                            order.OrderID = Convert.ToInt32(row("OrderID"))
                            order.CustomerID = If(IsDBNull(row("CustomerID")), Nothing, CInt(row("CustomerID")))
                            order.OrderType = row("OrderType").ToString()
                            order.TotalAmount = Convert.ToDecimal(row("TotalAmount"))
                            order.OrderDate = Convert.ToDateTime(row("OrderDate"))
                            order.OrderTime = CType(row("OrderTime"), TimeSpan)
                            order.OrderStatus = If(IsDBNull(row("OrderStatus")) OrElse String.IsNullOrEmpty(row("OrderStatus").ToString()), "Preparing", row("OrderStatus").ToString())
                            
                            If row.Table.Columns.Contains("PreparationTimeEstimate") AndAlso Not IsDBNull(row("PreparationTimeEstimate")) Then
                                order.PreparationTimeEstimate = Convert.ToInt32(row("PreparationTimeEstimate"))
                            End If

                            If Not IsDBNull(row("CustomerName")) Then
                                order.CustomerName = row("CustomerName").ToString()
                            Else
                                order.CustomerName = "Walk-in Customer"
                            End If
                            
                            orders.Add(order)
                        Next
                    End Using
                End Using
            End Using
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine($"Error in GetActiveOrders: {ex.Message}")
        End Try
        
        Return orders
    End Function

    ' Legacy signature support - returns ALL orders now (client-side handling)
    Public Function GetActiveOrdersPaged(limit As Integer, offset As Integer) As List(Of Order)
        Return GetActiveOrders() ' Ignore pagination args, return full buffer
    End Function

    Public Function GetOrderItems(orderID As Integer) As List(Of OrderItem)
        Dim items As New List(Of OrderItem)
        Dim query As String = "SELECT od.ProductID, p.ProductName, od.Quantity, od.UnitPrice FROM orderdetails od JOIN products p ON od.ProductID = p.ProductID WHERE od.OrderID = @orderID"
        
        Try
            Using conn As New MySqlConnection(modDB.ConnectionString)
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@orderID", orderID)
                    Using reader = cmd.ExecuteReader()
                        While reader.Read()
                            Dim item As New OrderItem()
                            item.ProductID = Convert.ToInt32(reader("ProductID"))
                            item.ProductName = reader("ProductName").ToString()
                            item.Quantity = Convert.ToInt32(reader("Quantity"))
                            item.UnitPrice = Convert.ToDecimal(reader("UnitPrice"))
                            items.Add(item)
                        End While
                    End Using
                End Using
            End Using
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine($"Error in GetOrderItems: {ex.Message}")
        End Try
        
        Return items
    End Function

    Public Function GetTodayOrdersCount() As Integer
        Dim query As String = "SELECT COUNT(*) AS TotalCount FROM orders WHERE DATE(OrderDate) = CURDATE() AND OrderStatus != 'Cancelled'"
        
        Try
            Using conn As New MySqlConnection(modDB.ConnectionString)
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    Dim result = cmd.ExecuteScalar()
                    If result IsNot Nothing AndAlso IsNumeric(result) Then
                        Return Convert.ToInt32(result)
                    End If
                End Using
            End Using
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine($"Error in GetTodayOrdersCount: {ex.Message}")
        End Try
        Return 0
    End Function

    Public Sub UpdateOrderStatus(orderID As Integer, newStatus As String, Optional silent As Boolean = False)
        Dim query As String = "UPDATE orders SET OrderStatus = @status WHERE OrderID = @orderID"
        
        Try
            Using conn As New MySqlConnection(modDB.ConnectionString)
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@status", newStatus)
                    cmd.Parameters.AddWithValue("@orderID", orderID)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            ' Automatically deduct inventory if status changed to Completed
            If newStatus = "Completed" Then
                Try
                    ' Get items first
                    Dim items = GetOrderItems(orderID)
                    If items.Count > 0 Then
                        Dim invService As New InventoryService()
                        invService.DeductInventoryForOrder(orderID, items)
                    End If
                Catch ex As Exception
                    System.Diagnostics.Debug.WriteLine($"Inventory deduction failed for Order #{orderID} on completion: {ex.Message}")
                End Try
            End If
        Catch ex As Exception
            If Not silent Then
                MessageBox.Show($"Database operation error: {ex.Message}", "Operation Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
            System.Diagnostics.Debug.WriteLine($"Error in UpdateOrderStatus: {ex.Message}")
        End Try
    End Sub

    Public Sub UpdateOrderReceiptNumber(orderID As Integer, receiptNumber As String)
        Dim query As String = "UPDATE orders SET ReceiptNumber = @receiptNumber WHERE OrderID = @orderID"
        Try
            Using conn As New MySqlConnection(modDB.ConnectionString)
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@receiptNumber", receiptNumber)
                    cmd.Parameters.AddWithValue("@orderID", orderID)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine($"Error in UpdateOrderReceiptNumber: {ex.Message}")
        End Try
    End Sub

    ''' <summary>
    ''' Gets all online orders with customer information
    ''' </summary>
    Public Function GetOnlineOrders() As List(Of OnlineOrder)
        Dim onlineOrders As New List(Of OnlineOrder)
        
        Dim query As String = "SELECT o.OrderID, o.CustomerID, o.OrderType, o.OrderDate, o.OrderTime, " &
                             "o.ItemsOrderedCount, o.TotalAmount, o.OrderStatus, o.Remarks, " &
                             "c.FirstName, c.LastName, c.Email, c.ContactNumber " &
                             "FROM orders o " &
                             "LEFT JOIN customer c ON o.CustomerID = c.CustomerID " &
                             "WHERE o.OrderType = 'Online' " &
                             "ORDER BY o.OrderDate DESC, o.OrderTime DESC"
        
        Dim table As DataTable = modDB.ExecuteQuery(query)
        
        Return GetOnlineOrdersPaged(50, 0)
    End Function

    ''' <summary>
    ''' Gets online orders with pagination and filtering
    ''' </summary>
    ''' <summary>
    ''' Gets online orders with pagination using Stored Procedure
    ''' </summary>
    Public Function GetOnlineOrdersPaged(limit As Integer, offset As Integer, Optional statusFilter As String = "All Orders", Optional searchQuery As String = "") As List(Of OnlineOrder)
        Dim onlineOrders As New List(Of OnlineOrder)
        Dim whereLines As New List(Of String)
        Dim paramList As New List(Of MySqlParameter)

        whereLines.Add("(o.OrderType = 'Online' OR o.OrderSource = 'Website' OR o.Remarks LIKE '%Source: Website%' OR o.CustomerID IS NOT NULL)")

        If statusFilter <> "All Orders" Then
            whereLines.Add("o.OrderStatus = @status")
            paramList.Add(New MySqlParameter("@status", statusFilter))
        End If

        If Not String.IsNullOrEmpty(searchQuery) Then
            whereLines.Add("(c.FirstName LIKE @search OR c.LastName LIKE @search OR CONCAT(c.FirstName, ' ', c.LastName) LIKE @search)")
            paramList.Add(New MySqlParameter("@search", "%" & searchQuery & "%"))
        End If

        Dim whereClause As String = " WHERE " & String.Join(" AND ", whereLines)

        Dim query As String = "SELECT o.OrderID, o.CustomerID, o.OrderType, o.OrderSource, o.OrderDate, o.OrderTime, " &
                              "o.ItemsOrderedCount, o.TotalAmount, o.OrderStatus, o.Remarks, o.DeliveryAddress, " &
                              "o.SpecialRequests, o.CreatedDate, o.UpdatedDate, " &
                              "c.FirstName, c.LastName, c.Email, c.ContactNumber, " &
                              "IFNULL((SELECT ReceiptNumber FROM sales_receipts WHERE OrderID = o.OrderID LIMIT 1), '') as ReceiptNumber " &
                              "FROM orders o LEFT JOIN customer c ON o.CustomerID = c.CustomerID " &
                              whereClause & " " &
                              "ORDER BY o.OrderDate DESC, o.OrderTime DESC " &
                              $"LIMIT {limit} OFFSET {offset}"

        Try
            Using conn As New MySqlConnection(modDB.ConnectionString)
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    If paramList.Count > 0 Then cmd.Parameters.AddRange(paramList.ToArray())
                    Using adapter As New MySqlDataAdapter(cmd)
                        Dim table As New DataTable()
                        adapter.Fill(table)
                        For Each row As DataRow In table.Rows
                            onlineOrders.Add(MapOnlineOrder(row))
                        Next
                    End Using
                End Using
            End Using
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine($"Error in GetOnlineOrdersPaged: {ex.Message}")
        End Try
        
        Return onlineOrders
    End Function

    Public Function GetOnlineOrderById(orderID As Integer) As OnlineOrder
        Dim query As String = "SELECT o.OrderID, o.CustomerID, o.OrderType, o.OrderSource, o.OrderDate, o.OrderTime, " &
                              "o.ItemsOrderedCount, o.TotalAmount, o.OrderStatus, o.Remarks, o.DeliveryAddress, " &
                              "o.SpecialRequests, o.CreatedDate, o.UpdatedDate, " &
                              "c.FirstName, c.LastName, c.Email, c.ContactNumber " &
                              "FROM orders o LEFT JOIN customer c ON o.CustomerID = c.CustomerID " &
                              "WHERE o.OrderID = @orderID"
        
        Try
            Using conn As New MySqlConnection(modDB.ConnectionString)
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@orderID", orderID)
                    Using adapter As New MySqlDataAdapter(cmd)
                        Dim table As New DataTable()
                        adapter.Fill(table)
                        If table.Rows.Count > 0 Then
                            Return MapOnlineOrder(table.Rows(0))
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine($"Error in GetOnlineOrderById: {ex.Message}")
        End Try
        
        Return Nothing
    End Function

    Private Function MapOnlineOrder(row As DataRow) As OnlineOrder
        Dim onlineOrder As New OnlineOrder()
        onlineOrder.OrderID = Convert.ToInt32(row("OrderID"))
        onlineOrder.CustomerID = If(IsDBNull(row("CustomerID")), 0, Convert.ToInt32(row("CustomerID")))
        onlineOrder.CustomerName = If(IsDBNull(row("FirstName")), "Unknown", row("FirstName").ToString() & " " & row("LastName").ToString())
        onlineOrder.Email = If(IsDBNull(row("Email")), "", row("Email").ToString())
        onlineOrder.ContactNumber = If(IsDBNull(row("ContactNumber")), "", row("ContactNumber").ToString())
        onlineOrder.OrderType = If(IsDBNull(row("OrderType")), "", row("OrderType").ToString())
        onlineOrder.OrderSource = If(IsDBNull(row("OrderSource")), "", row("OrderSource").ToString())
        onlineOrder.OrderDate = If(IsDBNull(row("OrderDate")), DateTime.MinValue, Convert.ToDateTime(row("OrderDate")))
        onlineOrder.OrderTime = If(IsDBNull(row("OrderTime")), TimeSpan.Zero, CType(row("OrderTime"), TimeSpan))
        onlineOrder.ItemsOrderedCount = If(IsDBNull(row("ItemsOrderedCount")), 0, Convert.ToInt32(row("ItemsOrderedCount")))
        onlineOrder.TotalAmount = If(IsDBNull(row("TotalAmount")), 0D, Convert.ToDecimal(row("TotalAmount")))
        onlineOrder.OrderStatus = If(IsDBNull(row("OrderStatus")), "Preparing", row("OrderStatus").ToString())
        onlineOrder.Remarks = If(IsDBNull(row("Remarks")), "", row("Remarks").ToString())
        onlineOrder.DeliveryAddress = If(IsDBNull(row("DeliveryAddress")), "", row("DeliveryAddress").ToString())
        onlineOrder.SpecialRequests = If(IsDBNull(row("SpecialRequests")), "", row("SpecialRequests").ToString())
        onlineOrder.ReceiptNumber = If(row.Table.Columns.Contains("ReceiptNumber") AndAlso Not IsDBNull(row("ReceiptNumber")), row("ReceiptNumber").ToString(), "")
        onlineOrder.CreatedDate = If(IsDBNull(row("CreatedDate")), DateTime.MinValue, Convert.ToDateTime(row("CreatedDate")))
        onlineOrder.UpdatedDate = If(IsDBNull(row("UpdatedDate")), DateTime.MinValue, Convert.ToDateTime(row("UpdatedDate")))
        Return onlineOrder
    End Function

    ''' <summary>
    ''' Gets total count of online orders for pagination
    ''' </summary>
    Public Function GetTotalOnlineOrdersCount(Optional statusFilter As String = "All Orders", Optional searchQuery As String = "") As Integer
        Dim whereLines As New List(Of String)
        Dim paramList As New List(Of MySqlParameter)

        whereLines.Add("(o.OrderType = 'Online' OR o.OrderSource = 'Website' OR o.Remarks LIKE '%Source: Website%' OR o.CustomerID IS NOT NULL)")

        If statusFilter <> "All Orders" Then
            whereLines.Add("o.OrderStatus = @status")
            paramList.Add(New MySqlParameter("@status", statusFilter))
        End If

        If Not String.IsNullOrEmpty(searchQuery) Then
            whereLines.Add("(c.FirstName LIKE @search OR c.LastName LIKE @search OR CONCAT(c.FirstName, ' ', c.LastName) LIKE @search)")
            paramList.Add(New MySqlParameter("@search", "%" & searchQuery & "%"))
        End If

        Dim whereClause As String = " WHERE " & String.Join(" AND ", whereLines)
        Dim query As String = $"SELECT COUNT(*) AS TotalCount FROM orders o LEFT JOIN customer c ON o.CustomerID = c.CustomerID {whereClause}"
        
        Try
            Using conn As New MySqlConnection(modDB.ConnectionString)
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    If paramList.Count > 0 Then cmd.Parameters.AddRange(paramList.ToArray())
                    Dim result = cmd.ExecuteScalar()
                    If result IsNot Nothing AndAlso IsNumeric(result) Then
                        Return Convert.ToInt32(result)
                    End If
                End Using
            End Using
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine($"Error in GetTotalOnlineOrdersCount: {ex.Message}")
        End Try
        Return 0
    End Function

    Public Async Function GetTotalOnlineOrdersCountAsync(Optional statusFilter As String = "All Orders", Optional searchQuery As String = "") As Task(Of Integer)
        Return Await Task.Run(Function() GetTotalOnlineOrdersCount(statusFilter, searchQuery))
    End Function

    Public Async Function GetOnlineOrdersPagedAsync(limit As Integer, offset As Integer, Optional statusFilter As String = "All Orders", Optional searchQuery As String = "") As Task(Of List(Of OnlineOrder))
        Return Await Task.Run(Function() GetOnlineOrdersPaged(limit, offset, statusFilter, searchQuery))
    End Function

    Public Function GetTotalActiveOrdersCount() As Integer
        Dim query As String = "SELECT COUNT(*) AS TotalCount FROM orders WHERE OrderStatus IN ('Preparing', 'Serving', 'Served')"
        
        Try
            Using conn As New MySqlConnection(modDB.ConnectionString)
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    Dim result = cmd.ExecuteScalar()
                    If result IsNot Nothing AndAlso IsNumeric(result) Then
                        Return Convert.ToInt32(result)
                    End If
                End Using
            End Using
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine($"Error in GetTotalActiveOrdersCount: {ex.Message}")
        End Try
        Return 0
    End Function

    ''' <summary>
    ''' Async version of GetActiveOrdersPaged
    ''' </summary>
    Public Async Function GetActiveOrdersPagedAsync(limit As Integer, offset As Integer) As Task(Of List(Of Order))
        Return Await Task.Run(Function() GetActiveOrdersPaged(limit, offset))
    End Function

    ''' <summary>
    ''' Async version of GetTotalActiveOrdersCount
    ''' </summary>
    Public Async Function GetTotalActiveOrdersCountAsync() As Task(Of Integer)
        Return Await Task.Run(Function() GetTotalActiveOrdersCount())
    End Function

    ''' <summary>
    ''' Calculates and updates the PreparationTimeEstimate for an order based on its items' product PrepTime
    ''' </summary>
    Public Sub UpdateOrderPreparationTime(orderID As Integer)
        ' Query to get the MAX(PrepTime) from the products table for all items in the order
        Dim query As String = "UPDATE orders o " &
                             "SET o.PreparationTimeEstimate = (" &
                             "    SELECT MAX(p.PrepTime) " &
                             "    FROM orderdetails od " &
                             "    JOIN products p ON od.ProductID = p.ProductID " &
                             "    WHERE od.OrderID = @orderID" &
                             ") " &
                             "WHERE o.OrderID = @orderID"
        
        Try
            Using conn As New MySqlConnection(modDB.ConnectionString)
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@orderID", orderID)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine($"Failed to update prep time for Order #{orderID}: {ex.Message}")
        End Try
    End Sub
End Class
