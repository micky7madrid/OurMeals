<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AddItemFromFridge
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
        Me.Label1 = New System.Windows.Forms.Label()
        Me.ItemNameLabel = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.quantityBox = New System.Windows.Forms.NumericUpDown()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.ComboBox1 = New System.Windows.Forms.ComboBox()
        Me.AddSupButton = New System.Windows.Forms.Button()
        Me.Canceller = New System.Windows.Forms.Button()
        CType(Me.quantityBox, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(25, 26)
        Me.Label1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(90, 20)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Item Name: "
        '
        'ItemNameLabel
        '
        Me.ItemNameLabel.AutoSize = True
        Me.ItemNameLabel.Location = New System.Drawing.Point(107, 26)
        Me.ItemNameLabel.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.ItemNameLabel.Name = "ItemNameLabel"
        Me.ItemNameLabel.Size = New System.Drawing.Size(53, 20)
        Me.ItemNameLabel.TabIndex = 1
        Me.ItemNameLabel.Text = "Label2"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(41, 66)
        Me.Label2.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(72, 20)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Quantity: "
        '
        'quantityBox
        '
        Me.quantityBox.Location = New System.Drawing.Point(107, 64)
        Me.quantityBox.Margin = New System.Windows.Forms.Padding(2)
        Me.quantityBox.Name = "quantityBox"
        Me.quantityBox.Size = New System.Drawing.Size(144, 27)
        Me.quantityBox.TabIndex = 3
        Me.quantityBox.Value = New Decimal(New Integer() {1, 0, 0, 0})
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(67, 110)
        Me.Label3.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(38, 20)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "List: "
        '
        'ComboBox1
        '
        Me.ComboBox1.FormattingEnabled = True
        Me.ComboBox1.Location = New System.Drawing.Point(107, 108)
        Me.ComboBox1.Margin = New System.Windows.Forms.Padding(2)
        Me.ComboBox1.Name = "ComboBox1"
        Me.ComboBox1.Size = New System.Drawing.Size(146, 28)
        Me.ComboBox1.TabIndex = 5
        '
        'AddSupButton
        '
        Me.AddSupButton.AutoSize = True
        Me.AddSupButton.Location = New System.Drawing.Point(41, 167)
        Me.AddSupButton.Margin = New System.Windows.Forms.Padding(2)
        Me.AddSupButton.Name = "AddSupButton"
        Me.AddSupButton.Size = New System.Drawing.Size(114, 39)
        Me.AddSupButton.TabIndex = 6
        Me.AddSupButton.Text = "Add Item"
        Me.AddSupButton.UseVisualStyleBackColor = True
        '
        'Canceller
        '
        Me.Canceller.AutoSize = True
        Me.Canceller.Location = New System.Drawing.Point(201, 167)
        Me.Canceller.Margin = New System.Windows.Forms.Padding(2)
        Me.Canceller.Name = "Canceller"
        Me.Canceller.Size = New System.Drawing.Size(114, 39)
        Me.Canceller.TabIndex = 7
        Me.Canceller.Text = "Cancel"
        Me.Canceller.UseVisualStyleBackColor = True
        '
        'AddItemFromFridge
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoSize = True
        Me.ClientSize = New System.Drawing.Size(361, 245)
        Me.Controls.Add(Me.Canceller)
        Me.Controls.Add(Me.AddSupButton)
        Me.Controls.Add(Me.ComboBox1)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.quantityBox)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.ItemNameLabel)
        Me.Controls.Add(Me.Label1)
        Me.Margin = New System.Windows.Forms.Padding(2)
        Me.Name = "AddItemFromFridge"
        Me.Text = "Add Item To An Existing List"
        CType(Me.quantityBox, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents ItemNameLabel As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents quantityBox As NumericUpDown
    Friend WithEvents Label3 As Label
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents AddSupButton As Button
    Friend WithEvents Canceller As Button
End Class
