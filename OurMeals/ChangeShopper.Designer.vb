<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ChangeShopper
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
        Me.Label1 = New System.Windows.Forms.Label()
        Me.ComboBox1 = New System.Windows.Forms.ComboBox()
        Me.CancelBut = New System.Windows.Forms.Button()
        Me.CreateBut = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(8, 24)
        Me.Label1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(281, 20)
        Me.Label1.TabIndex = 11
        Me.Label1.Text = "Volunteer or assign a Shopper to this List:"
        '
        'ComboBox1
        '
        Me.ComboBox1.FormattingEnabled = True
        Me.ComboBox1.Items.AddRange(New Object() {"Housemate_1", "Housemate_2", "Housemate_3", "Housemate_4"})
        Me.ComboBox1.Location = New System.Drawing.Point(46, 61)
        Me.ComboBox1.Margin = New System.Windows.Forms.Padding(2)
        Me.ComboBox1.Name = "ComboBox1"
        Me.ComboBox1.Size = New System.Drawing.Size(195, 28)
        Me.ComboBox1.TabIndex = 12
        '
        'CancelBut
        '
        Me.CancelBut.AutoSize = True
        Me.CancelBut.Location = New System.Drawing.Point(156, 113)
        Me.CancelBut.Margin = New System.Windows.Forms.Padding(2)
        Me.CancelBut.Name = "CancelBut"
        Me.CancelBut.Size = New System.Drawing.Size(114, 39)
        Me.CancelBut.TabIndex = 14
        Me.CancelBut.Text = "Cancel"
        Me.CancelBut.UseVisualStyleBackColor = True
        '
        'CreateBut
        '
        Me.CreateBut.AutoSize = True
        Me.CreateBut.Location = New System.Drawing.Point(21, 113)
        Me.CreateBut.Margin = New System.Windows.Forms.Padding(2)
        Me.CreateBut.Name = "CreateBut"
        Me.CreateBut.Size = New System.Drawing.Size(114, 39)
        Me.CreateBut.TabIndex = 13
        Me.CreateBut.Text = "Save"
        Me.CreateBut.UseVisualStyleBackColor = True
        '
        'ChangeShopper
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoSize = True
        Me.ClientSize = New System.Drawing.Size(296, 192)
        Me.Controls.Add(Me.CancelBut)
        Me.Controls.Add(Me.CreateBut)
        Me.Controls.Add(Me.ComboBox1)
        Me.Controls.Add(Me.Label1)
        Me.Margin = New System.Windows.Forms.Padding(2)
        Me.Name = "ChangeShopper"
        Me.Text = "Change Shopper"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents CancelBut As Button
    Friend WithEvents CreateBut As Button
End Class
