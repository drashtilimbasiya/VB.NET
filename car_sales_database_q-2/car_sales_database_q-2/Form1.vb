Imports Microsoft.Data.SqlClient
Public Class Form1
    Dim con As New SqlConnection("Data Source=localhost\SQLEXPRESS;Initial Catalog=car_database;Integrated Security=True;Trust Server Certificate=True")
    Public car_id As Integer = 0
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            Dim cmd As SqlCommand
            If car_id = 0 Then
                cmd = New SqlCommand("
                        insert into car_table
                        (car_no,car_name,car_model,price,qty,remark)
                        values(@car_no,@car_name,@car_model,@price,@qty,@remark)", con)
            Else
                cmd = New SqlCommand(
                    "update car_table set
                    car_no=@car_no,
                    car_name=@car_name,
                    car_model=@car_model,
                    price=@price,
                    qty=@qty,
                    remark=@remark
                    where car_id=@id", con)
                cmd.Parameters.AddWithValue("@id", car_id)
            End If

            cmd.Parameters.AddWithValue("@car_no", TextBox1.Text)
            cmd.Parameters.AddWithValue("@car_name", TextBox2.Text)
            cmd.Parameters.AddWithValue("@car_model", TextBox3.Text)
            cmd.Parameters.AddWithValue("@price", TextBox4.Text)
            cmd.Parameters.AddWithValue("@qty", TextBox5.Text)
            cmd.Parameters.AddWithValue("@remark", TextBox6.Text)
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






