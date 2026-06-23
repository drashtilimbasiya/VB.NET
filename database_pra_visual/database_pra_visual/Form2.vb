Imports Microsoft.Data.SqlClient

Public Class Form2

    Dim Con As New SqlConnection("Data Source=localhost\SQLEXPRESS;Initial Catalog=sy_bca_34;Integrated Security=True;Trust Server Certificate=True")

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        LoadData()
    End Sub

    Sub LoadData()
        Dim cmd As New SqlCommand("SELECT * FROM sy_bca_34", Con)
        Dim da As New SqlDataAdapter(cmd)
        Dim dt As New DataTable
        da.Fill(dt)
        DataGridView1.DataSource = dt
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click

        Dim id As Integer = DataGridView1.CurrentRow.Cells("StudentId").Value
        Dim cmd As New SqlCommand("DELETE FROM sy_bca_34 WHERE StudentId=@id", Con)
        cmd.Parameters.AddWithValue("@id", id)

        Con.Open()
        cmd.ExecuteNonQuery()
        Con.Close()

        MessageBox.Show("Record Deleted")
        LoadData()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Form1.Show()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim f As New Form1
        f.StudentId = DataGridView1.CurrentRow.Cells("StudentId").Value
        f.TextBox1.Text = DataGridView1.CurrentRow.Cells("StudentName").Value
        f.TextBox2.Text = DataGridView1.CurrentRow.Cells("RollNo").Value
        f.DateTimePicker1.Value = DataGridView1.CurrentRow.Cells("DOB").Value
        f.ComboBox1.Text = DataGridView1.CurrentRow.Cells("Course").Value
        f.ListBox1.Text = DataGridView1.CurrentRow.Cells("City").Value

        If DataGridView1.CurrentRow.Cells("Gender").Value = "Male" Then
            f.RadioButton1.Checked = True
        Else
            f.RadioButton2.Checked = True
        End If

        Dim Skill() As String = DataGridView1.CurrentRow.Cells("Skill").Value.ToString.Split(","c)
        For i = 0 To f.CheckedListBox1.Items.Count - 1
            If Skill.Contains(f.CheckedListBox1.Items(i).ToString) Then
                f.CheckedListBox1.SetItemChecked(i, True)

            End If
        Next

        f.Show()
        Me.Hide()
    End Sub
End Class