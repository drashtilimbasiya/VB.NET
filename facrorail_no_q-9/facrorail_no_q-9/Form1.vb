Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim num As Integer = Val(TextBox1.Text)
        Dim i As Integer
        Dim fact As Integer = 1
        For i = 1 To num
            fact = fact * i
        Next
        MessageBox.Show("Factorial Number of " & num & " is: " & fact)
    End Sub
End Class
