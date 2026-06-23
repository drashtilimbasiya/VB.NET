Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim total As Double
        Dim discount As Double
        Dim final_price As Double
        total = TextBox2.Text * TextBox3.Text
        discount = total * 0.15
        final_price = total - discount
        'TextBox4.Text = total
        'TextBox5.Text = discount
        'TextBox6.Text = final_price
        Dim result As String =
            "Before Total: " & total & vbCrLf &
            "Discount Amount: " & discount & vbCrLf &
            "Final Price: " & final_price
        MessageBox.Show(result, "Finding after discount amount")
    End Sub
End Class
