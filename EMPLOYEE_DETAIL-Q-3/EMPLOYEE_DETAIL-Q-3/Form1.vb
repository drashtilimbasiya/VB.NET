
Imports Microsoft.Data.SqlClient
Public Class Form1
    Dim con As New SqlConnection("Data Source=localhost\SQLEXPRESS;Initial Catalog=employee_data-q-3;Integrated Security=True;Trust Server Certificate=True")
    Public e_id As Integer = 0

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim cmd As SqlCommand

        cmd = New SqlCommand(
                "insert into emp_table(name,department,designation,salary)
                values(@name,@department,@designation,@salary)", con)


        cmd.Parameters.AddWithValue("@name", TextBox1.Text)
        cmd.Parameters.AddWithValue("@department", TextBox2.Text)
        cmd.Parameters.AddWithValue("@designation", TextBox3.Text)
        cmd.Parameters.AddWithValue("@salary", TextBox4.Text)

        con.Open()
        cmd.ExecuteNonQuery()

        MessageBox.Show("Data saved successfully")
        Dim f As New Form2
        f.Show()
        Me.Hide()
        con.Close()
    End Sub
End Class
