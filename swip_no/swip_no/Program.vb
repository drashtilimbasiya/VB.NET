Module Module1

    Sub Main()

        Dim num1 As Integer
        Dim num2 As Integer

        Console.Write("Enter First Number: ")
        num1 = Convert.ToInt32(Console.ReadLine())

        Console.Write("Enter Second Number: ")
        num2 = Convert.ToInt32(Console.ReadLine())

        Console.WriteLine("Before Swapping:")
        Console.WriteLine("First Number = " & num1)



        Console.WriteLine("Second Number = " & num2)

        'Calling Sub Procedure
        Swap(num1, num2)

        Console.WriteLine("After Swapping:")
        Console.WriteLine("First Number = " & num1)
        Console.WriteLine("Second Number = " & num2)

        Console.ReadLine()

    End Sub


    Sub Swap(ByRef a As Integer, ByRef b As Integer)

        Dim temp As Integer
        temp = a
        a = b
        b = temp

    End Sub

End Module
