using System;

class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Enter marks for Subject1:");
        int Subject1 = Convert.ToInt32(Console.ReadLine());
        
        Console.WriteLine("Enter marks for Subject2:");
        int Subject2 = Convert.ToInt32(Console.ReadLine());

        ExamCalculator obj = new ExamCalculator();

        int totalMarks;
        int returnedSubject1;
        int returnedSubject2;

        obj.Addition(Subject1,Subject2,out totalMarks,out returnedSubject1,out returnedSubject2);

        Console.WriteLine($"Subject1 Marks (returned): {returnedSubject1}");
        Console.WriteLine($"Subject2 Marks (returned): {returnedSubject2}");
        Console.WriteLine($"Total Marks: {totalMarks}");
        Console.WriteLine($"Percentage: {(totalMarks / 2.0):F2}%");
    }
}