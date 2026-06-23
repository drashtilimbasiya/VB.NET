Module module1
    Sub main()
        Dim no1, no2, Addition As Integer

        Console.Write("Enter number 1:")
        no1 = Convert.ToInt32(Console.ReadLine())

        Console.Write("Enter Number 2:")
        no2 = Convert.ToInt32(Console.ReadLine())

        Addition = no1 + no2

        Console.WriteLine("Addition of " & no1 & "and" & no2 & "is:" & Addition)
        Console.ReadKey()

    End Sub
End Module