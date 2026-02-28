Imports System

Module Program
    Sub Main(args As String())
        Console.Write("Enter your name: ")
        Dim name As String = Console.ReadLine()
        If String.IsNullOrWhiteSpace(name) Then
            Console.WriteLine("You didn't enter a name.")
        Else
            Console.WriteLine("Hello, " & name & "!")
        End If
    End Sub
End Module
