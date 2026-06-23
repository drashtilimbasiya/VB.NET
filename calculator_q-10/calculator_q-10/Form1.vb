Public Class Form1
    Dim firstno As Double = 0
    Dim secondno As Double = 0
    Dim operation As String = " "
    Dim isOperationClicked As Boolean = True

    Private Sub Btnnumber_click(sender As Object, e As EventArgs) Handles Button2.Click, Button5.Click, Button6.Click, Button7.Click, Button9.Click, Button10.Click, Button11.Click, Button13.Click, Button14.Click, Button15.Click, Button3.Click
        Dim btn As Button = CType(sender, Button)
        If isOperationClicked Then
            TextBox2.Text = ""
            isOperationClicked = False
        End If

        If btn.Text = "." AndAlso TextBox2.Text.Contains(".") Then
            Return
        End If

        TextBox2.Text &= btn.Text
    End Sub

    Private Sub BtnOperator_Click(sender As Object, e As EventArgs) Handles Button8.Click, Button12.Click, Button16.Click, Button20.Click
        Dim btn As Button = CType(sender, Button)
        firstno = Val(TextBox2.Text)
        operation = btn.Text
        isOperationClicked = True
    End Sub

    Private Sub BtnEquals_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Dim result As Double = 0
        secondno = Val(TextBox2.Text)

        Select Case operation
            Case "+"
                result = firstno + secondno
            Case "-"
                result = firstno - secondno
            Case "*"
                result = firstno * secondno
            Case "/"
                If secondno = 0 Then
                    MessageBox.Show("Cannot divided by zero")
                End If
                result = firstno / secondno
        End Select
        TextBox2.Text = result.ToString()
        isOperationClicked = True
    End Sub

    Private Sub BtnClear_Click(sender As Object, e As EventArgs) Handles Button23.Click
        TextBox2.Clear()
        firstno = 0
        operation = ""
        isOperationClicked = False
    End Sub

End Class
