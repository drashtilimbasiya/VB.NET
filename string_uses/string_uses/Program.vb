Module Module1
    Sub main()
        Console.Write("Enter String1:")
        Dim str1 As String = Console.ReadLine()
        Console.Write("Enter String2:")
        Dim str2 As String = Console.ReadLine()

        Dim strcpy As String = str2
        Console.WriteLine("strcpy: " & strcpy)

        Dim strcmp As String
        If str1 = str2 Then
            strcmp = "Both strings are equal"
        Else
            strcmp = "Both strings are not equal"
        End If
        Console.WriteLine("strcmp: " & strcmp)

        Dim strcat As String = str1 & str2
        Console.WriteLine("strcat: " & strcat)

        Dim strlen As String = str1.Length
        Console.WriteLine("strlen: " & strlen)

        Dim strrev As String = " "
        For i As Integer = str1.Length - 1 To 0 Step -1
            strrev &= str1(i)
        Next
        Console.WriteLine("strrev: " & strrev)


    End Sub
End Module