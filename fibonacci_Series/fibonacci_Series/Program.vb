Module Module1
    Sub main()
        Console.Write("Enter number of series:")
        Dim series As Integer = Convert.ToInt32(Console.ReadLine())
        Dim a As Integer = 0
        Dim b As Integer = 1
        Dim c As Integer

        For i As Integer = 1 To series
            Console.Write(a & " ")
            c = a + b
            a = b
            b = c
        Next
        Console.ReadLine()
    End Sub
End Module