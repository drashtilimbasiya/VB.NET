Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim number As Integer = 101
        Dim price As Double = 101.001
        Dim status As Boolean = True
        Dim todaydate As Date = Date.Now
        Dim letter As Char = "D"

        Dim result As String =
            "Integer: " & CStr(number) & vbCrLf &
            "Double: " & CStr(price) & vbCrLf &
            "Boolean: " & CStr(status) & vbCrLf &
            "Date: " & CStr(todaydate) & vbCrLf &
            "Char: " & CStr(letter)
        MessageBox.Show(result, "Types are converted into String")
    End Sub
End Class
