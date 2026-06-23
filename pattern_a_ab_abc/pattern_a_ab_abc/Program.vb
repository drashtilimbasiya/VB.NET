Module module1
    Sub main()
        Dim rows As Integer
        Console.Write("Enter number of rows:")
        rows = Convert.ToInt32(Console.ReadLine())

        For i As Integer = 1 To rows
            For j As Integer = 0 To i - 1

                Console.Write(Chr(65 + j))

            Next
            Console.WriteLine()

        Next
        Console.ReadKey()

    End Sub
End Module