<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class PaymentDialog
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
        Panel1 = New Panel()
        lblTitle = New Label()
        Panel2 = New Panel()
        btnCancel = New Button()
        btnConfirm = New Button()
        lblChange = New Label()
        lblChangeLabel = New Label()
        txtAmountGiven = New TextBox()
        lblAmountGivenLabel = New Label()
        cmbPaymentMethod = New ComboBox()
        lblPaymentMethodLabel = New Label()
        lblTotalAmount = New Label()
        lblTotalLabel = New Label()
        Panel1.SuspendLayout()
        Panel2.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.Red
        Panel1.Controls.Add(lblTitle)
        Panel1.Dock = DockStyle.Top
        Panel1.Location = New Point(0, 0)
        Panel1.Margin = New Padding(4, 5, 4, 5)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(533, 92)
        Panel1.TabIndex = 0
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point)
        lblTitle.ForeColor = Color.White
        lblTitle.Location = New Point(160, 28)
        lblTitle.Margin = New Padding(4, 0, 4, 0)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(198, 32)
        lblTitle.TabIndex = 0
        lblTitle.Text = "Payment Details"
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.White
        Panel2.Controls.Add(btnCancel)
        Panel2.Controls.Add(btnConfirm)
        Panel2.Controls.Add(lblChange)
        Panel2.Controls.Add(lblChangeLabel)
        Panel2.Controls.Add(txtAmountGiven)
        Panel2.Controls.Add(lblAmountGivenLabel)
        Panel2.Controls.Add(cmbPaymentMethod)
        Panel2.Controls.Add(lblPaymentMethodLabel)
        Panel2.Controls.Add(lblTotalAmount)
        Panel2.Controls.Add(lblTotalLabel)
        Panel2.Dock = DockStyle.Fill
        Panel2.Location = New Point(0, 92)
        Panel2.Margin = New Padding(4, 5, 4, 5)
        Panel2.Name = "Panel2"
        Panel2.Padding = New Padding(40, 31, 40, 31)
        Panel2.Size = New Size(533, 446)
        Panel2.TabIndex = 1
        ' 
        ' btnCancel
        ' 
        btnCancel.BackColor = Color.WhiteSmoke
        btnCancel.FlatAppearance.BorderColor = Color.Gray
        btnCancel.FlatStyle = FlatStyle.Flat
        btnCancel.Font = New Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point)
        btnCancel.Location = New Point(40, 369)
        btnCancel.Margin = New Padding(4, 5, 4, 5)
        btnCancel.Name = "btnCancel"
        btnCancel.Size = New Size(200, 54)
        btnCancel.TabIndex = 9
        btnCancel.Text = "Cancel"
        btnCancel.UseVisualStyleBackColor = False
        ' 
        ' btnConfirm
        ' 
        btnConfirm.BackColor = Color.FromArgb(CByte(192), CByte(0), CByte(0))
        btnConfirm.FlatAppearance.BorderSize = 0
        btnConfirm.FlatStyle = FlatStyle.Flat
        btnConfirm.Font = New Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point)
        btnConfirm.ForeColor = Color.White
        btnConfirm.Location = New Point(293, 369)
        btnConfirm.Margin = New Padding(4, 5, 4, 5)
        btnConfirm.Name = "btnConfirm"
        btnConfirm.Size = New Size(200, 54)
        btnConfirm.TabIndex = 8
        btnConfirm.Text = "Confirm"
        btnConfirm.UseVisualStyleBackColor = False
        ' 
        ' lblChange
        ' 
        lblChange.AutoSize = True
        lblChange.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point)
        lblChange.Location = New Point(333, 305)
        lblChange.Margin = New Padding(4, 0, 4, 0)
        lblChange.Name = "lblChange"
        lblChange.Size = New Size(66, 28)
        lblChange.TabIndex = 7
        lblChange.Text = "₱0.00"
        ' 
        ' lblChangeLabel
        ' 
        lblChangeLabel.AutoSize = True
        lblChangeLabel.Font = New Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point)
        lblChangeLabel.Location = New Point(40, 308)
        lblChangeLabel.Margin = New Padding(4, 0, 4, 0)
        lblChangeLabel.Name = "lblChangeLabel"
        lblChangeLabel.Size = New Size(73, 23)
        lblChangeLabel.TabIndex = 6
        lblChangeLabel.Text = "Change:"
        ' 
        ' txtAmountGiven
        ' 
        txtAmountGiven.BorderStyle = BorderStyle.FixedSingle
        txtAmountGiven.Font = New Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point)
        txtAmountGiven.Location = New Point(40, 246)
        txtAmountGiven.Margin = New Padding(4, 5, 4, 5)
        txtAmountGiven.Name = "txtAmountGiven"
        txtAmountGiven.Size = New Size(452, 30)
        txtAmountGiven.TabIndex = 5
        ' 
        ' lblAmountGivenLabel
        ' 
        lblAmountGivenLabel.AutoSize = True
        lblAmountGivenLabel.Font = New Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point)
        lblAmountGivenLabel.Location = New Point(40, 208)
        lblAmountGivenLabel.Margin = New Padding(4, 0, 4, 0)
        lblAmountGivenLabel.Name = "lblAmountGivenLabel"
        lblAmountGivenLabel.Size = New Size(124, 23)
        lblAmountGivenLabel.TabIndex = 4
        lblAmountGivenLabel.Text = "Amount Given:"
        ' 
        ' cmbPaymentMethod
        ' 
        cmbPaymentMethod.DropDownStyle = ComboBoxStyle.DropDownList
        cmbPaymentMethod.Font = New Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point)
        cmbPaymentMethod.FormattingEnabled = True
        cmbPaymentMethod.Location = New Point(40, 146)
        cmbPaymentMethod.Margin = New Padding(4, 5, 4, 5)
        cmbPaymentMethod.Name = "cmbPaymentMethod"
        cmbPaymentMethod.Size = New Size(452, 31)
        cmbPaymentMethod.TabIndex = 3
        ' 
        ' lblPaymentMethodLabel
        ' 
        lblPaymentMethodLabel.AutoSize = True
        lblPaymentMethodLabel.Font = New Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point)
        lblPaymentMethodLabel.Location = New Point(40, 108)
        lblPaymentMethodLabel.Margin = New Padding(4, 0, 4, 0)
        lblPaymentMethodLabel.Name = "lblPaymentMethodLabel"
        lblPaymentMethodLabel.Size = New Size(145, 23)
        lblPaymentMethodLabel.TabIndex = 2
        lblPaymentMethodLabel.Text = "Payment Method:"
        ' 
        ' lblTotalAmount
        ' 
        lblTotalAmount.AutoSize = True
        lblTotalAmount.Font = New Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point)
        lblTotalAmount.ForeColor = Color.Red
        lblTotalAmount.Location = New Point(333, 38)
        lblTotalAmount.Margin = New Padding(4, 0, 4, 0)
        lblTotalAmount.Name = "lblTotalAmount"
        lblTotalAmount.Size = New Size(78, 32)
        lblTotalAmount.TabIndex = 1
        lblTotalAmount.Text = "₱0.00"
        ' 
        ' lblTotalLabel
        ' 
        lblTotalLabel.AutoSize = True
        lblTotalLabel.Font = New Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point)
        lblTotalLabel.Location = New Point(40, 46)
        lblTotalLabel.Margin = New Padding(4, 0, 4, 0)
        lblTotalLabel.Name = "lblTotalLabel"
        lblTotalLabel.Size = New Size(117, 23)
        lblTotalLabel.TabIndex = 0
        lblTotalLabel.Text = "Total Amount:"
        ' 
        ' PaymentDialog
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(533, 538)
        Controls.Add(Panel2)
        Controls.Add(Panel1)
        FormBorderStyle = FormBorderStyle.FixedDialog
        Margin = New Padding(4, 5, 4, 5)
        MaximizeBox = False
        MinimizeBox = False
        Name = "PaymentDialog"
        StartPosition = FormStartPosition.CenterParent
        Text = "Payment"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents lblTitle As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents lblTotalAmount As Label
    Friend WithEvents lblTotalLabel As Label
    Friend WithEvents lblChange As Label
    Friend WithEvents lblChangeLabel As Label
    Friend WithEvents txtAmountGiven As TextBox
    Friend WithEvents lblAmountGivenLabel As Label
    Friend WithEvents cmbPaymentMethod As ComboBox
    Friend WithEvents lblPaymentMethodLabel As Label
    Friend WithEvents btnCancel As Button
    Friend WithEvents btnConfirm As Button
End Class
