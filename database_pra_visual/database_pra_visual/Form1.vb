Imports Microsoft.Data.SqlClient

Public Class Form1
    Dim con As New SqlConnection("Data Source=localhost\SQLEXPRESS;Initial Catalog=sy_bca_34;Integrated Security=True;Trust Server Certificate=True")
    Public StudentId As Integer = 0

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            Dim Gender As String = If(RadioButton1.Checked, "Male", "Female")
            Dim Skill As String = " "
            For Each item In CheckedListBox1.CheckedItems
                Skill &= item.ToString() & ","

            Next
            Skill = Skill.TrimEnd(","c)

            Dim cmd As SqlCommand

            If StudentId = 0 Then
                cmd = New SqlCommand(
                    "INSERT INTO sy_bca_34
                    (StudentName,RollNo,Gender,DOB,Course,Skill,City)
                    VALUES(@name,@roll,@gender,@dob,@course,@skill,@city)", con)

            Else
                cmd = New SqlCommand(
                "UPDATE sy_bca_34 SET
                StudentName=@name,
                RollNo=@roll,
                Gender=@gender,
                DOB=@dob,
                Course=@course,
                Skill=@skill,
                City=@city
                WHERE StudentId=@id", con)

                cmd.Parameters.AddWithValue("@id", StudentId)
            End If

            cmd.Parameters.AddWithValue("@name", TextBox1.Text)
            cmd.Parameters.AddWithValue("@roll", TextBox2.Text)
            cmd.Parameters.AddWithValue("@gender", Gender)
            cmd.Parameters.AddWithValue("@dob", DateTimePicker1.Value)
            cmd.Parameters.AddWithValue("@course", ComboBox1.Text)
            cmd.Parameters.AddWithValue("@skill", Skill)
            cmd.Parameters.AddWithValue("@city", ListBox1.Text)

            con.Open()
                cmd.ExecuteNonQuery()

                MessageBox.Show("Data saved Successfully")

                Dim f As New form2
                f.Show()
                Me.Hide()

                Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)

        Finally
            con.Close()




        End Try
    End Sub
End Class
