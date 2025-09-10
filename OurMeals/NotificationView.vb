Public Class NotificationView
    Public Sub AddNotification(message As String)
        Me.DataGridView1.Rows.Add(message, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"))
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick

    End Sub
End Class