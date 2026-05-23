Imports System.IO
Imports System.Collections.Generic
Imports System.Linq
Imports System.Reflection

Public Class ReservationSelectOrder
    Private productRepository As New ProductRepository()
    Private orderRepository As New OrderRepository()

    ' Store current order items
    Private orderItems As New List(Of OrderItem)
    Private currentOrderType As String = "" ' "Dine-in" or "Takeout"
    Private isLoading As Boolean = False

    ' Custom Scrollbar variables
    Private isDragging As Boolean = False
    Private lastMouseX As Integer
    Private customScrollbar As Panel
    Private scrollThumb As Panel

    ''' <summary>
    ''' Loads products from database when form loads
    ''' </summary>
    Private Async Sub ReservationSelectOrder_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Set form properties for dialog behavior
        Me.FormBorderStyle = FormBorderStyle.Sizable
        Me.WindowState = FormWindowState.Maximized
        Me.MinimizeBox = False
        Me.StartPosition = FormStartPosition.CenterParent

        ' Enable double buffering for smoother scrolling
        GetType(Control).GetProperty("DoubleBuffered", BindingFlags.NonPublic Or BindingFlags.Instance).SetValue(Panel2, True, Nothing)
        GetType(Control).GetProperty("DoubleBuffered", BindingFlags.NonPublic Or BindingFlags.Instance).SetValue(TableLayoutPanel3, True, Nothing)

        ' Initialize drag-to-scroll
        SetupDragToScroll()

        ' Create custom scrollbar
        CreateSlidingScrollbar()

        ' Refresh cache to ensure inventory status is up to date
        productRepository.RefreshCache()

        ' Load products asynchronously
        Await LoadProductsAsync("All")

        ' Set default total to 0
        UpdateTotal()

        ' Hide redundant labels in summary panel
        If Label40 IsNot Nothing Then Label40.Visible = False
        If Label41 IsNot Nothing Then Label41.Visible = False
    End Sub

    ''' <summary>
    ''' Async version of LoadProducts for non-blocking UI
    ''' </summary>
    Private Async Function LoadProductsAsync(category As String) As Task
        If isLoading Then Return
        isLoading = True

        Try
            ' Show loading indicator
            ShowLoadingIndicator(True)

            ' Load products in background thread
            Dim products As List(Of Product) = Await productRepository.GetProductsByCategoryAsync(category)

            ' Check inventory status asynchronously
            Await Task.Run(Sub()
                               Dim invService As New InventoryService()
                               invService.CheckInventoryForProducts(products)
                           End Sub)

            ' Update UI on UI thread
            DisplayProducts(products)

        Catch ex As Exception
            MessageBox.Show($"Error loading products: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            ShowLoadingIndicator(False)
            isLoading = False
        End Try
    End Function

    ''' <summary>
    ''' Shows/hides loading indicator
    ''' </summary>
    Private Sub ShowLoadingIndicator(show As Boolean)
        If show Then
            lblSubHeader.Text = "Loading products..."
            TableLayoutPanel3.Visible = False
        Else
            lblSubHeader.Text = "Select items for the reservation"
            TableLayoutPanel3.Visible = True
        End If
        Application.DoEvents()
    End Sub

    ''' <summary>
    ''' Loads products from database and displays them
    ''' </summary>
    Private Sub LoadProducts(category As String)
        Try
            Dim products As List(Of Product)
            If category = "All" Then
                products = productRepository.GetAllProducts()
            Else
                products = productRepository.GetProductsByCategory(category)
            End If

            ' Explicitly re-check inventory to ensure fresh status
            Dim inventoryService As New InventoryService()
            inventoryService.CheckInventoryForProducts(products)

            DisplayProducts(products)
        Catch ex As Exception
            MessageBox.Show($"Error loading products: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' <summary>
    ''' Displays products in the TableLayoutPanel3
    ''' </summary>
    Private Sub DisplayProducts(products As List(Of Product))
        TableLayoutPanel3.Controls.Clear()
        TableLayoutPanel3.RowStyles.Clear()
        TableLayoutPanel3.ColumnStyles.Clear()

        ' Set up 4 columns with equal percentage width
        TableLayoutPanel3.ColumnCount = 4
        For i As Integer = 0 To 3
            TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0F))
        Next

        Dim rowCount As Integer = Math.Ceiling(products.Count / 4.0)
        TableLayoutPanel3.RowCount = Math.Max(rowCount, 1)

        For i As Integer = 0 To rowCount - 1
            TableLayoutPanel3.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        Next

        Dim col As Integer = 0
        Dim row As Integer = 0

        For Each product As Product In products
            Dim productPanel As Panel = CreateProductPanel(product)
            productPanel.Dock = DockStyle.None
            productPanel.Anchor = AnchorStyles.Top
            productPanel.Margin = New Padding(10)
            TableLayoutPanel3.Controls.Add(productPanel, col, row)

            col += 1
            If col >= 4 Then
                col = 0
                row += 1
            End If
        Next
    End Sub

    Private Function CreateProductPanel(product As Product) As Panel
        Dim panel As New Panel With {
            .Size = New Size(240, 280),
            .BorderStyle = BorderStyle.None,
            .Margin = New Padding(10),
            .BackColor = Color.White,
            .Tag = product
        }

        ' Add subtle shadow/border effect via Paint event or just use a border
        panel.Region = New Region(New Rectangle(0, 0, panel.Width, panel.Height)) ' Basic rounded corners could be added here

        ' Image with better fit
        Dim pb As New PictureBox With {
            .Size = New Size(240, 160),
            .Location = New Point(0, 0),
            .SizeMode = PictureBoxSizeMode.StretchImage,
            .Cursor = Cursors.Hand,
            .BackColor = Color.FromArgb(245, 245, 245)
        }

        ' Set initial placeholder
        pb.BackColor = Color.LightGray

        ' Load image asynchronously
        If Not String.IsNullOrEmpty(product.Image) Then
            LoadImageAsync(pb, product.Image)
        End If

        ' Handle click events
        AddHandler pb.Click, Sub(sender, e) HandleProductClick(product)

        ' Name - Better wrapping
        Dim lblName As New Label With {
            .Text = product.ProductName,
            .Font = New Font("Segoe UI Semibold", 10, FontStyle.Bold),
            .Location = New Point(10, 170),
            .Size = New Size(220, 45),
            .AutoEllipsis = True
        }

        ' Price - Premium styling
        Dim lblPrice As New Label With {
            .Text = $"₱{product.Price:F2}",
            .Font = New Font("Segoe UI", 12, FontStyle.Bold),
            .ForeColor = Color.FromArgb(192, 0, 0),
            .Location = New Point(10, 215),
            .AutoSize = True
        }

        ' Category/Stock Label
        Dim lblInfo As New Label With {
            .Text = If(product.HasSufficientInventory, product.Category, "OUT OF STOCK"),
            .Font = New Font("Segoe UI", 8, If(product.HasSufficientInventory, FontStyle.Regular, FontStyle.Bold)),
            .ForeColor = If(product.HasSufficientInventory, Color.Gray, Color.Red),
            .Location = New Point(10, 245),
            .AutoSize = True
        }

        If Not product.HasSufficientInventory Then
            panel.Enabled = False
            panel.BackColor = Color.FromArgb(250, 250, 250)
            pb.Image = Nothing ' Or a grayscale version
        End If

        panel.Controls.AddRange({pb, lblName, lblPrice, lblInfo})

        ' Make entire panel interactive
        For Each ctrl As Control In panel.Controls
            AddHandler ctrl.Click, Sub(sender, e) HandleProductClick(product)
        Next
        AddHandler panel.Click, Sub(sender, e) HandleProductClick(product)

        Return panel
    End Function

    Private Sub HandleProductClick(product As Product)
        If Not product.HasSufficientInventory Then
            MessageBox.Show("This product cannot be selected due to insufficient inventory." & vbCrLf & "See @Inventory_alerts.sql for details.", "Out of Stock", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        AddProductToOrder(product)
    End Sub

    ''' <summary>
    ''' Loads image in background thread to avoid UI freeze
    ''' </summary>
    Private Async Sub LoadImageAsync(pb As PictureBox, imagePath As String)
        Try
            Await Task.Run(Sub()
                               Try
                                   ' Extract filename and build path
                                   Dim filename As String = Path.GetFileName(imagePath)
                                   Dim fullPath As String = Path.Combine("C:\xampp\htdocs\products_image\products", filename)

                                   If File.Exists(fullPath) Then
                                       ' Load image into memory stream to avoid locking file
                                       Dim bytes = File.ReadAllBytes(fullPath)
                                       Dim ms As New MemoryStream(bytes)
                                       Dim img = Image.FromStream(ms)

                                       ' Update UI safely
                                       pb.Invoke(Sub()
                                                     pb.Image = img
                                                 End Sub)
                                   End If
                               Catch ex As Exception
                                   ' Ignore errors, keep placeholder
                               End Try
                           End Sub)
        Catch ex As Exception
            ' Ignore task errors
        End Try
    End Sub

    ''' <summary>
    ''' Adds a product to the order
    ''' </summary>
    Private Sub AddProductToOrder(product As Product)
        Dim existingItem = orderItems.FirstOrDefault(Function(item) item.ProductName = product.ProductName)

        If existingItem IsNot Nothing Then
            existingItem.Quantity += 1
        Else
            Dim newItem As New OrderItem With {
                .ProductID = product.ProductID,
                .ProductName = product.ProductName,
                .Quantity = 1,
                .UnitPrice = product.Price,
                .Category = product.Category,
                .PrepTime = product.PrepTime
            }
            orderItems.Add(newItem)
        End If

        UpdateOrderDisplay()
        UpdateTotal()
    End Sub

    ''' <summary>
    ''' Updates the order items display in Panel13
    ''' </summary>
    Private Sub UpdateOrderDisplay()
        TableLayoutPanel5.Controls.Clear()
        TableLayoutPanel5.RowStyles.Clear()

        ' Ensure Panel13 handles the scroll
        Panel13.AutoScroll = True

        For Each item In orderItems
            ' Main Item Panel
            Dim itemPanel As New Panel With {
                .Size = New Size(TableLayoutPanel5.Width - 30, 70),
                .Margin = New Padding(0, 0, 0, 0),
                .BackColor = Color.White
            }

            ' Separator Line (Top)
            Dim separator As New Panel With {
                .Size = New Size(itemPanel.Width, 1),
                .Location = New Point(0, 0),
                .BackColor = Color.FromArgb(240, 240, 240),
                .Dock = DockStyle.Top
            }
            itemPanel.Controls.Add(separator)

            ' Product Name
            Dim lblName As New Label With {
                .Text = item.ProductName,
                .Font = New Font("Segoe UI Semibold", 10, FontStyle.Bold),
                .Location = New Point(10, 15),
                .Size = New Size(180, 25),
                .AutoEllipsis = True
            }

            ' Price
            Dim lblPrice As New Label With {
                .Text = $"₱{item.UnitPrice:F2}",
                .Font = New Font("Segoe UI", 9),
                .ForeColor = Color.Gray,
                .Location = New Point(10, 40),
                .AutoSize = True
            }

            ' Quantity Controls Panel (Right Aligned)
            Dim pnlQty As New Panel With {
                .Size = New Size(110, 36),
                .Location = New Point(itemPanel.Width - 120, 17),
                .BackColor = Color.FromArgb(250, 250, 250)
            }

            ' Plus Button (PictureBox)
            Dim btnPlus As New PictureBox With {
                .Size = New Size(24, 24),
                .Location = New Point(78, 6),
                .Image = My.Resources.add,
                .SizeMode = PictureBoxSizeMode.StretchImage,
                .Cursor = Cursors.Hand
            }

            ' Quantity TextBox (Editable)
            Dim txtQty As New TextBox With {
                .Text = item.Quantity.ToString(),
                .Font = New Font("Segoe UI", 10, FontStyle.Bold),
                .Location = New Point(32, 8),
                .Size = New Size(46, 20),
                .TextAlign = HorizontalAlignment.Center,
                .BorderStyle = BorderStyle.None,
                .BackColor = Color.FromArgb(250, 250, 250)
            }

            ' Minus Button (PictureBox)
            Dim btnMinus As New PictureBox With {
                .Size = New Size(24, 24),
                .Location = New Point(8, 6),
                .Image = My.Resources.minus_circle,
                .SizeMode = PictureBoxSizeMode.StretchImage,
                .Cursor = Cursors.Hand
            }

            ' Logic
            Dim currentItem = item

            ' Handle manual text change
            AddHandler txtQty.TextChanged, Sub(sender, e)
                                               Dim newQty As Integer
                                               If Integer.TryParse(txtQty.Text, newQty) AndAlso newQty > 0 Then
                                                   currentItem.Quantity = newQty
                                                   UpdateTotal()
                                               End If
                                           End Sub

            AddHandler btnPlus.Click, Sub(sender, e)
                                          currentItem.Quantity += 1
                                          txtQty.Text = currentItem.Quantity.ToString()
                                      End Sub

            AddHandler btnMinus.Click, Sub(sender, e)
                                           If currentItem.Quantity > 1 Then
                                               currentItem.Quantity -= 1
                                               txtQty.Text = currentItem.Quantity.ToString()
                                           Else
                                               orderItems.Remove(currentItem)
                                               UpdateOrderDisplay()
                                               UpdateTotal()
                                           End If
                                       End Sub

            pnlQty.Controls.AddRange({btnPlus, txtQty, btnMinus})
            itemPanel.Controls.AddRange({lblName, lblPrice, pnlQty})

            TableLayoutPanel5.RowStyles.Add(New RowStyle(SizeType.AutoSize))
            TableLayoutPanel5.Controls.Add(itemPanel)
        Next
    End Sub

    Private Sub UpdateTotal()
        Dim total As Decimal = 0
        If orderItems IsNot Nothing Then
            total = orderItems.Sum(Function(i) i.UnitPrice * i.Quantity)
        End If

        Dim totalStr As String = $"₱{total:N2}"

        If lblTotalValue IsNot Nothing Then
            lblTotalValue.Text = totalStr
        End If

        ' Also update Label41 just in case, though it might be hidden
        If Label41 IsNot Nothing Then
            Label41.Text = totalStr
        End If
    End Sub

    Private Async Sub btnAll_Click(sender As Object, e As EventArgs) Handles btnAll.Click
        Await LoadProductsAsync("All")
        HighlightCategoryButton(btnAll)
    End Sub

    Private Async Sub btnBurgers_Click(sender As Object, e As EventArgs) Handles btnBurgers.Click
        Await LoadProductsAsync("Burgers")
        HighlightCategoryButton(btnBurgers)
    End Sub

    Private Async Sub btnSides_Click(sender As Object, e As EventArgs) Handles btnSides.Click
        Await LoadProductsAsync("Sides")
        HighlightCategoryButton(btnSides)
    End Sub

    Private Async Sub btnSilogMeals_Click(sender As Object, e As EventArgs) Handles btnSilogMeals.Click
        Await LoadProductsAsync("Silog Meals")
        HighlightCategoryButton(btnSilogMeals)
    End Sub

    Private Async Sub btnDrinks_Click(sender As Object, e As EventArgs) Handles btnDrinks.Click
        Await LoadProductsAsync("Drinks")
        HighlightCategoryButton(btnDrinks)
    End Sub

    Private Sub HighlightCategoryButton(selectedButton As Button)
        ' Reset all category buttons
        btnAll.BackColor = Color.White
        btnBurgers.BackColor = Color.White
        btnSides.BackColor = Color.White
        btnSilogMeals.BackColor = Color.White
        btnDrinks.BackColor = Color.White

        btnAll.ForeColor = Color.Black
        btnBurgers.ForeColor = Color.Black
        btnSides.ForeColor = Color.Black
        btnSilogMeals.ForeColor = Color.Black
        btnDrinks.ForeColor = Color.Black

        ' Highlight selected button
        selectedButton.BackColor = Color.FromArgb(255, 0, 0)
        selectedButton.ForeColor = Color.White
    End Sub

    Private Sub btnDineIn_Click(sender As Object, e As EventArgs) Handles btnDineIn.Click
        currentOrderType = "Dine-in"
        btnDineIn.BackColor = Color.FromArgb(255, 0, 0)
        btnTakeOut.BackColor = Color.WhiteSmoke
    End Sub

    Private Sub btnTakeOut_Click(sender As Object, e As EventArgs) Handles btnTakeOut.Click
        currentOrderType = "Takeout"
        btnTakeOut.BackColor = Color.FromArgb(255, 0, 0)
        btnDineIn.BackColor = Color.WhiteSmoke
    End Sub

    Private Sub btnCheckout_Click(sender As Object, e As EventArgs) Handles btnContinue.Click
        If orderItems.Count = 0 Then
            MessageBox.Show("Please add items to the reservation order.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' For reservations, we just collect the items and close the dialog
        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub

    ''' <summary>
    ''' Returns the selected items as ReservationItems for the reservation
    ''' </summary>
    Public Function GetSelectedItems() As List(Of ReservationItem)
        Dim reservationItems As New List(Of ReservationItem)

        For Each orderItem In orderItems
            Dim resItem As New ReservationItem With {
                .ProductName = orderItem.ProductName,
                .Quantity = orderItem.Quantity,
                .UnitPrice = orderItem.UnitPrice,
                .TotalPrice = orderItem.Quantity * orderItem.UnitPrice,
                .ProductID = orderItem.ProductID
            }
            reservationItems.Add(resItem)
        Next

        Return reservationItems
    End Function

    ''' <summary>
    ''' Pre-populates the order items list from existing reservation items
    ''' </summary>
    Public Sub SetPreSelectedItems(items As List(Of ReservationItem))
        If items Is Nothing Then Return

        orderItems.Clear()
        For Each item In items
            orderItems.Add(New OrderItem With {
                .ProductName = item.ProductName,
                .Quantity = item.Quantity,
                .UnitPrice = item.UnitPrice,
                .ProductID = item.ProductID
            })
        Next

        UpdateOrderDisplay()
        UpdateTotal()
    End Sub

    Private Sub btnCancelOrder_Click(sender As Object, e As EventArgs) Handles btnCancelOrder.Click
        If MessageBox.Show("Are you sure you want to cancel this order?", "Confirm Cancel", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            ResetOrder()
        End If
    End Sub

    Private Sub ResetOrder()
        orderItems.Clear()
        currentOrderType = ""
        UpdateOrderDisplay()
        UpdateTotal()
        btnDineIn.BackColor = Color.WhiteSmoke
        btnTakeOut.BackColor = Color.WhiteSmoke
    End Sub

    ' --- Scrolling Logic ---

    Private Sub SetupDragToScroll()
        AddHandler Panel2.MouseDown, AddressOf OnMenuMouseDown
        AddHandler Panel2.MouseMove, AddressOf OnMenuMouseMove
        AddHandler Panel2.MouseUp, AddressOf OnMenuMouseUp
        AddHandler TableLayoutPanel3.MouseDown, AddressOf OnMenuMouseDown
        AddHandler TableLayoutPanel3.MouseMove, AddressOf OnMenuMouseMove
        AddHandler TableLayoutPanel3.MouseUp, AddressOf OnMenuMouseUp

        ' Update scrollbar on scroll
        AddHandler Panel2.Scroll, Sub() UpdateScrollbarPosition()
        ' Also handle mouse wheel
        AddHandler Panel2.MouseWheel, Sub() UpdateScrollbarPosition()
    End Sub

    Private Sub OnMenuMouseDown(sender As Object, e As MouseEventArgs)
        If e.Button = MouseButtons.Left Then
            isDragging = True
            lastMouseX = e.X
        End If
    End Sub

    Private Sub OnMenuMouseMove(sender As Object, e As MouseEventArgs)
        If isDragging Then
            Dim deltaX As Integer = lastMouseX - e.X
            Dim newScrollX As Integer = Panel2.HorizontalScroll.Value + deltaX

            ' Clamp values
            If newScrollX < Panel2.HorizontalScroll.Minimum Then newScrollX = Panel2.HorizontalScroll.Minimum
            If newScrollX > Panel2.HorizontalScroll.Maximum Then newScrollX = Panel2.HorizontalScroll.Maximum

            Panel2.HorizontalScroll.Value = newScrollX
            UpdateScrollbarPosition()
        End If
    End Sub

    Private Sub OnMenuMouseUp(sender As Object, e As MouseEventArgs)
        isDragging = False
    End Sub

    Private Sub CreateSlidingScrollbar()
        ' Hide default scrollbars but keep scrolling functionality
        Panel2.AutoScroll = True
        Panel2.VerticalScroll.Visible = False
        Panel2.HorizontalScroll.Visible = False

        ' Scrollbar background
        customScrollbar = New Panel With {
            .Height = 8,
            .Width = Panel2.Width - 100,
            .BackColor = Color.FromArgb(240, 240, 240),
            .Location = New Point(Panel2.Left + 50, Panel2.Bottom - 15),
            .Name = "customScrollbar",
            .Anchor = AnchorStyles.Bottom Or AnchorStyles.Left ' Ensure it stays relative
        }

        ' Scrollbar thumb
        scrollThumb = New Panel With {
            .Height = 8,
            .Width = 50,
            .BackColor = Color.FromArgb(192, 0, 0),
            .Location = New Point(0, 0),
            .Cursor = Cursors.Hand
        }

        customScrollbar.Controls.Add(scrollThumb)
        Panel1.Controls.Add(customScrollbar)
        customScrollbar.BringToFront() ' Ensure it's on top of everything in Panel1
    End Sub

    Private Sub UpdateScrollbarPosition()
        If customScrollbar Is Nothing OrElse scrollThumb Is Nothing Then Return

        Dim totalWidth As Integer = TableLayoutPanel3.Width
        Dim visibleWidth As Integer = Panel2.Width

        If totalWidth <= visibleWidth Then
            customScrollbar.Visible = False
            Return
        End If

        customScrollbar.Visible = True
        Dim maxScroll As Integer = totalWidth - visibleWidth
        Dim scrollPct As Double = Panel2.HorizontalScroll.Value / Math.Max(1, maxScroll)

        ' Update thumb width based on visible ratio
        Dim thumbWidth As Integer = Math.Max(30, (visibleWidth / totalWidth) * customScrollbar.Width)
        scrollThumb.Width = thumbWidth

        ' Update thumb position
        Dim maxThumbPos As Integer = customScrollbar.Width - scrollThumb.Width
        scrollThumb.Left = CInt(scrollPct * maxThumbPos)
    End Sub
End Class
