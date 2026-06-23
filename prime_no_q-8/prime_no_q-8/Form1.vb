Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim num As Integer = Val(TextBox1.Text)
        Dim i As Integer
        Dim count As Integer = 0
        For i = 1 To num
            If num Mod i = 0 Then
                count = count + 1
            End If
        Next
        If count = 2 Then
            MessageBox.Show(num & " is a Prime Number")
        Else
            MessageBox.Show(num & " is a non Prime Number")
        End If
    End Sub
End Class
