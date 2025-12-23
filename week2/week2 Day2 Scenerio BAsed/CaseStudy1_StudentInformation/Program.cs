using System;

class Program
{
    public static void Main(string[] args)
    {
        //Default Constructor
        Student student = new Student();
        Console.WriteLine("Default Student:");
        student.display();

        //Parameterised Constructor
        Console.WriteLine("Enter the details of new student: ");
        Console.WriteLine("Enter student's name: ");
        string? StudentName = Console.ReadLine();

        Console.WriteLine("Enter Age of new student: ");
        int StudentAge = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Enter Grade of new student: ");
        string? StudentGrade = Console.ReadLine();

        Student student1 = new Student(StudentName, StudentAge, StudentGrade);
        Console.WriteLine("New Student:");
        student1.display();
    }
}