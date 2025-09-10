<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class EditItemForm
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
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.CancelBut = New System.Windows.Forms.Button()
        Me.ConfirmBut = New System.Windows.Forms.Button()
        Me.quantityBox = New System.Windows.Forms.NumericUpDown()
        Me.itemNameTextbox = New System.Windows.Forms.TextBox()
        Me.CheckBox = New System.Windows.Forms.CheckBox()
        Me.Label3 = New System.Windows.Forms.Label()
        CType(Me.quantityBox, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(49, 78)
        Me.Label2.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(68, 20)
        Me.Label2.TabIndex = 11
        Me.Label2.Text = "Quantity:"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(33, 38)
        Me.Label1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(86, 20)
        Me.Label1.TabIndex = 10
        Me.Label1.Text = "Item Name:"
        '
        'CancelBut
        '
        Me.CancelBut.AutoSize = True
        Me.CancelBut.Location = New System.Drawing.Point(174, 157)
        Me.CancelBut.Margin = New System.Windows.Forms.Padding(2)
        Me.CancelBut.Name = "CancelBut"
        Me.CancelBut.Size = New System.Drawing.Size(141, 39)
        Me.CancelBut.TabIndex = 9
        Me.CancelBut.Text = "Cancel"
        Me.CancelBut.UseVisualStyleBackColor = True
        '
        'ConfirmBut
        '
        Me.ConfirmBut.AutoSize = True
        Me.ConfirmBut.Location = New System.Drawing.Point(33, 157)
        Me.ConfirmBut.Margin = New System.Windows.Forms.Padding(2)
        Me.ConfirmBut.Name = "ConfirmBut"
        Me.ConfirmBut.Size = New System.Drawing.Size(137, 39)
        Me.ConfirmBut.TabIndex = 8
        Me.ConfirmBut.Text = "Confirm Changes"
        Me.ConfirmBut.UseVisualStyleBackColor = True
        '
        'quantityBox
        '
        Me.quantityBox.Location = New System.Drawing.Point(121, 78)
        Me.quantityBox.Margin = New System.Windows.Forms.Padding(2)
        Me.quantityBox.Name = "quantityBox"
        Me.quantityBox.Size = New System.Drawing.Size(192, 27)
        Me.quantityBox.TabIndex = 7
        Me.quantityBox.Value = New Decimal(New Integer() {1, 0, 0, 0})
        '
        'itemNameTextbox
        '
        Me.itemNameTextbox.Location = New System.Drawing.Point(121, 38)
        Me.itemNameTextbox.Margin = New System.Windows.Forms.Padding(2)
        Me.itemNameTextbox.Name = "itemNameTextbox"
        Me.itemNameTextbox.Size = New System.Drawing.Size(193, 27)
        Me.itemNameTextbox.TabIndex = 6
        '
        'CheckBox
        '
        Me.CheckBox.AutoSize = True
        Me.CheckBox.Location = New System.Drawing.Point(121, 124)
        Me.CheckBox.Margin = New System.Windows.Forms.Padding(2)
        Me.CheckBox.Name = "CheckBox"
        Me.CheckBox.Size = New System.Drawing.Size(18, 17)
        Me.CheckBox.TabIndex = 12
        Me.CheckBox.UseVisualStyleBackColor = True
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(35, 121)
        Me.Label3.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(83, 20)
        Me.Label3.TabIndex = 13
        Me.Label3.Text = "Purchased?"
        '
        'EditItemForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoSize = True
        Me.ClientSize = New System.Drawing.Size(358, 219)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.CheckBox)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.CancelBut)
        Me.Controls.Add(Me.ConfirmBut)
        Me.Controls.Add(Me.quantityBox)
        Me.Controls.Add(Me.itemNameTextbox)
        Me.Margin = New System.Windows.Forms.Padding(2)
        Me.Name = "EditItemForm"
        Me.Text = "Edit An Item"
        CType(Me.quantityBox, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents CancelBut As Button
    Friend WithEvents ConfirmBut As Button
    Friend WithEvents quantityBox As NumericUpDown
    Friend WithEvents itemNameTextbox As TextBox
    Friend WithEvents CheckBox As CheckBox
    Friend WithEvents Label3 As Label
End Class
