Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim num1 As Double = Val(TextBox1.Text)
        Dim num2 As Double = Val(TextBox2.Text)
        TextBox3.Text = (num1 + num2).ToString()
        TextBox4.Text = (num1 - num2).ToString()
        TextBox5.Text = (num1 * num2).ToString()
        If num2 <> 0 Then
            TextBox6.Text = (num1 / num2).ToString()
        Else
            TextBox6.Text = "Cannot divide by Zero"
        End If
    End Sub
End Class
