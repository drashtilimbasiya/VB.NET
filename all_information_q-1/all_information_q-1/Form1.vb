Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim Name As String = TextBox1.Text
        Dim RollNo As String = TextBox2.Text
        Dim Course As String = TextBox3.Text
        Dim University As String = TextBox4.Text
        Dim message As String = "Student Name:" & Name & vbCrLf & "Roll No:" & RollNo & vbCrLf & "Course:" & Course & vbCrLf & "University:" & University
        MessageBox.Show(message, "Student Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub
End Class
