Module Program

    Function GetGrade(Mark)
        If Mark >= 90 Then
            Return "A"

        ElseIf Mark < 90 And Mark >= 80 Then
            Return "B"

        ElseIf Mark < 80 And Mark >= 70 Then
            Return "C"

        ElseIf Mark < 70 And Mark >= 60 Then
            Return "D"

        Else
            Return "F"

        End If

    End Function



    Sub Main(args As String())

        Dim Mark As Integer
        Dim AvgMark As Integer
        Dim Total As Integer = 0
        Dim NumOfMarks As Integer


        Console.WriteLine("How many marks do you want to enter 1-5")
        NumOfMarks = Console.ReadLine()


        For counter As Integer = 1 To NumOfMarks

            Console.WriteLine("Enter a numerical mark")
            Mark = Console.ReadLine()

            Console.WriteLine("That would get you a grade " & GetGrade(Mark))
            Console.WriteLine()

            Total = Total + Mark
        Next

        AvgMark = Total / NumOfMarks
        Console.WriteLine("Your average mark was " & AvgMark)
        Console.WriteLine("That is a grade " & GetGrade(AvgMark))


    End Sub
End Module
