<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ViewOnlineOrderItemsForm
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        dgvItems = New DataGridView()
        ColProduct = New DataGridViewTextBoxColumn()
        ColQuantity = New DataGridViewTextBoxColumn()
        ColUnitPrice = New DataGridViewTextBoxColumn()
        ColTotal = New DataGridViewTextBoxColumn()
        lblTotal = New Label()
        lblCustomer = New Label()
        btnClose = New Button()
        Panel1 = New Panel()
        CType(dgvItems, ComponentModel.ISupportInitialize).BeginInit()
        Panel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' dgvItems
        ' 
        dgvItems.AllowUserToAddRows = False
        dgvItems.AllowUserToDeleteRows = False
        dgvItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvItems.BackgroundColor = Color.White
        dgvItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvItems.Columns.AddRange(New DataGridViewColumn() {ColProduct, ColQuantity, ColUnitPrice, ColTotal})
        dgvItems.Dock = DockStyle.Fill
        dgvItems.Location = New Point(0, 0)
        dgvItems.Margin = New Padding(4, 5, 4, 5)
        dgvItems.Name = "dgvItems"
        dgvItems.ReadOnly = True
        dgvItems.RowHeadersVisible = False
        dgvItems.RowHeadersWidth = 51
        dgvItems.Size = New Size(779, 431)
        dgvItems.TabIndex = 0
        ' 
        ' ColProduct
        ' 
        ColProduct.HeaderText = "Product"
        ColProduct.MinimumWidth = 6
        ColProduct.Name = "ColProduct"
        ColProduct.ReadOnly = True
        ' 
        ' ColQuantity
        ' 
        ColQuantity.FillWeight = 40F
        ColQuantity.HeaderText = "Qty"
        ColQuantity.MinimumWidth = 6
        ColQuantity.Name = "ColQuantity"
        ColQuantity.ReadOnly = True
        ' 
        ' ColUnitPrice
        ' 
        ColUnitPrice.FillWeight = 50F
        ColUnitPrice.HeaderText = "Unit Price"
        ColUnitPrice.MinimumWidth = 6
        ColUnitPrice.Name = "ColUnitPrice"
        ColUnitPrice.ReadOnly = True
        ' 
        ' ColTotal
        ' 
        ColTotal.FillWeight = 50F
        ColTotal.HeaderText = "Total"
        ColTotal.MinimumWidth = 6
        ColTotal.Name = "ColTotal"
        ColTotal.ReadOnly = True
        ' 
        ' lblTotal
        ' 
        lblTotal.AutoSize = True
        lblTotal.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point)
        lblTotal.Location = New Point(16, 508)
        lblTotal.Margin = New Padding(4, 0, 4, 0)
        lblTotal.Name = "lblTotal"
        lblTotal.Size = New Size(124, 28)
        lblTotal.TabIndex = 1
        lblTotal.Text = "Total: ₱0.00"
        ' 
        ' lblCustomer
        ' 
        lblCustomer.AutoSize = True
        lblCustomer.Font = New Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point)
        lblCustomer.Location = New Point(16, 462)
        lblCustomer.Margin = New Padding(4, 0, 4, 0)
        lblCustomer.Name = "lblCustomer"
        lblCustomer.Size = New Size(174, 23)
        lblCustomer.TabIndex = 4
        lblCustomer.Text = "Customer: Unknown"
        ' 
        ' btnClose
        ' 
        btnClose.BackColor = Color.Red
        btnClose.FlatStyle = FlatStyle.Flat
        btnClose.Font = New Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point)
        btnClose.ForeColor = Color.White
        btnClose.Location = New Point(645, 500)
        btnClose.Margin = New Padding(4, 5, 4, 5)
        btnClose.Name = "btnClose"
        btnClose.Size = New Size(117, 49)
        btnClose.TabIndex = 2
        btnClose.Text = "Close"
        btnClose.UseVisualStyleBackColor = False
        ' 
        ' Panel1
        ' 
        Panel1.Controls.Add(dgvItems)
        Panel1.Location = New Point(16, 18)
        Panel1.Margin = New Padding(4, 5, 4, 5)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(779, 431)
        Panel1.TabIndex = 3
        ' 
        ' ViewOnlineOrderItemsForm
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(811, 575)
        Controls.Add(lblCustomer)
        Controls.Add(Panel1)
        Controls.Add(btnClose)
        Controls.Add(lblTotal)
        FormBorderStyle = FormBorderStyle.FixedDialog
        Margin = New Padding(4, 5, 4, 5)
        MaximizeBox = False
        MinimizeBox = False
        Name = "ViewOnlineOrderItemsForm"
        StartPosition = FormStartPosition.CenterParent
        Text = "Online Order Details"
        CType(dgvItems, ComponentModel.ISupportInitialize).EndInit()
        Panel1.ResumeLayout(False)
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents dgvItems As DataGridView
    Friend WithEvents ColProduct As DataGridViewTextBoxColumn
    Friend WithEvents ColQuantity As DataGridViewTextBoxColumn
    Friend WithEvents ColUnitPrice As DataGridViewTextBoxColumn
    Friend WithEvents ColTotal As DataGridViewTextBoxColumn
    Friend WithEvents lblTotal As Label
    Friend WithEvents lblCustomer As Label
    Friend WithEvents btnClose As Button
    Friend WithEvents Panel1 As Panel
End Class
