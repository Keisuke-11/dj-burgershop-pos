Imports MySql.Data.MySqlClient
Imports System.Collections.Generic
Imports System.Threading.Tasks

Public Class ProductRepository

    ''' <summary>
    ''' Gets products with pagination and search support using Stored Procedure
    ''' </summary>
    Public Function GetProductsPaged(limit As Integer, offset As Integer, Optional category As String = "All", Optional search As String = "") As List(Of Product)
        Dim products As New List(Of Product)
        Dim safeCategory As String = If(category = "All", "", category)
        Dim safeSearch As String = If(String.IsNullOrEmpty(search), "", search)
        
        Dim query As String = "CALL GetProductsPaged(@limit, @offset, @category, @search)"
        
        Try
            Using conn As New MySqlConnection(modDB.ConnectionString)
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@limit", limit)
                    cmd.Parameters.AddWithValue("@offset", offset)
                    cmd.Parameters.AddWithValue("@category", safeCategory)
                    cmd.Parameters.AddWithValue("@search", safeSearch)
                    
                    Using adapter As New MySqlDataAdapter(cmd)
                        Dim table As New DataTable()
                        adapter.Fill(table)
                        
                        For Each row As DataRow In table.Rows
                            Dim product As New Product()
                            product.ProductID = Convert.ToInt32(row("ProductID"))
                            product.ProductName = row("ProductName").ToString()
                            product.Category = row("Category").ToString()
                            product.Price = Convert.ToDecimal(row("Price"))
                            product.Availability = row("Availability").ToString()
                            product.Image = If(IsDBNull(row("Image")), "", row("Image").ToString())
                            If table.Columns.Contains("PrepTime") Then
                                product.PrepTime = If(IsDBNull(row("PrepTime")), 0, Convert.ToInt32(row("PrepTime")))
                            End If
                            products.Add(product)
                        Next
                    End Using
                End Using
            End Using
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine($"Error in GetProductsPaged: {ex.Message}")
        End Try
        
        Return products
    End Function

    ''' <summary>
    ''' Async version of GetProductsPaged
    ''' </summary>
    Public Async Function GetProductsPagedAsync(limit As Integer, offset As Integer, Optional category As String = "All", Optional search As String = "") As Task(Of List(Of Product))
        Return Await Task.Run(Function() GetProductsPaged(limit, offset, category, search))
    End Function

    ''' <summary>
    ''' Gets total count of products for pagination
    ''' </summary>
    Public Function GetTotalProductsCount(Optional category As String = "All", Optional search As String = "") As Integer
        Dim query As String = "SELECT COUNT(*) AS TotalCount FROM products WHERE Availability = 'Available'"
        Dim paramList As New List(Of MySqlParameter)

        If category <> "All" AndAlso Not String.IsNullOrEmpty(category) Then
             query &= " AND Category = @category"
             paramList.Add(New MySqlParameter("@category", category))
        End If
        
        If Not String.IsNullOrEmpty(search) Then
            query &= " AND ProductName LIKE @search"
            paramList.Add(New MySqlParameter("@search", "%" & search & "%"))
        End If
        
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
            System.Diagnostics.Debug.WriteLine($"Error in GetTotalProductsCount: {ex.Message}")
        End Try
        Return 0
    End Function

    ''' <summary>
    ''' Legacy method support - Redirects to paged fetch (Fetching all is dangerous now)
    ''' Returning first 100 to avoid breaking UI that expects a list.
    ''' </summary>
    ''' <summary>
    ''' Load ALL products for buffered/in-memory use.
    ''' </summary>
    Public Function GetAllProducts() As List(Of Product)
        Dim products As New List(Of Product)
        Dim query As String = "SELECT * FROM products WHERE Availability = 'Available'"
        
        Try
            Using conn As New MySqlConnection(modDB.ConnectionString)
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    Using adapter As New MySqlDataAdapter(cmd)
                        Dim table As New DataTable()
                        adapter.Fill(table)
                        
                        For Each row As DataRow In table.Rows
                            Dim product As New Product()
                            product.ProductID = Convert.ToInt32(row("ProductID"))
                            product.ProductName = row("ProductName").ToString()
                            product.Category = row("Category").ToString()
                            product.Price = Convert.ToDecimal(row("Price"))
                            product.Availability = row("Availability").ToString()
                            product.Image = If(IsDBNull(row("Image")), "", row("Image").ToString())
                            If table.Columns.Contains("PrepTime") Then
                                product.PrepTime = If(IsDBNull(row("PrepTime")), 0, Convert.ToInt32(row("PrepTime")))
                            End If
                            products.Add(product)
                        Next
                    End Using
                End Using
            End Using
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine($"Error in GetAllProducts: {ex.Message}")
        End Try
        
        Return products
    End Function
    
    Public Async Function GetAllProductsAsync() As Task(Of List(Of Product))
         ' Use the Sync implementation which uses SELECT * (ensuring PrepTime is loaded)
         Return Await Task.Run(Function() GetAllProducts()) 
    End Function

    Public Function GetProductsByCategory(category As String) As List(Of Product)
        If category = "All" Then Return GetAllProducts()
        
        Dim products As New List(Of Product)
        Dim query As String = "SELECT * FROM products WHERE Category = @category AND Availability = 'Available'"
        
        Try
            Using conn As New MySqlConnection(modDB.ConnectionString)
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@category", category)
                    Using adapter As New MySqlDataAdapter(cmd)
                        Dim table As New DataTable()
                        adapter.Fill(table)
                        
                        For Each row As DataRow In table.Rows
                            Dim product As New Product()
                            product.ProductID = Convert.ToInt32(row("ProductID"))
                            product.ProductName = row("ProductName").ToString()
                            product.Category = row("Category").ToString()
                            product.Price = Convert.ToDecimal(row("Price"))
                            product.Availability = row("Availability").ToString()
                            product.Image = If(IsDBNull(row("Image")), "", row("Image").ToString())
                            If table.Columns.Contains("PrepTime") Then
                                product.PrepTime = If(IsDBNull(row("PrepTime")), 0, Convert.ToInt32(row("PrepTime")))
                            End If
                            products.Add(product)
                        Next
                    End Using
                End Using
            End Using
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine($"Error in GetProductsByCategory: {ex.Message}")
        End Try
        Return products
    End Function
    
    Public Async Function GetProductsByCategoryAsync(category As String) As Task(Of List(Of Product))
         ' Use the Sync implementation which uses SELECT *
         Return Await Task.Run(Function() GetProductsByCategory(category))
    End Function

    Public Sub RefreshCache()
        ' No-op: Caching service removed.
    End Sub

    Public Async Function PreloadCacheAsync() As Task
        ' No-op
        Await Task.CompletedTask
    End Function
    
End Class
