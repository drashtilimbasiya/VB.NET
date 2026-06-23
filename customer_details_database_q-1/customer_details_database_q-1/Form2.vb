Imports Microsoft.Data.SqlClient
Public Class Form2
    Dim con As New SqlConnection("Data Source=localhost\SQLEXPRESS;Initial Catalog=customer_q1;Integrated Security=True;Trust Server Certificate=True")
    Sub LoadData()
        Dim cmd As New SqlCommand("select * from customer_table", con)
        Dim da As New SqlDataAdapter(cmd)
        Dim dt As New DataTable
        da.Fill(dt)
        DataGridView1.DataSource = dt
    End Sub
    Sub LoadSuratCustomers()
        Dim cmd As New SqlCommand("select * from customer_table where city='Surat' ", con)
        Dim da As New SqlDataAdapter(cmd)
        Dim dt As New DataTable
        da.Fill(dt)
        DataGridView1.DataSource = dt
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Form1.Show()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim id As Integer = DataGridView1.CurrentRow.Cells("id").Value
        Dim cmd As New SqlCommand("delete from customer_table where id=@id", con)
        cmd.Parameters.AddWithValue("@id", id)
        con.Open()
        cmd.ExecuteNonQuery()
        con.Close()
        MessageBox.Show("Record Deleted")
        LoadData()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim f As New Form1
        f.id = DataGridView1.CurrentRow.Cells("id").Value
        f.TextBox2.Text = DataGridView1.CurrentRow.Cells("name").Value
        f.DateTimePicker1.Value = DataGridView1.CurrentRow.Cells("dob").Value
        f.ComboBox1.Text = DataGridView1.CurrentRow.Cells("city").Value
        If DataGridView1.CurrentRow.Cells("gender").Value = "Male" Then
            f.RadioButton1.Checked = True
        Else
            f.RadioButton2.Checked = True
        End If
        f.Show()
        Me.Hide()
    End Sub

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        LoadSuratCustomers()
    End Sub
End Class