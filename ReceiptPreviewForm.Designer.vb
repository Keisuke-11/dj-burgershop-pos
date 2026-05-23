<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ReceiptPreviewForm
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        pnlHeader = New Panel()
        lblHeader = New Label()
        pnlContent = New Panel()
        rtbPreview = New RichTextBox()
        pnlFooter = New Panel()
        btnClose = New Button()
        btnGenerate = New Button()
        pnlHeader.SuspendLayout()
        pnlContent.SuspendLayout()
        pnlFooter.SuspendLayout()
        SuspendLayout()
        ' 
        ' pnlHeader
        ' 
        pnlHeader.BackColor = Color.WhiteSmoke
        pnlHeader.Controls.Add(lblHeader)
        pnlHeader.Dock = DockStyle.Top
        pnlHeader.Location = New Point(0, 0)
        pnlHeader.Name = "pnlHeader"
        pnlHeader.Size = New Size(400, 50)
        pnlHeader.TabIndex = 0
        ' 
        ' lblHeader
        ' 
        lblHeader.AutoSize = True
        lblHeader.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point)
        lblHeader.Location = New Point(12, 14)
        lblHeader.Name = "lblHeader"
        lblHeader.Size = New Size(164, 28)
        lblHeader.TabIndex = 0
        lblHeader.Text = "Receipt Preview"
        ' 
        ' pnlContent
        ' 
        pnlContent.Controls.Add(rtbPreview)
        pnlContent.Dock = DockStyle.Fill
        pnlContent.Location = New Point(0, 50)
        pnlContent.Name = "pnlContent"
        pnlContent.Padding = New Padding(10)
        pnlContent.Size = New Size(400, 460)
        pnlContent.TabIndex = 1
        ' 
        ' rtbPreview
        ' 
        rtbPreview.BackColor = Color.White
        rtbPreview.BorderStyle = BorderStyle.None
        rtbPreview.Dock = DockStyle.Fill
        rtbPreview.Font = New Font("Consolas", 9F, FontStyle.Regular, GraphicsUnit.Point)
        rtbPreview.Location = New Point(10, 10)
        rtbPreview.Name = "rtbPreview"
        rtbPreview.ReadOnly = True
        rtbPreview.Size = New Size(380, 440)
        rtbPreview.TabIndex = 0
        rtbPreview.Text = "Receipt Preview..."
        ' 
        ' pnlFooter
        ' 
        pnlFooter.Controls.Add(btnClose)
        pnlFooter.Controls.Add(btnGenerate)
        pnlFooter.Dock = DockStyle.Bottom
        pnlFooter.Location = New Point(0, 510)
        pnlFooter.Name = "pnlFooter"
        pnlFooter.Size = New Size(400, 50)
        pnlFooter.TabIndex = 2
        ' 
        ' btnClose
        ' 
        btnClose.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnClose.BackColor = Color.White
        btnClose.FlatStyle = FlatStyle.Flat
        btnClose.Font = New Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point)
        btnClose.ForeColor = Color.Black
        btnClose.Location = New Point(132, 5)
        btnClose.Name = "btnClose"
        btnClose.Size = New Size(100, 40)
        btnClose.TabIndex = 3
        btnClose.Text = "Close"
        btnClose.UseVisualStyleBackColor = False
        ' 
        ' btnGenerate
        ' 
        btnGenerate.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnGenerate.BackColor = Color.FromArgb(CByte(192), CByte(0), CByte(0))
        btnGenerate.FlatStyle = FlatStyle.Flat
        btnGenerate.Font = New Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point)
        btnGenerate.ForeColor = Color.White
        btnGenerate.Location = New Point(238, 5)
        btnGenerate.Name = "btnGenerate"
        btnGenerate.Size = New Size(150, 40)
        btnGenerate.TabIndex = 2
        btnGenerate.Text = "Generate"
        btnGenerate.UseVisualStyleBackColor = False
        ' 
        ' ReceiptPreviewForm
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(400, 560)
        Controls.Add(pnlContent)
        Controls.Add(pnlFooter)
        Controls.Add(pnlHeader)
        Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point)
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        MinimizeBox = False
        Name = "ReceiptPreviewForm"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Receipt Preview"
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        pnlContent.ResumeLayout(False)
        pnlFooter.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblHeader As Label
    Friend WithEvents pnlContent As Panel
    Friend WithEvents pnlFooter As Panel
    Friend WithEvents rtbPreview As RichTextBox
    Friend WithEvents btnGenerate As Button
    Friend WithEvents btnClose As Button
End Class
