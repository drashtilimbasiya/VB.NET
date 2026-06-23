Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Label1.Text = " "
        For i As Integer = 1 To 10
            Label1.Text &= i.ToString() & vbCrLf
        Next
        'MessageBox.Show(Label1.Text, "Number from 1 to 10")
    End Sub
End Class
