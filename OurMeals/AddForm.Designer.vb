<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AddForm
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
        Me.option3 = New System.Windows.Forms.Label()
        Me.itemnameinput = New System.Windows.Forms.TextBox()
        Me.option4 = New System.Windows.Forms.Label()
        Me.quantityinput = New System.Windows.Forms.NumericUpDown()
        Me.AddConfirm = New System.Windows.Forms.Button()
        Me.CancelConfirm = New System.Windows.Forms.Button()
        CType(Me.quantityinput, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'option3
        '
        Me.option3.AutoSize = True
        Me.option3.Location = New System.Drawing.Point(50, 46)
        Me.option3.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.option3.Name = "option3"
        Me.option3.Size = New System.Drawing.Size(86, 20)
        Me.option3.TabIndex = 0
        Me.option3.Text = "Item Name:"
        '
        'itemnameinput
        '
        Me.itemnameinput.Location = New System.Drawing.Point(138, 46)
        Me.itemnameinput.Margin = New System.Windows.Forms.Padding(2)
        Me.itemnameinput.Name = "itemnameinput"
        Me.itemnameinput.Size = New System.Drawing.Size(173, 27)
        Me.itemnameinput.TabIndex = 1
        '
        'option4
        '
        Me.option4.AutoSize = True
        Me.option4.Location = New System.Drawing.Point(66, 81)
        Me.option4.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.option4.Name = "option4"
        Me.option4.Size = New System.Drawing.Size(68, 20)
        Me.option4.TabIndex = 2
        Me.option4.Text = "Quantity:"
        '
        'quantityinput
        '
        Me.quantityinput.Location = New System.Drawing.Point(139, 83)
        Me.quantityinput.Margin = New System.Windows.Forms.Padding(2)
        Me.quantityinput.Name = "quantityinput"
        Me.quantityinput.Size = New System.Drawing.Size(171, 27)
        Me.quantityinput.TabIndex = 3
        '
        'AddConfirm
        '
        Me.AddConfirm.Location = New System.Drawing.Point(66, 130)
        Me.AddConfirm.Margin = New System.Windows.Forms.Padding(2)
        Me.AddConfirm.Name = "AddConfirm"
        Me.AddConfirm.Size = New System.Drawing.Size(101, 35)
        Me.AddConfirm.TabIndex = 4
        Me.AddConfirm.Text = "Add Item"
        Me.AddConfirm.UseVisualStyleBackColor = True
        '
        'CancelConfirm
        '
        Me.CancelConfirm.Location = New System.Drawing.Point(210, 130)
        Me.CancelConfirm.Margin = New System.Windows.Forms.Padding(2)
        Me.CancelConfirm.Name = "CancelConfirm"
        Me.CancelConfirm.Size = New System.Drawing.Size(101, 35)
        Me.CancelConfirm.TabIndex = 5
        Me.CancelConfirm.Text = "Cancel"
        Me.CancelConfirm.UseVisualStyleBackColor = True
        '
        'AddForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoSize = True
        Me.ClientSize = New System.Drawing.Size(364, 186)
        Me.Controls.Add(Me.CancelConfirm)
        Me.Controls.Add(Me.AddConfirm)
        Me.Controls.Add(Me.quantityinput)
        Me.Controls.Add(Me.option4)
        Me.Controls.Add(Me.itemnameinput)
        Me.Controls.Add(Me.option3)
        Me.Margin = New System.Windows.Forms.Padding(2)
        Me.Name = "AddForm"
        Me.Text = "Add a New Item"
        CType(Me.quantityinput, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents option3 As Label
    Friend WithEvents itemnameinput As TextBox
    Friend WithEvents option4 As Label
    Friend WithEvents quantityinput As NumericUpDown
    Friend WithEvents AddConfirm As Button
    Friend WithEvents CancelConfirm As Button
End Class
