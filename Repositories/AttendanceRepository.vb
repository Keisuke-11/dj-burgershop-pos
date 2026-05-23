Imports MySql.Data.MySqlClient

''' <summary>
''' Repository for employee attendance tracking operations
''' </summary>
Public Class AttendanceRepository

    ''' <summary>
    ''' Records employee time-in (clock in)
    ''' </summary>
    Public Function RecordTimeIn(employeeID As Integer) As Integer
        Try
            Dim query As String = "
                INSERT INTO employeeattendance (
                    EmployeeID, Date, TimeIn, Status
                ) VALUES (
                    @EmployeeID, @Date, @TimeIn, @Status
                )"

            Using conn As New MySqlConnection(modDB.ConnectionString)
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@EmployeeID", employeeID)
                    cmd.Parameters.AddWithValue("@Date", DateTime.Now.Date)
                    ' TimeIn column is TIME in MySQL -> pass TimeSpan
                    cmd.Parameters.AddWithValue("@TimeIn", DateTime.Now.TimeOfDay)
                    cmd.Parameters.AddWithValue("@Status", "Present")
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
            Throw New Exception($"Error recording time-in: {ex.Message}", ex)
        End Try
    End Function

    ''' <summary>
    ''' Records employee time-out (clock out)
    ''' </summary>
    Public Sub RecordTimeOut(employeeID As Integer, attendanceID As Integer)
        Try
            Dim timeOut As DateTime = DateTime.Now
            Dim workHours As Decimal = 0

            Using conn As New MySqlConnection(modDB.ConnectionString)
                conn.Open()
                
                ' Calculate work hours
                Dim timeInQuery As String = "SELECT Date, TimeIn FROM employeeattendance WHERE AttendanceID = @AttendanceID"
                Using cmdTimeIn As New MySqlCommand(timeInQuery, conn)
                    cmdTimeIn.Parameters.AddWithValue("@AttendanceID", attendanceID)
                    Using reader = cmdTimeIn.ExecuteReader()
                        If reader.Read() Then
                            Dim recordDate As DateTime = If(IsDBNull(reader("Date")), DateTime.Now.Date, Convert.ToDateTime(reader("Date")))

                            ' MySQL TIME -> TimeSpan
                            If Not IsDBNull(reader("TimeIn")) Then
                                Dim tsIn As TimeSpan = CType(reader("TimeIn"), TimeSpan)
                                Dim timeIn As DateTime = recordDate.Date.Add(tsIn)
                                workHours = CDec((timeOut - timeIn).TotalHours)
                            End If
                        End If
                    End Using
                End Using

                ' Update attendance record
                Dim hasWorkHours As Boolean = modDB.ColumnExists("employeeattendance", "WorkHours")
                Dim query As String
                If hasWorkHours Then
                    query = "
                        UPDATE employeeattendance 
                        SET TimeOut = @TimeOut, WorkHours = @WorkHours
                        WHERE AttendanceID = @AttendanceID AND EmployeeID = @EmployeeID"
                Else
                    query = "
                        UPDATE employeeattendance 
                        SET TimeOut = @TimeOut
                        WHERE AttendanceID = @AttendanceID AND EmployeeID = @EmployeeID"
                End If

                Using cmdUpdate As New MySqlCommand(query, conn)
                    ' TimeOut column is TIME in MySQL -> pass TimeSpan
                    cmdUpdate.Parameters.AddWithValue("@TimeOut", timeOut.TimeOfDay)
                    If hasWorkHours Then
                        cmdUpdate.Parameters.AddWithValue("@WorkHours", workHours)
                    End If
                    cmdUpdate.Parameters.AddWithValue("@AttendanceID", attendanceID)
                    cmdUpdate.Parameters.AddWithValue("@EmployeeID", employeeID)
                    cmdUpdate.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            Throw New Exception($"Error recording time-out: {ex.Message}", ex)
        End Try
    End Sub

    ''' <summary>
    ''' Checks if employee has already clocked in today
    ''' </summary>
    Public Function GetTodaysAttendance(employeeID As Integer) As AttendanceRecord
        Try
            Dim query As String = "
                SELECT AttendanceID, TimeIn, TimeOut 
                FROM employeeattendance 
                WHERE EmployeeID = @EmployeeID 
                AND DATE(Date) = CURDATE()
                LIMIT 1"

            Using conn As New MySqlConnection(modDB.ConnectionString)
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@EmployeeID", employeeID)
                    Using reader = cmd.ExecuteReader()
                        If reader.Read() Then
                            ' MySQL TIME column is returned as System.TimeSpan in .NET
                            ' We need to combine it with a Date to get a DateTime
                            Dim recordDate As DateTime = DateTime.Today ' Or fetch from DB if needed
                            
                            Dim attendance As New AttendanceRecord With {
                                .AttendanceID = Convert.ToInt32(reader("AttendanceID"))
                            }

                            If Not IsDBNull(reader("TimeIn")) Then
                                Dim ts = CType(reader("TimeIn"), TimeSpan)
                                attendance.TimeIn = recordDate.Date.Add(ts)
                            Else
                                attendance.TimeIn = DateTime.MinValue
                            End If

                            If Not IsDBNull(reader("TimeOut")) Then
                                Dim ts = CType(reader("TimeOut"), TimeSpan)
                                attendance.TimeOut = recordDate.Date.Add(ts)
                            Else
                                attendance.TimeOut = DateTime.MinValue
                            End If

                            Return attendance
                        End If
                    End Using
                End Using
            End Using

            Return Nothing
        Catch ex As Exception
            Throw New Exception($"Error checking today's attendance: {ex.Message}", ex)
        End Try
    End Function

    ''' <summary>
    ''' Gets attendance records for an employee within a date range
    ''' </summary>
    Public Function GetAttendanceHistory(employeeID As Integer, startDate As DateTime, endDate As DateTime) As List(Of AttendanceRecord)
        Try
            Dim query As String = "
                SELECT AttendanceID, Date, TimeIn, TimeOut, Status, WorkHours, Notes
                FROM employeeattendance 
                WHERE EmployeeID = @EmployeeID 
                AND Date BETWEEN @StartDate AND @EndDate
                ORDER BY Date DESC"

            Dim records As New List(Of AttendanceRecord)

            Using conn As New MySqlConnection(modDB.ConnectionString)
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@EmployeeID", employeeID)
                    cmd.Parameters.AddWithValue("@StartDate", startDate.Date)
                    cmd.Parameters.AddWithValue("@EndDate", endDate.Date)
                    
                    Using reader = cmd.ExecuteReader()
                        While reader.Read()
                            Dim recordDate As DateTime = Convert.ToDateTime(reader("Date"))
                            Dim attendance As New AttendanceRecord With {
                                .AttendanceID = Convert.ToInt32(reader("AttendanceID")),
                                .AttendanceDate = recordDate,
                                .Status = reader("Status").ToString(),
                                .WorkHours = If(IsDBNull(reader("WorkHours")), 0D, Convert.ToDecimal(reader("WorkHours"))),
                                .Notes = If(IsDBNull(reader("Notes")), "", reader("Notes").ToString())
                            }

                            If Not IsDBNull(reader("TimeIn")) Then
                                Dim ts = CType(reader("TimeIn"), TimeSpan)
                                attendance.TimeIn = recordDate.Date.Add(ts)
                            Else
                                attendance.TimeIn = DateTime.MinValue
                            End If

                            If Not IsDBNull(reader("TimeOut")) Then
                                Dim ts = CType(reader("TimeOut"), TimeSpan)
                                attendance.TimeOut = recordDate.Date.Add(ts)
                            Else
                                attendance.TimeOut = DateTime.MinValue
                            End If

                            records.Add(attendance)
                        End While
                    End Using
                End Using
            End Using

            Return records
        Catch ex As Exception
            Throw New Exception($"Error retrieving attendance history: {ex.Message}", ex)
        End Try
    End Function
End Class

''' <summary>
''' Data class for attendance record
''' </summary>
Public Class AttendanceRecord
    Public Property AttendanceID As Integer
    Public Property AttendanceDate As DateTime
    Public Property TimeIn As DateTime
    Public Property TimeOut As DateTime
    Public Property Status As String
    Public Property WorkHours As Decimal
    Public Property Notes As String
End Class
