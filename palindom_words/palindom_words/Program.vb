Module Module1
    Sub main()

        Console.Write("Enter String:")
        Dim pelindrom As String = Console.ReadLine().Replace(" ", "").ToLower()

        Dim reverse As String = ""
        For i As Integer = pelindrom.Length - 1 To 0 Step -1
            reverse &= pelindrom(i)
        Next
        If pelindrom = reverse Then
            Console.WriteLine("This string is a palindrome")
        Else
            Console.WriteLine("This string is not a palindrome")
        End If
        Console.WriteLine()
    End Sub
End Module