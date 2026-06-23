Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim length As Double = Val(TextBox1.Text)
        Dim width As Double = Val(TextBox2.Text)
        Dim height As Double = Val(TextBox3.Text)
        Dim area As Double
        area = 2 * (length * width + width * height + height * length)
        MessageBox.Show("Area of box is: " & area, "Box Area", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub
End Class
