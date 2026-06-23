Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If ComboBox1.Text <> "" Then
            ComboBox1.Items.Add(ComboBox1.Text)
        Else
            MessageBox.Show("Please enter type of ice-cream")
        End If
        ComboBox1.Text = ""
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If ComboBox1.SelectedIndex <> -1 Then
            ComboBox1.Items.Remove(ComboBox1.Text)
        Else
            MessageBox.Show("Please select type of ice-cream to remove")
        End If
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        If ComboBox1.Items.Count = 0 Then
            MessageBox.Show("You have not enter any type of ice-cream so not clear form")
        Else
            ComboBox1.Items.Clear()
        End If

    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        If ComboBox1.Items.Count = 0 Then
            MessageBox.Show("You are nor insert any type of ice-cream")
        Else
            Dim items As String = ""
            For Each item In ComboBox1.Items
                items &= item.ToString() & vbCrLf
            Next
            MessageBox.Show(items, "Types of Ice-Cream")
        End If
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Me.Close()
    End Sub
End Class
