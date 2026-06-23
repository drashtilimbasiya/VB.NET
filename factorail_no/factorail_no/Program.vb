Module Module1
    Sub main()
        Console.Write("Enter a number:")
        Dim num As Integer = Convert.ToInt32(Console.ReadLine())
        Dim fact As Integer = 1
        For i As Integer = 1 To num
            fact = fact * i
        Next
        Console.WriteLine("Factorial of " & num & " is: " & fact)
        Console.ReadLine()
    End Sub
End Module