Imports System.Reflection.Emit

Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ListBox1.Items.Add("PVR mall 1")
        ListBox1.Items.Add("PVR mall 2")
        ListBox1.Items.Add("PVR mall 3")
    End Sub

    Private Sub ListBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ListBox1.SelectedIndexChanged
        Dim selectedcinema As String = ListBox1.SelectedItem.ToString()
        If selectedcinema = "PVR mall 1" Then
            Label1.Text = "Movies Running:" & vbCrLf &
                          "1. Leo - Action - 2h 30m" & vbCrLf &
                          "2. Jawan - Drama - 2h 45m" & vbCrLf &
                          "3. Avatar 2 - Comedy - 3h 10m"
        ElseIf selectedcinema = "PVR mall 2" Then
            Label1.Text = "Movies Running:" & vbCrLf &
                          "1. Animal - Drama - 2h 50m" & vbCrLf &
                          "2. Salaar - Action - 2h 40m" & vbCrLf &
                          "3. Dunki - Comedy - 2h 20m"
        ElseIf selectedcinema = "PVR mall 3" Then
            Label1.Text = "Movies Running:" & vbCrLf &
                          "1. Tiger 3 - Action - 2h 35m" & vbCrLf &
                          "2. Pathaan - Drama - 2h 30m" & vbCrLf &
                          "3. Aquaman - Comedy - 2h 10m"
        End If
    End Sub
End Class
