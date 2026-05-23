Imports MySql.Data.MySqlClient
Imports System.Collections.Generic

Public Class ReportActivityItem
    Public Property ID As String
    Public Property Type As String
    Public Property Description As String
    Public Property Time As DateTime
    Public Property Amount As Decimal
    Public Property Status As String
End Class

Public Class ReportRepository
    ''' <summary>
    ''' Gets today's orders and reservations combined, paginated, and sorted by time descending
    ''' </summary>
    Public Function GetTodayActivityPaged(limit As Integer, offset As Integer) As List(Of ReportActivityItem)
        Dim items As New List(Of ReportActivityItem)
        
        Dim query As String = "SELECT 'Order' as Type, OrderID as ID, ItemsOrderedCount as Description, OrderTime as Time, TotalAmount as Amount, OrderStatus as Status " &
                              "FROM orders WHERE DATE(OrderDate) = CURDATE() AND OrderStatus != 'Cancelled' " &
                              "UNION ALL " &
                              "SELECT 'Reservation' as Type, ReservationID as ID, CONCAT(NumberOfGuests, ' Guests') as Description, ReservationTime as Time, " &
                              "COALESCE((SELECT SUM(ri.Quantity * ri.UnitPrice) FROM reservation_items ri WHERE ri.ReservationID = r.ReservationID), 0) as Amount, " &
                              "ReservationStatus as Status " &
                              "FROM reservation r WHERE DATE(ReservationDate) = CURDATE() AND ReservationStatus IN ('Accepted', 'Confirmed', 'Completed') " &
                              "ORDER BY Time DESC LIMIT @limit OFFSET @offset"
                              
        Try
            Using conn As New MySqlConnection(modDB.ConnectionString)
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@limit", limit)
                    cmd.Parameters.AddWithValue("@offset", offset)
                    Using reader = cmd.ExecuteReader()
                        While reader.Read()
                            items.Add(New ReportActivityItem With {
                                .Type = reader("Type").ToString(),
                                .ID = reader("ID").ToString(),
                                .Description = reader("Description").ToString(),
                                .Time = DateTime.Today.Add(CType(reader("Time"), TimeSpan)),
                                .Amount = Convert.ToDecimal(reader("Amount")),
                                .Status = reader("Status").ToString()
                            })
                        End While
                    End Using
                End Using
            End Using
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine($"Error in GetTodayActivityPaged: {ex.Message}")
        End Try
        
        Return items
    End Function

    ''' <summary>
    ''' Gets total count of today's items (orders + reservations)
    ''' </summary>
    Public Function GetTotalTodayActivityCount() As Integer
        Dim query As String = "SELECT " &
                              "(SELECT COUNT(*) FROM orders WHERE DATE(OrderDate) = CURDATE() AND OrderStatus != 'Cancelled') + " &
                              "(SELECT COUNT(*) FROM reservation WHERE DATE(ReservationDate) = CURDATE() AND ReservationStatus IN ('Accepted', 'Confirmed', 'Completed'))"
        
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
            System.Diagnostics.Debug.WriteLine($"Error in GetTotalTodayActivityCount: {ex.Message}")
        End Try
        Return 0
    End Function
End Class
