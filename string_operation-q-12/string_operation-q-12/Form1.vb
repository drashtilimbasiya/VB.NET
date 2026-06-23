Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim string1 As String = TextBox1.Text
        Dim string2 As String = TextBox2.Text

        Dim strcpy As String = string2

        Dim strcmp As String
        If string1 = string2 Then
            strcmp = "Both strings are equal"
        Else
            strcmp = "Both strings are not equal"
        End If

        Dim strcat As String = string1 & string2

        Dim strlen As String = string2.Length

        Dim strrev As String = " "
        For i As Integer = string1.Length - 1 To 0 Step -1
            strrev &= string1(i)
        Next

        Dim result As String =
            "strcpy: " & strcpy & vbCrLf &
            "strcmp: " & strcmp & vbCrLf &
            "strcat: " & strcat & vbCrLf &
            "strlen: " & strlen & vbCrLf &
            "strrev: " & strrev & vbCrLf
        MessageBox.Show(result, "String functions")


    End Sub
End Class
