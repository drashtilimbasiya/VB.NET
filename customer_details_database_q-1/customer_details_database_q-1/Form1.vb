Imports Microsoft.Data.SqlClient
Public Class Form1
    Dim con As New SqlConnection("Data Source=localhost\SQLEXPRESS;Initial Catalog=customer_q1;Integrated Security=True;Trust Server Certificate=True")
    Public id As Integer = 0
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            Dim gender As String = If(RadioButton1.Checked, "Male", "Female")
            Dim cmd As SqlCommand
            If id = 0 Then
                cmd = New SqlCommand(
                    "insert into customer_table
                    (name,dob,gender,city)
                    values(@name,@dob,@gender,@city)", con)
            Else
                cmd = New SqlCommand(
                "update customer_table set
                name=@name,
                dob=@dob,
                gender=@gender,
                city=@city
                where id=@id", con)
                cmd.Parameters.AddWithValue("@id", id)
            End If

            cmd.Parameters.AddWithValue("@name", TextBox2.Text)
            cmd.Parameters.AddWithValue("@dob", DateTimePicker1.Value)
            cmd.Parameters.AddWithValue("@gender", gender)
            cmd.Parameters.AddWithValue("@city", ComboBox1.Text)
            con.Open()
            cmd.ExecuteNonQuery()
            MessageBox.Show("Data saved successfully")

            Dim f As New Form2
            f.Show()
            Me.Hide()
        Catch ex As Exception
            MessageBox.Show("Error:" & ex.Message)

        Finally
            con.Close()
        End Try
    End Sub
End Class


