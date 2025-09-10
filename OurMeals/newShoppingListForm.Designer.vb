<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class newShoppingListForm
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
        Me.CancelBut = New System.Windows.Forms.Button()
        Me.CreateBut = New System.Windows.Forms.Button()
        Me.listNameTextbox = New System.Windows.Forms.TextBox()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(72, 34)
        Me.Label1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(209, 20)
        Me.Label1.TabIndex = 10
        Me.Label1.Text = "Enter new Shopping List name"
        '
        'CancelBut
        '
        Me.CancelBut.Location = New System.Drawing.Point(184, 126)
        Me.CancelBut.Margin = New System.Windows.Forms.Padding(2)
        Me.CancelBut.Name = "CancelBut"
        Me.CancelBut.Size = New System.Drawing.Size(114, 39)
        Me.CancelBut.TabIndex = 9
        Me.CancelBut.Text = "Cancel"
        Me.CancelBut.UseVisualStyleBackColor = True
        '
        'CreateBut
        '
        Me.CreateBut.Location = New System.Drawing.Point(49, 126)
        Me.CreateBut.Margin = New System.Windows.Forms.Padding(2)
        Me.CreateBut.Name = "CreateBut"
        Me.CreateBut.Size = New System.Drawing.Size(114, 39)
        Me.CreateBut.TabIndex = 8
        Me.CreateBut.Text = "Create New"
        Me.CreateBut.UseVisualStyleBackColor = True
        '
        'listNameTextbox
        '
        Me.listNameTextbox.Location = New System.Drawing.Point(49, 74)
        Me.listNameTextbox.Margin = New System.Windows.Forms.Padding(2)
        Me.listNameTextbox.Name = "listNameTextbox"
        Me.listNameTextbox.Size = New System.Drawing.Size(250, 27)
        Me.listNameTextbox.TabIndex = 6
        '
        'newShoppingListForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoSize = True
        Me.ClientSize = New System.Drawing.Size(349, 192)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.CancelBut)
        Me.Controls.Add(Me.CreateBut)
        Me.Controls.Add(Me.listNameTextbox)
        Me.Margin = New System.Windows.Forms.Padding(2)
        Me.Name = "newShoppingListForm"
        Me.Text = "Create New Shopping List"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents CancelBut As Button
    Friend WithEvents CreateBut As Button
    Friend WithEvents listNameTextbox As TextBox
End Class
