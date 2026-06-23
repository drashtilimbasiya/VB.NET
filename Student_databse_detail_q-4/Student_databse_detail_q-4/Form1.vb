Imports Microsoft.Data.SqlClient
Public Class Form1
    Dim con As New SqlConnection("Data Source=localhost\SQLEXPRESS;Initial Catalog=student_data;Integrated Security=True;Trust Server Certificate=True")
    Public s_id As Integer = 0
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            Dim gender As String = If(RadioButton1.Checked, "Male", "Female")
            Dim cmd As SqlCommand
            If s_id = 0 Then
                cmd = New SqlCommand(
                    "insert into stud_table
                    (s_name,dob,gender,city,fees)
                    values(@s_name,@dob,@gender,@city,@fees)", con)
            Else
                cmd = New SqlCommand(
                    "update stud_table set
                    s_name=@s_name,
                    dob=@dob,
                    gender=@gender,
                    city=@city,
                    fees=@fees
                    where s_id=@s_id", con)
                cmd.Parameters.AddWithValue("@s_id", s_id)
            End If
            cmd.Parameters.AddWithValue("@s_name", TextBox2.Text)
            cmd.Parameters.AddWithValue("@dob", DateTimePicker1.Value)
            cmd.Parameters.AddWithValue("@gender", gender)
            cmd.Parameters.AddWithValue("@city", ComboBox1.Text)
            cmd.Parameters.AddWithValue("@fees", TextBox3.Text)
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
