Imports System.Net.Security

Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim num1 As Integer = Val(TextBox1.Text)
        Dim num2 As Integer = Val(TextBox2.Text)
        Dim num3 As Integer = Val(TextBox3.Text)
        Dim max As Integer
        max = num1
        If num2 > max Then
            max = num2
        End If

        If num3 > max Then
            max = num3
        End If
        Label5.Text = "Largest Number is: " & max
        'MessageBox.Show(Label5.Text & max)
    End Sub
End Class
