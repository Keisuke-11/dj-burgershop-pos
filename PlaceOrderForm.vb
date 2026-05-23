Imports System.IO
Imports System.Collections.Generic
Imports System.Linq
Imports System.Reflection

Public Class PlaceOrderForm
    Private productRepository As New ProductRepository()
    Private orderRepository As New OrderRepository()
    Private inventoryService As New InventoryService()

    ' Store current order items
    Private orderItems As New List(Of OrderItem)
    Private currentOrderType As String = "" ' "Dine-in" or "Takeout"
    Private currentCategory As String = "All" ' Track the active product category for post-order refresh
    Private isLoading As Boolean = False

    ' Drag-to-scroll ("sliding") support for Panel2
    Private isDraggingPanel2 As Boolean = False
    Private dragStartPoint As Point
    Private dragStartScroll As Point

    ''' <summary>
    ''' Loads products from database when form loads
    ''' </summary>
    Private Async Sub PlaceOrderForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Enable double buffering for smoother scrolling
        GetType(Control).GetProperty("DoubleBuffered", BindingFlags.NonPublic Or BindingFlags.Instance).SetValue(TableLayoutPanel3, True, Nothing)

        ' Initialize order items list
        orderItems = New List(Of OrderItem)

        ' The designer currently has two dock-filled panels on the right side (`Panel16` and `Panel21`).
        ' `Panel21` sits on top and can hide the real order container (`Panel23` inside `Panel16`).
        If Panel21 IsNot Nothing Then Panel21.Visible = False
        If Panel16 IsNot Nothing Then Panel16.BringToFront()

        ' Ensure main containers fill their table cells for maximized view
        If Panel2 IsNot Nothing Then 
            Panel2.Dock = DockStyle.Fill
            Panel2.AutoScroll = True
        End If
        
        If Panel12 IsNot Nothing Then Panel12.Dock = DockStyle.Fill
        
        ' Ensure Panel23 is scrollable
        If Panel23 IsNot Nothing Then
            Panel23.AutoScroll = True
        End If

        ' Adjust main layout proportions to prevent overlap 
        ' Using Absolute heights for Header (70) and Footer (180) to guarantee space
        TableLayoutPanel1.RowStyles(0) = New RowStyle(SizeType.Absolute, 70.0F)
        TableLayoutPanel1.RowStyles(1) = New RowStyle(SizeType.Percent, 100.0F)
        TableLayoutPanel1.RowStyles(2) = New RowStyle(SizeType.Absolute, 180.0F)

        ' Hide designer placeholders in Panel23 (Current Order Container)
        If Panel23 IsNot Nothing Then
            For Each ctrl As Control In Panel23.Controls
                ctrl.Visible = False
            Next
            Panel23.AutoScroll = True
        End If

        ' Load all products asynchronously
        Await LoadProductsAsync("All")

        ' Set default total to 0
        UpdateTotal()

        ' Enable drag-to-scroll sliding in Panel2 (product list)
        EnablePanel2Sliding()
    End Sub

    Private Sub EnablePanel2Sliding()
        If Panel2 Is Nothing Then Return

        Panel2.AutoScroll = True
        Panel2.Cursor = Cursors.Hand

        AddHandler Panel2.MouseDown, AddressOf Panel2_MouseDown
        AddHandler Panel2.MouseMove, AddressOf Panel2_MouseMove
        AddHandler Panel2.MouseUp, AddressOf Panel2_MouseUp
        AddHandler Panel2.MouseLeave, AddressOf Panel2_MouseUp

        ' Also allow drag on the inner grid so it feels natural
        If TableLayoutPanel3 IsNot Nothing Then
            TableLayoutPanel3.Cursor = Cursors.Hand
            AddHandler TableLayoutPanel3.MouseDown, AddressOf Panel2_MouseDown
            AddHandler TableLayoutPanel3.MouseMove, AddressOf Panel2_MouseMove
            AddHandler TableLayoutPanel3.MouseUp, AddressOf Panel2_MouseUp
            AddHandler TableLayoutPanel3.MouseLeave, AddressOf Panel2_MouseUp
        End If
    End Sub

    Private Sub Panel2_MouseDown(sender As Object, e As MouseEventArgs)
        If e.Button <> MouseButtons.Left Then Return
        isDraggingPanel2 = True
        dragStartPoint = e.Location
        dragStartScroll = New Point(-Panel2.AutoScrollPosition.X, -Panel2.AutoScrollPosition.Y)
        Panel2.Cursor = Cursors.SizeAll
    End Sub

    Private Sub Panel2_MouseMove(sender As Object, e As MouseEventArgs)
        If Not isDraggingPanel2 Then Return
        Dim dx As Integer = e.X - dragStartPoint.X
        Dim dy As Integer = e.Y - dragStartPoint.Y

        Dim newX As Integer = dragStartScroll.X - dx
        Dim newY As Integer = dragStartScroll.Y - dy
        If newX < 0 Then newX = 0
        If newY < 0 Then newY = 0

        Panel2.AutoScrollPosition = New Point(newX, newY)
    End Sub

    Private Sub Panel2_MouseUp(sender As Object, e As EventArgs)
        If Not isDraggingPanel2 Then Return
        isDraggingPanel2 = False
        Panel2.Cursor = Cursors.Hand
    End Sub

    ''' <summary>
    ''' Async version of LoadProducts for non-blocking UI
    ''' </summary>
    Private Async Function LoadProductsAsync(category As String) As Task
        If isLoading Then Return
        isLoading = True
        currentCategory = category ' Remember which category is showing

        Try
            ' Show loading indicator
            ShowLoadingIndicator(True)

            ' Load products in background thread
            Dim products As List(Of Product) = Await productRepository.GetProductsByCategoryAsync(category)

            ' Validate inventory status for all loaded products
            Await Task.Run(Sub()
                               inventoryService.CheckInventoryForProducts(products)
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
            lblSubHeader.Text = "Create new dine-in or takeout orders"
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

            ' Validate inventory status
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
            .Size = New Size(250, 260),
            .BorderStyle = BorderStyle.FixedSingle,
            .Margin = New Padding(5),
            .BackColor = Color.White,
            .Tag = product ' Store product object in Tag
        }

        ' Image
        Dim pb As New PictureBox With {
            .Size = New Size(250, 170),
            .Location = New Point(0, 0),
            .SizeMode = PictureBoxSizeMode.StretchImage,
            .Cursor = Cursors.Hand
        }


        ' Set initial placeholder
        pb.BackColor = Color.LightGray

        ' Load image asynchronously
        If Not String.IsNullOrEmpty(product.Image) Then
            LoadImageAsync(pb, product.Image)
        End If

        ' Handle click events
        AddHandler pb.Click, Sub(sender, e) HandleProductClick(product)

        ' Name
        Dim lblName As New Label With {
            .Text = product.ProductName,
            .Font = New Font("Segoe UI Semibold", 9, FontStyle.Bold),
            .Location = New Point(10, 180),
            .AutoSize = True,
            .MaximumSize = New Size(230, 40)
        }

        ' Price
        Dim lblPrice As New Label With {
            .Text = $"₱{product.Price:F2}",
            .Font = New Font("Segoe UI Black", 11, FontStyle.Bold),
            .ForeColor = Color.FromArgb(255, 0, 0),
            .Location = New Point(10, 220),
            .AutoSize = True
        }

        ' Category
        Dim lblCat As New Label With {
            .Text = product.Category,
            .Font = New Font("Segoe UI", 8),
            .ForeColor = Color.Gray,
            .Location = New Point(150, 225),
            .AutoSize = True
        }

        ' ── Stock badge (coloured strip at the bottom of the image) ──
        Dim stockBadge As New Label With {
            .Size = New Size(250, 20),
            .Location = New Point(0, 150),
            .TextAlign = ContentAlignment.MiddleCenter,
            .Font = New Font("Segoe UI", 7.5, FontStyle.Bold)
        }

        If Not product.HasSufficientInventory Then
            ' Out of stock styling
            panel.BackColor = Color.FromArgb(240, 240, 240)
            lblPrice.ForeColor = Color.Gray
            pb.Cursor = Cursors.Default
            stockBadge.Text = "OUT OF STOCK"
            stockBadge.BackColor = Color.FromArgb(200, 0, 0)
            stockBadge.ForeColor = Color.White
        ElseIf product.MaxServings < 9999 AndAlso product.MaxServings <= 10 Then
            stockBadge.Text = $"⚠ Low Stock: {product.MaxServings} left"
            stockBadge.BackColor = Color.FromArgb(230, 126, 34)
            stockBadge.ForeColor = Color.White
        ElseIf product.MaxServings < 9999 Then
            stockBadge.Text = $"Stock: {product.MaxServings} available"
            stockBadge.BackColor = Color.FromArgb(39, 174, 96)
            stockBadge.ForeColor = Color.White
        Else
            stockBadge.Text = "✓ Available"
            stockBadge.BackColor = Color.FromArgb(39, 174, 96)
            stockBadge.ForeColor = Color.White
        End If

        panel.Controls.AddRange({pb, stockBadge, lblName, lblPrice, lblCat})
        stockBadge.BringToFront()

        ' Make entire panel clickable
        AddHandler panel.Click, Sub(sender, e) HandleProductClick(product)
        AddHandler lblName.Click, Sub(sender, e) HandleProductClick(product)
        AddHandler lblPrice.Click, Sub(sender, e) HandleProductClick(product)

        Return panel
    End Function

    Private Sub HandleProductClick(product As Product)
        If Not product.HasSufficientInventory Then
            MessageBox.Show("This product cannot be ordered due to insufficient inventory.", "Out of Stock", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        AddProductToOrder(product)
    End Sub

    ''' <summary>
    ''' Loads image in background thread to avoid UI freeze.
    ''' Supports multiple image path formats stored in the database:
    '''   - "docs/OrderPicture/file.jpg" (web-relative path)
    '''   - "uploads/products/file.jpg"  (web-relative path)
    '''   - "filename.jpg"               (bare filename)
    ''' </summary>
    Private Async Sub LoadImageAsync(pb As PictureBox, imagePath As String)
        Try
            Await Task.Run(Sub()
                               Try
                                   Dim img As Image = Nothing

                                   ' Normalize path separators
                                   Dim cleanPath As String = imagePath.Replace("/", "\")

                                   ' Base directory where the website files live
                                   Dim webRoot As String = "C:\xampp\htdocs\TrialWorkIM-main\docs"

                                   ' Build a list of candidate local paths to try
                                   Dim candidatePaths As New List(Of String)

                                   ' 1. Try as-is under webRoot (handles "docs/OrderPicture/file.jpg" -> strip "docs\")
                                   If cleanPath.StartsWith("docs\", StringComparison.OrdinalIgnoreCase) Then
                                       candidatePaths.Add(Path.Combine(webRoot, cleanPath.Substring(5)))
                                   End If

                                   ' 2. Try directly under webRoot (handles "uploads/products/file.jpg" or "OrderPicture/file.jpg")
                                   candidatePaths.Add(Path.Combine(webRoot, cleanPath))

                                   ' 3. Try in OrderPicture folder (handles bare "filename.jpg")
                                   Dim filename As String = Path.GetFileName(imagePath)
                                   candidatePaths.Add(Path.Combine(webRoot, "OrderPicture", filename))

                                   ' 4. Try in uploads/products folder
                                   candidatePaths.Add(Path.Combine(webRoot, "uploads", "products", filename))

                                   ' 5. Try in Photo folder
                                   candidatePaths.Add(Path.Combine(webRoot, "Photo", filename))

                                   ' Try each candidate path
                                   For Each fullPath As String In candidatePaths
                                       If File.Exists(fullPath) Then
                                           Dim bytes = File.ReadAllBytes(fullPath)
                                           Dim ms As New MemoryStream(bytes)
                                           img = Image.FromStream(ms)
                                           Exit For
                                       End If
                                   Next

                                   ' If local file not found, try loading via HTTP (same as admin panel)
                                   If img Is Nothing Then
                                       Try
                                           Dim imageUrl As String = ConvertToWebUrl(imagePath)
                                           Using webClient As New System.Net.WebClient()
                                               Dim imageBytes() As Byte = webClient.DownloadData(imageUrl)
                                               Using ms As New MemoryStream(imageBytes)
                                                   img = Image.FromStream(ms)
                                               End Using
                                           End Using
                                       Catch
                                           ' HTTP fallback failed, keep placeholder
                                       End Try
                                   End If

                                   ' Update UI safely
                                   If img IsNot Nothing Then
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
    ''' Converts a database image path to a web URL for HTTP loading (fallback).
    ''' </summary>
    Private Function ConvertToWebUrl(imagePath As String) As String
        If imagePath.StartsWith("http://") OrElse imagePath.StartsWith("https://") Then
            Return imagePath
        End If

        Dim cleanPath As String = imagePath.Replace("\", "/")
        If cleanPath.StartsWith("/") Then
            cleanPath = cleanPath.Substring(1)
        End If

        ' If path starts with "docs/", it's relative to the website root
        If cleanPath.StartsWith("docs/", StringComparison.OrdinalIgnoreCase) Then
            Return "http://localhost/TrialWorkIM-main/" & cleanPath
        End If

        ' Otherwise, assume it's relative to the docs folder
        Return "http://localhost/TrialWorkIM-main/docs/" & cleanPath
    End Function

    ''' <summary>
    ''' Adds a product to the order
    ''' </summary>
    Private Sub AddProductToOrder(product As Product)
        Dim existingItem = orderItems.FirstOrDefault(Function(item) item.ProductName = product.ProductName)

        If existingItem IsNot Nothing Then
            ' Enforce stock cap
            If existingItem.Quantity >= existingItem.MaxServings Then
                MessageBox.Show(
                    $"Cannot add more ""{existingItem.ProductName}"". Only {existingItem.MaxServings} available in stock.",
                    "Stock Limit Reached",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning)
                Return
            End If
            existingItem.Quantity += 1
        Else
            Dim newItem As New OrderItem With {
                .ProductID = product.ProductID,
                .ProductName = product.ProductName,
                .Quantity = 1,
                .UnitPrice = product.Price,
                .Category = product.Category,
                .PrepTime = product.PrepTime,
                .MaxServings = product.MaxServings
            }
            orderItems.Add(newItem)
        End If

        UpdateOrderDisplay()
        UpdateTotal()
    End Sub
    ''' <summary>
    ''' Updates the order items display in Panel23 (the Current Order container)
    ''' </summary>
    Private Sub UpdateOrderDisplay()
        If Panel23 Is Nothing Then Return

        Panel23.SuspendLayout()

        ' Clear previous items but keep the background or any necessary base settings
        ' We only remove controls we added (those with a specific tag or name pattern)
        ' or just clear all and re-hide placeholders.
        Panel23.Controls.Clear()
        Panel23.AutoScroll = True

        ' Sort by name to keep display consistent
        For Each item In orderItems.OrderBy(Function(i) i.ProductName)
            ' Each product has its own PanelOrder
            Dim pnlOrder As New Panel With {
                .Height = 85,
                .Dock = DockStyle.Top,
                .BackColor = Color.White,
                .BorderStyle = BorderStyle.None,
                .Padding = New Padding(10, 5, 10, 5)
            }

            ' lblName - displays the name of the chosen product
            Dim lblItemName As New Label With {
                .Text = item.ProductName,
                .Font = New Font("Segoe UI Semibold", 10, FontStyle.Bold),
                .Location = New Point(15, 15),
                .AutoSize = True,
                .MaximumSize = New Size(180, 40)
            }

            ' lblPrice - displays the price of that product
            Dim lblItemPrice As New Label With {
                .Text = $"₱{item.UnitPrice:N2}",
                .Font = New Font("Segoe UI", 9),
                .ForeColor = Color.Gray,
                .Location = New Point(15, 45),
                .AutoSize = True
            }            ' Quantity Controls Container
            Dim pnlQtyControls As New Panel With {
                .Size = New Size(125, 45),
                .Location = New Point(pnlOrder.Width - 135, 20),
                .Anchor = AnchorStyles.Top Or AnchorStyles.Right,
                .BackColor = Color.Transparent
            }

            ' btnMinus - used to adjust the quantity of the product by subtracting it
            Dim btnItemMinus As New PictureBox With {
                .Size = New Size(28, 28),
                .Location = New Point(5, 8),
                .Image = My.Resources.minus_circle__1_,
                .SizeMode = PictureBoxSizeMode.StretchImage,
                .Cursor = Cursors.Hand
            }

            ' txtQty - used to display the current quantity that the product have
            Dim lblItemQty As New Label With {
                .Text = item.Quantity.ToString(),
                .Font = New Font("Segoe UI Semibold", 11, FontStyle.Bold),
                .Location = New Point(35, 8),
                .Size = New Size(50, 28),
                .TextAlign = ContentAlignment.MiddleCenter
            }

            ' btnPlus - used to adjust the quantity of the product by adding it
            Dim atMax As Boolean = (item.MaxServings < 9999 AndAlso item.Quantity >= item.MaxServings)
            Dim btnItemPlus As New PictureBox With {
                .Size = New Size(28, 28),
                .Location = New Point(88, 8),
                .Image = My.Resources.add,
                .SizeMode = PictureBoxSizeMode.StretchImage,
                .Cursor = If(atMax, Cursors.No, Cursors.Hand),
                .Enabled = Not atMax
            }

            ' Stock info label (shows cap beneath the qty controls)
            Dim lblStockInfo As New Label With {
                .AutoSize = True,
                .Font = New Font("Segoe UI", 7.5),
                .Location = New Point(15, 65)
            }
            If item.MaxServings >= 9999 Then
                lblStockInfo.Text = ""
            ElseIf item.MaxServings <= 10 Then
                lblStockInfo.Text = $"⚠ Only {item.MaxServings} in stock"
                lblStockInfo.ForeColor = Color.OrangeRed
            Else
                lblStockInfo.Text = $"Max: {item.MaxServings}"
                lblStockInfo.ForeColor = Color.Gray
            End If

            ' Quantity Logic
            Dim captureItem = item
            Dim capturePlus = btnItemPlus
            Dim captureQtyLbl = lblItemQty

            AddHandler btnItemPlus.Click, Sub(sender, e)
                                              ' Guard: never exceed MaxServings
                                              If captureItem.Quantity >= captureItem.MaxServings Then Return
                                              captureItem.Quantity += 1
                                              captureQtyLbl.Text = captureItem.Quantity.ToString()
                                              ' Disable + if now at cap
                                              If captureItem.Quantity >= captureItem.MaxServings Then
                                                  capturePlus.Enabled = False
                                                  capturePlus.Cursor = Cursors.No
                                              End If
                                              UpdateTotal()
                                          End Sub

            AddHandler btnItemMinus.Click, Sub(sender, e)
                                               If captureItem.Quantity > 1 Then
                                                   captureItem.Quantity -= 1
                                                   captureQtyLbl.Text = captureItem.Quantity.ToString()
                                                   ' Re-enable + since we went below cap
                                                   capturePlus.Enabled = True
                                                   capturePlus.Cursor = Cursors.Hand
                                               Else
                                                   orderItems.Remove(captureItem)
                                                   UpdateOrderDisplay() ' Full refresh needed when removing
                                               End If
                                               UpdateTotal()
                                           End Sub

            ' Bottom Separator Line
            Dim line As New Panel With {
                .Height = 1,
                .BackColor = Color.FromArgb(240, 240, 240),
                .Dock = DockStyle.Bottom
            }

            pnlQtyControls.Controls.AddRange({btnItemMinus, lblItemQty, btnItemPlus})
            pnlOrder.Controls.AddRange({lblItemName, lblItemPrice, lblStockInfo, pnlQtyControls, line})

            Panel23.Controls.Add(pnlOrder)
            pnlOrder.BringToFront() ' Ensure proper stacking with DockStyle.Top
        Next

        Panel23.ResumeLayout()
    End Sub

    Private Sub UpdateTotal()
        Dim total As Decimal = orderItems.Sum(Function(i) i.UnitPrice * i.Quantity)

        ' Update generic label if it exists
        If lblTotalValue IsNot Nothing Then
            lblTotalValue.Text = $"₱{total:F2}"
        End If

        ' Update Label41 specifically as requested
        If Label41 IsNot Nothing Then
            Label41.Text = $"₱{total:F2}"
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

    Private Sub btnCheckout_Click(sender As Object, e As EventArgs) Handles btnCheckout.Click
        If orderItems.Count = 0 Then
            MessageBox.Show("Please add items to the order before checkout.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If String.IsNullOrEmpty(currentOrderType) Then
            MessageBox.Show("Please select order type (Dine-In or Takeout).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            ' Validate inventory before creating order
            Dim inventoryService As New InventoryService()
            Dim validationResult = inventoryService.ValidateInventoryForOrder(orderItems)

            ' If items need to be removed due to insufficient inventory
            If Not validationResult.IsValid AndAlso validationResult.ItemsToRemove.Count > 0 Then
                ' Show warning to user
                MessageBox.Show(
                    validationResult.WarningMessage & vbCrLf & vbCrLf & "These items will be removed from your order.",
                    "Inventory Alert",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                )

                ' Remove items with insufficient inventory
                Dim itemsToRemove As List(Of String) = validationResult.ItemsToRemove
                For i As Integer = 0 To itemsToRemove.Count - 1
                    Dim productName As String = itemsToRemove(i)
                    orderItems.RemoveAll(Function(item) item.ProductName = productName)
                Next

                ' Refresh display
                UpdateOrderDisplay()

                ' Stop checkout - let user review and try again
                Return
            End If

            ' Recalculate totals with remaining items
            Dim totalAmount As Decimal = orderItems.Sum(Function(i) i.UnitPrice * i.Quantity)
            Dim itemsCount As Integer = orderItems.Sum(Function(i) i.Quantity)

            ' Show payment dialog
            Dim paymentDialog As New PaymentDialog(totalAmount)
            If paymentDialog.ShowDialog() <> DialogResult.OK Then
                ' User canceled payment
                Return
            End If

            ' Get payment details
            Dim paymentMethod As String = paymentDialog.PaymentMethod
            Dim amountGiven As Decimal = paymentDialog.AmountGiven
            Dim changeAmount As Decimal = paymentDialog.ChangeAmount

            Dim newOrder As New Order With {
                .OrderType = currentOrderType,
                .OrderSource = "POS",
                .OrderDate = DateTime.Now.Date,
                .OrderTime = DateTime.Now.TimeOfDay,
                .ItemsOrderedCount = itemsCount,
                .TotalAmount = totalAmount,
                .EmployeeID = CurrentSession.EmployeeID, ' Set EmployeeID
                .OrderStatus = "Completed"
            }

            Dim orderID As Integer = orderRepository.CreateOrder(newOrder, orderItems)


            If orderID > 0 Then
                ' 1. IMPORTANT: Refresh Dashboard FIRST to show the order immediately
                Try
                    ' Record Payment
                    Dim receiptRepo As New ReceiptRepository()
                    receiptRepo.RecordPayment(orderID, Nothing, totalAmount, paymentMethod, "POS", $"POS-{DateTime.Now:yyyyMMdd}-{orderID:D6}")

                    Dim dashboardForm = Application.OpenForms.OfType(Of DashboardForm)().FirstOrDefault()
                    If dashboardForm IsNot Nothing Then
                        dashboardForm.RefreshActiveOrders()
                    End If
                Catch ex As Exception
                    System.Diagnostics.Debug.WriteLine($"Dashboard refresh / Payment recording failed: {ex.Message}")
                End Try


                Try
                    ' Generate order number in format VT-YYYY-NNNNNN-mmm (with milliseconds for uniqueness)
                    Dim orderNumber As String = $"VT-{newOrder.OrderDate:yyyy}-{orderID:D6}-{DateTime.Now:fff}"

                    ' Update Receipt Number in Orders table
                    orderRepository.UpdateOrderReceiptNumber(orderID, orderNumber)



                    ' Log Order Activity
                    ActivityLogger.LogUserActivity(
                        action:="Order Placed",
                        actionCategory:="Order",
                        description:=$"Placed order #{orderNumber} (Total: ₱{totalAmount:F2})",
                        sourceSystem:="POS",
                        referenceID:=orderNumber,
                        referenceTable:="orders"
                    )

                    ' Build receipt preview text
                    Dim sb As New System.Text.StringBuilder()
                    Dim w As Integer = 60
                    Dim line As String = New String("-"c, w)
                    Dim dblLine As String = New String("="c, w)
                    Dim cashierName As String = If(CurrentSession.FullName <> "", CurrentSession.FullName, "Staff Member")

                    sb.AppendLine(dblLine)
                    sb.AppendLine(CenterReceiptText("DJ's BURGER SHOP", w))
                    sb.AppendLine(CenterReceiptText("Official Sales Receipt", w))
                    sb.AppendLine(dblLine)
                    sb.AppendLine()
                    sb.AppendLine($"Order No.:   {orderNumber}")
                    sb.AppendLine($"Date:        {newOrder.OrderDate:yyyy-MM-dd}   |   Time: {DateTime.Now:h:mm tt}")
                    sb.AppendLine($"Cashier:     {cashierName}")
                    sb.AppendLine($"Order Type:  {currentOrderType}")
                    sb.AppendLine()
                    sb.AppendLine(line)
                    sb.AppendLine(CenterReceiptText("ITEMS PURCHASED", w))
                    sb.AppendLine(line)
                    sb.AppendLine()

                    For Each item In orderItems
                        Dim lineTotal As Decimal = item.UnitPrice * item.Quantity
                        Dim itemStr As String = $"{item.Quantity} x {item.ProductName}"
                        Dim priceStr As String = $"P {lineTotal:N2}"
                        Dim padding As Integer = Math.Max(1, w - itemStr.Length - priceStr.Length)
                        sb.AppendLine($"{itemStr}{New String(" "c, padding)}{priceStr}")
                        sb.AppendLine($"   - Qty Deducted: {item.Quantity}")
                        sb.AppendLine()
                    Next

                    sb.AppendLine(line)
                    Dim subtotalStr As String = $"P {totalAmount:N2}"
                    sb.AppendLine($"SUBTOTAL:{New String(" "c, w - 9 - subtotalStr.Length)}{subtotalStr}")
                    sb.AppendLine(line)
                    Dim totalStr As String = $"P {totalAmount:N2}"
                    sb.AppendLine($"TOTAL:{New String(" "c, w - 6 - totalStr.Length)}{totalStr}")
                    sb.AppendLine(line)
                    sb.AppendLine()
                    sb.AppendLine($"Payment Method: {paymentMethod}")
                    sb.AppendLine($"Amount Given:   P {amountGiven:N2}")
                    sb.AppendLine($"Change:         P {changeAmount:N2}")
                    sb.AppendLine()
                    sb.AppendLine(line)
                    sb.AppendLine()
                    sb.AppendLine(CenterReceiptText("THANK YOU FOR YOUR PURCHASE!", w))
                    sb.AppendLine(dblLine)

                    ' Show Receipt Preview Form automatically
                    Dim previewForm As New ReceiptPreviewForm(orderID, "OnlineOrder", sb.ToString())
                    previewForm.ShowDialog()

                    ' Reset order
                    ResetOrder()

                Catch pdfEx As Exception
                    ' If receipt generation fails, still show success and reset
                    MessageBox.Show(
                        $"Order #{orderID} has been placed successfully!" & vbCrLf & vbCrLf &
                        $"However, there was an error generating the receipt preview:" & vbCrLf &
                        pdfEx.Message & vbCrLf & vbCrLf &
                        "The order data has been saved to the database.",
                        "Partial Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    )

                    ' Reset order even if preview fails
                    ResetOrder()
                End Try
            Else
                MessageBox.Show("Failed to create order. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Catch ex As Exception
            MessageBox.Show($"Error processing order: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnCancelOrder_Click(sender As Object, e As EventArgs) Handles btnCancelOrder.Click
        If MessageBox.Show("Are you sure you want to cancel this order?", "Confirm Cancel", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Dim itemCount As Integer = orderItems.Sum(Function(i) i.Quantity)
            Dim totalVal As Decimal = orderItems.Sum(Function(i) i.UnitPrice * i.Quantity)

            ActivityLogger.LogUserActivity(
                 action:="Order Cancelled",
                 actionCategory:="Order",
                 description:=$"Cancelled order in progress ({itemCount} items, Total: ₱{totalVal:F2})",
                 sourceSystem:="POS"
            )
            ResetOrder()
        End If
    End Sub

    Private Function CenterReceiptText(text As String, width As Integer) As String
        If text.Length >= width Then Return text
        Dim leftPadding As Integer = (width - text.Length) \ 2
        Return New String(" "c, leftPadding) & text
    End Function

    Private Async Sub ResetOrder()
        orderItems.Clear()
        currentOrderType = ""
        UpdateOrderDisplay()
        UpdateTotal()
        btnDineIn.BackColor = Color.WhiteSmoke
        btnTakeOut.BackColor = Color.WhiteSmoke
        ' Reload product grid so stock badges reflect the inventory deducted by this order
        Await LoadProductsAsync(currentCategory)
    End Sub

End Class
