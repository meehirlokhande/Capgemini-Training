// 12) program to read student num, name, mark of six subject in property and 
// calculate total and average and print result and division */
// program that reads a student’s exam score from the user and determines their grade based on the following grading scale:
// •	Score ≥ 90 : Grade A
// •	80 ≥ Score < 90 : Grade B
// •	70 ≥ Score < 80 : Grade C
// •	60 ≥ Score < 70 : Grade D
// •	Score < 60 : Grade F

using System;

class Student
{
    private int _studentId=0;
    private string? _studentName=string.Empty; 

    private int _Math=0;
    private int _English=0;
    private int _Science=0;
    private int _Biology=0;
    private int _Hindi=0;


    public int studentId
    {
        get
        {
            return _studentId;
        }
        set
        {
            _studentId = value;
        }
    }

    public string studentName
    {
        get
        {
            return _studentName;
        }
        set
        {
            _studentName = value;
        }
    }
    public int Math
    {
        get
        {
            return _Math;
        }
        set
        {
            _Math = value;
        }
    }

    public int Science
    {
        get
        {
            return _Science;
        }
        set
        {
            _Science = value;
        }
    }
    public int English
    {
        get
        {
            return _English;
        }
        set
        {
            _English = value;
        }
    }
    public int Hindi
    {
        get
        {
            return _Hindi;
        }
        set
        {
            _Hindi = value;
        }
    }
    public int Biology
    {
        get
        {
            return _Biology;
        }
        set
        {
            _Biology = value;
        }
    }

    public void FetchStudentDetails()
    {
        Console.WriteLine("Enter the student Details: ");
        Console.WriteLine("Enter the studentId: ");
        studentId = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Enter Studemt Name: ");
        studentName = Console.ReadLine();
        Console.WriteLine("Enter the Marks of Math:");
        Math = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Enter the Marks of Science:");
        Science = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Enter the Marks of English:");
        English = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Enter the Marks of Hindi:");
        Hindi = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Enter the Marks of Biology:");
        Biology = Convert.ToInt32(Console.ReadLine());

    }

}