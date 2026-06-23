Imports Microsoft.Data.SqlClient

Public Class Form2
    Dim con As New SqlConnection("Data Source=localhost\SQLEXPRESS;Initial Catalog=car_database;Integrated Security=True;Trust Server Certificate=True")

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadCarData()
        LoadSalesData()
    End Sub
    Sub LoadCarData()
        Dim cmd As New SqlCommand("select * from car_table", con)
        Dim da As New SqlDataAdapter(cmd)
        Dim dt As New DataTable
        da.Fill(dt)
        DataGridView1.DataSource = dt
    End Sub

    Sub LoadSalesData()
        Dim query As String = "select c.car_id,c.car_no,c.car_name,s.no_of_cars,s.date from sale_table1 s inner join car_table c on s.car_id=c.car_id"
        Dim da As New SqlDataAdapter(query, con)
        Dim dt As New DataTable
        da.Fill(dt)
        DataGridView2.DataSource = dt


    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim id As Integer = DataGridView1.CurrentRow.Cells("car_id").Value
        Dim cmd1 As New SqlCommand("delete from sale_table1 where car_id=@id", con)
        cmd1.Parameters.AddWithValue("@id", id)
        con.Open()
        cmd1.ExecuteNonQuery()

        Dim cmd2 As New SqlCommand("delete from car_table where car_id=@id", con)
        cmd2.Parameters.AddWithValue("@id", id)
        cmd2.ExecuteNonQuery()

        con.Close()
        MessageBox.Show("Record Deleted")
        LoadCarData()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Form1.Show()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim f As New Form1
        f.car_id = DataGridView1.CurrentRow.Cells("car_id").Value
        f.TextBox1.Text = DataGridView1.CurrentRow.Cells("car_no").Value
        f.TextBox2.Text = DataGridView1.CurrentRow.Cells("car_name").Value
        f.TextBox3.Text = DataGridView1.CurrentRow.Cells("car_model").Value
        f.TextBox4.Text = DataGridView1.CurrentRow.Cells("price").Value
        f.TextBox5.Text = DataGridView1.CurrentRow.Cells("qty").Value
        f.TextBox6.Text = DataGridView1.CurrentRow.Cells("remark").Value
        f.Show()
        Me.Hide()

    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Dim cmd As New SqlCommand(
            "select top 1 c.car_name,c.car_no,sum(s.no_of_cars) as totalsold from sale_table1 s inner join car_table c on s.car_id=c.car_id group by c.car_name,c.car_no order by totalsold desc", con)
        Dim da As New SqlDataAdapter(cmd)
        Dim dt As New DataTable
        da.Fill(dt)
        DataGridView2.DataSource = dt
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Dim cmd As New SqlCommand(
            "select * from car_table where qty=0", con)
        Dim da As New SqlDataAdapter(cmd)
        Dim dt As New DataTable
        da.Fill(dt)
        DataGridView1.DataSource = dt
    End Sub


End Class