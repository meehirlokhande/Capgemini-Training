using System;

class ExamCalculator
{
    public void Addition(int n1, int n2, out int result, out int n3, out int n4)
    {
        
        Console.WriteLine($"Received: Subject1 = {n1}, Subject2 = {n2}");

        // Calculate total marks
        result = n1 + n2;
        Console.WriteLine($"Total calculated: {result}");
    
        n3 = n1;  
        n4 = n2;  

    }
}