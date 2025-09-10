<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class EditForm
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
        Me.option1 = New System.Windows.Forms.Label()
        Me.itemnameinput = New System.Windows.Forms.TextBox()
        Me.option2 = New System.Windows.Forms.Label()
        Me.quantityinput = New System.Windows.Forms.NumericUpDown()
        Me.ConfirmButton = New System.Windows.Forms.Button()
        Me.CancelButton = New System.Windows.Forms.Button()
        CType(Me.quantityinput, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'option1
        '
        Me.option1.AutoSize = True
        Me.option1.Location = New System.Drawing.Point(50, 26)
        Me.option1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.option1.Name = "option1"
        Me.option1.Size = New System.Drawing.Size(90, 20)
        Me.option1.TabIndex = 0
        Me.option1.Text = "Item Name: "
        '
        'itemnameinput
        '
        Me.itemnameinput.Location = New System.Drawing.Point(142, 26)
        Me.itemnameinput.Margin = New System.Windows.Forms.Padding(2)
        Me.itemnameinput.Name = "itemnameinput"
        Me.itemnameinput.Size = New System.Drawing.Size(144, 27)
        Me.itemnameinput.TabIndex = 1
        '
        'option2
        '
        Me.option2.AutoSize = True
        Me.option2.Location = New System.Drawing.Point(66, 68)
        Me.option2.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.option2.Name = "option2"
        Me.option2.Size = New System.Drawing.Size(72, 20)
        Me.option2.TabIndex = 2
        Me.option2.Text = "Quantity: "
        '
        'quantityinput
        '
        Me.quantityinput.Location = New System.Drawing.Point(142, 68)
        Me.quantityinput.Margin = New System.Windows.Forms.Padding(2)
        Me.quantityinput.Name = "quantityinput"
        Me.quantityinput.Size = New System.Drawing.Size(143, 27)
        Me.quantityinput.TabIndex = 3
        '
        'ConfirmButton
        '
        Me.ConfirmButton.AutoSize = True
        Me.ConfirmButton.Location = New System.Drawing.Point(50, 125)
        Me.ConfirmButton.Margin = New System.Windows.Forms.Padding(2)
        Me.ConfirmButton.Name = "ConfirmButton"
        Me.ConfirmButton.Size = New System.Drawing.Size(90, 30)
        Me.ConfirmButton.TabIndex = 4
        Me.ConfirmButton.Text = "Confirm"
        Me.ConfirmButton.UseVisualStyleBackColor = True
        '
        'CancelButton
        '
        Me.CancelButton.AutoSize = True
        Me.CancelButton.Location = New System.Drawing.Point(195, 125)
        Me.CancelButton.Margin = New System.Windows.Forms.Padding(2)
        Me.CancelButton.Name = "CancelButton"
        Me.CancelButton.Size = New System.Drawing.Size(90, 30)
        Me.CancelButton.TabIndex = 5
        Me.CancelButton.Text = "Cancel"
        Me.CancelButton.UseVisualStyleBackColor = True
        '
        'EditForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoSize = True
        Me.ClientSize = New System.Drawing.Size(336, 170)
        Me.Controls.Add(Me.CancelButton)
        Me.Controls.Add(Me.ConfirmButton)
        Me.Controls.Add(Me.quantityinput)
        Me.Controls.Add(Me.option2)
        Me.Controls.Add(Me.itemnameinput)
        Me.Controls.Add(Me.option1)
        Me.Margin = New System.Windows.Forms.Padding(2)
        Me.MdiChildrenMinimizedAnchorBottom = False
        Me.Name = "EditForm"
        Me.Text = "Edit Item"
        CType(Me.quantityinput, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents option1 As Label
    Friend WithEvents itemnameinput As TextBox
    Friend WithEvents option2 As Label
    Friend WithEvents quantityinput As NumericUpDown
    Friend WithEvents ConfirmButton As Button
    Friend WithEvents CancelButton As Button
End Class
