<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class NewItemForm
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
        Me.itemNameTextbox = New System.Windows.Forms.TextBox()
        Me.quantityBox = New System.Windows.Forms.NumericUpDown()
        Me.AddBut = New System.Windows.Forms.Button()
        Me.CancelBut = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        CType(Me.quantityBox, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'itemNameTextbox
        '
        Me.itemNameTextbox.Location = New System.Drawing.Point(117, 49)
        Me.itemNameTextbox.Margin = New System.Windows.Forms.Padding(2)
        Me.itemNameTextbox.Name = "itemNameTextbox"
        Me.itemNameTextbox.Size = New System.Drawing.Size(193, 27)
        Me.itemNameTextbox.TabIndex = 0
        '
        'quantityBox
        '
        Me.quantityBox.Location = New System.Drawing.Point(117, 90)
        Me.quantityBox.Margin = New System.Windows.Forms.Padding(2)
        Me.quantityBox.Name = "quantityBox"
        Me.quantityBox.Size = New System.Drawing.Size(192, 27)
        Me.quantityBox.TabIndex = 1
        Me.quantityBox.Value = New Decimal(New Integer() {1, 0, 0, 0})
        '
        'AddBut
        '
        Me.AddBut.Location = New System.Drawing.Point(45, 146)
        Me.AddBut.Margin = New System.Windows.Forms.Padding(2)
        Me.AddBut.Name = "AddBut"
        Me.AddBut.Size = New System.Drawing.Size(114, 39)
        Me.AddBut.TabIndex = 2
        Me.AddBut.Text = "Add Item"
        Me.AddBut.UseVisualStyleBackColor = True
        '
        'CancelBut
        '
        Me.CancelBut.Location = New System.Drawing.Point(176, 146)
        Me.CancelBut.Margin = New System.Windows.Forms.Padding(2)
        Me.CancelBut.Name = "CancelBut"
        Me.CancelBut.Size = New System.Drawing.Size(114, 39)
        Me.CancelBut.TabIndex = 3
        Me.CancelBut.Text = "Cancel"
        Me.CancelBut.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(29, 49)
        Me.Label1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(86, 20)
        Me.Label1.TabIndex = 4
        Me.Label1.Text = "Item Name:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(45, 90)
        Me.Label2.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(68, 20)
        Me.Label2.TabIndex = 5
        Me.Label2.Text = "Quantity:"
        '
        'NewItemForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoSize = True
        Me.ClientSize = New System.Drawing.Size(337, 214)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.CancelBut)
        Me.Controls.Add(Me.AddBut)
        Me.Controls.Add(Me.quantityBox)
        Me.Controls.Add(Me.itemNameTextbox)
        Me.Margin = New System.Windows.Forms.Padding(2)
        Me.Name = "NewItemForm"
        Me.Text = "Add a New Item"
        CType(Me.quantityBox, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents itemNameTextbox As TextBox
    Friend WithEvents quantityBox As NumericUpDown
    Friend WithEvents AddBut As Button
    Friend WithEvents CancelBut As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
End Class
