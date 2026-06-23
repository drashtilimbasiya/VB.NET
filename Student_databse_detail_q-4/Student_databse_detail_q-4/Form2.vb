Imports System.Data.Common
Imports System.Windows.Forms.VisualStyles.VisualStyleElement
Imports Microsoft.Data.SqlClient
Public Class Form2
    Dim con As New SqlConnection("Data Source=localhost\SQLEXPRESS;Initial Catalog=student_data;Integrated Security=True;Trust Server Certificate=True")
    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
    End Sub
    Sub LoadData()
        Dim cmd As New SqlCommand("select * from stud_table", con)
        Dim da As New SqlDataAdapter(cmd)
        Dim dt As New DataTable
        da.Fill(dt)
        DataGridView1.DataSource = dt
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim s_id As Integer = DataGridView1.CurrentRow.Cells("s_id").Value
        Dim cmd As New SqlCommand("delete from stud_table where s_id=@s_id", con)
        cmd.Parameters.AddWithValue("@s_id", s_id)
        con.Open()
        cmd.ExecuteNonQuery()
        con.Close()
        MessageBox.Show("Record deleted")
        LoadData()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Form1.Show()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim f As New Form1
        f.s_id = DataGridView1.CurrentRow.Cells("s_id").Value
        f.TextBox2.Text = DataGridView1.CurrentRow.Cells("s_name").Value
        f.DateTimePicker1.Value = DataGridView1.CurrentRow.Cells("dob").Value
        f.ComboBox1.Text = DataGridView1.CurrentRow.Cells("city").Value
        f.TextBox3.Text = DataGridView1.CurrentRow.Cells("fees").Value
        If DataGridView1.CurrentRow.Cells("gender").Value = "Male" Then
            f.RadioButton1.Checked = True
        Else
            f.RadioButton2.Checked = True
        End If
        f.Show()
        Me.Hide()

    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Try
            If ComboBox1.Text = "" Then
                MessageBox.Show("Please select a city")
            End If
            Dim da As New SqlDataAdapter("select * from stud_table where city=@city", con)
            da.SelectCommand.Parameters.AddWithValue("@city", ComboBox1.Text)
            Dim dt As New DataTable()
            da.Fill(dt)

            If dt.Rows.Count > 0 Then
                DataGridView1.DataSource = dt
            Else
                MessageBox.Show("No record found for selectde city")
                DataGridView1.DataSource = Nothing
            End If

        Catch ex As Exception
            MessageBox.Show("Error:" & ex.Message)
        End Try

    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Try
            Dim da As New SqlDataAdapter("select gender, count(*) as total_students from stud_table group by gender", con)
            Dim dt As New DataTable()
            da.Fill(dt)
            DataGridView1.DataSource = dt

        Catch ex As Exception
            MessageBox.Show("Error:" & ex.Message)
        End Try
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Try
            Dim da As New SqlDataAdapter("select * from stud_table where fees>30000 ", con)
            Dim dt As New DataTable()
            da.Fill(dt)
            DataGridView1.DataSource = dt

        Catch ex As Exception
            MessageBox.Show("Error:" & ex.Message)
        End Try
    End Sub
End Class