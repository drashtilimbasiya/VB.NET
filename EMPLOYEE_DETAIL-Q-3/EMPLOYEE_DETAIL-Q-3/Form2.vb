Imports Microsoft.Data.SqlClient
Public Class Form2
    Dim con As New SqlConnection("Data Source=localhost\SQLEXPRESS;Initial Catalog=employee_data-q-3;Integrated Security=True;Trust Server Certificate=True")

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
    End Sub
    Sub LoadData()
        Dim cmd As New SqlCommand("select * from emp_table", con)
        Dim da As New SqlDataAdapter(cmd)
        Dim dt As New DataTable
        da.Fill(dt)
        DataGridView1.DataSource = dt
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim e_id As Integer = DataGridView1.CurrentRow.Cells("e_id").Value
        con.Open()
        Dim cmd As New SqlCommand("select count(*) from emp_table where e_id=@e_id", con)
        cmd.Parameters.AddWithValue("@e_id", e_id)
        Dim count As Integer = cmd.ExecuteScalar()
        If count > 0 Then
            MessageBox.Show("Employee Exists")
        Else
            MessageBox.Show("Employee not found")

        End If
        con.Close()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim cmd As New SqlCommand("update emp_table set salary=salary+(salary*0.10)", con)
        con.Open()
        cmd.ExecuteNonQuery()
        con.Close()
        MessageBox.Show("Salary increase by 10%")
        LoadData()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        con.Open()
        Dim da As New SqlDataAdapter("select department, count(*) as employee from emp_table group by department", con)
        Dim dt As New DataTable()
        da.Fill(dt)
        DataGridView1.DataSource = dt
        con.Close()
    End Sub
End Class