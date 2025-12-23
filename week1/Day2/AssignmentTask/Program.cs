// Task:
// Write a C# program that determines if a given year is a leap year.
// The program should prompt the user to enter a year, use control statements to determine if the year is a leap year, and print whether the year is a leap year or not.


using System;



class Program
{

    // Question 1: Leap Year

    // public static void Main(string[] args)
    // {
    //     int year;
    //     Console.WriteLine("Enter the year: ");
    //     year = Convert.ToInt32(Console.ReadLine());

    //     if (year % 4 == 0)
    //     {
    //         Console.WriteLine($"{year} is a leap year");
    //     }
    //     else if (year % 100 == 0 && year % 400 == 0)
    //     {
    //         Console.WriteLine($"{year} is a leap year");
    //     }
    //     else
    //     {
    //         Console.WriteLine($"{year} is not a leap year");
    //     }
    // }

    //--------------------------------------------------------------------------------------------
    // Task 2 Temperature Conversion from Celcius to Farenhiet


    // public static void Main(string[] args)
    // {
    //     float tempInC = 0.0f;
    //     float tempInF = 0.0f;
    //     Console.WriteLine("Enter temperarure in Celcius:");
    //     tempInC = Convert.ToSingle(Console.ReadLine());

    //     tempInF = Convert.ToSingle((tempInC*9/5)+32);

    //     Console.WriteLine($"Temperature in Celsius is {tempInC}");
    //     Console.WriteLine($"Temperature in Fahrenheit is {tempInF}");

    // }

//------------------------------------------------------------------------------------------------

//Task 3 Student Exam Score

    // public static void Main(string[] args)
    // {
    //     int score=0;
    //     Console.WriteLine("Enter score of the student:");
    //     score = Convert.ToInt32(Console.ReadLine());

    //     if(score >= 90)
    //     {
    //         Console.WriteLine("Student scored Grade A");
    //     }else if(score < 90 && score >= 80)
    //     {
    //         Console.WriteLine("Grade: B");
    //     }else if(score < 80 && score >= 70)
    //     {
    //         Console.WriteLine("Grade: C");

    //     }else if(score < 70 && score >= 60)
    //     {
    //         Console.WriteLine("Grade D");
    //     }else
    //     {
    //         Console.WriteLine("Grade: F");
    //     }
    // }


    //---------------------------------------------------------------------------------------------------
    // Task 4 : Factorial 

    // public void  Factorial(int n)
    // {
    //     int ans=1;
    //     while (n > 0)
    //     {
    //         ans *= n;
    //         n--;
    //     }
    //     Console.WriteLine($"The factorial of {n} is {ans}");
    // }
    // public static void Main(string[] args)
    // {
    //     Program p = new Program();
    //     int number=0;
    //     char? S_number;
    //     Console.WriteLine("Enter number:");
    //     S_number = Convert.ToChar(Console.ReadLine());
    //     if (S_number != 'q')
    //     {
    //         Console.WriteLine("Invalid Input");
    //     }else{

    //     do
    //     {
    //         number = Convert.ToInt32(S_number);
    //         p.Factorial(number);

    //         Console.WriteLine("Do you want to continue?");
    //         S_number = Convert.ToChar(Console.ReadLine());
    //     }while(S_number!='q');

    //     }
        
    // }

    //-----------------------------------------------------------------------------------------------

    //Task - 5 Sum of first N natural numbers

    // public static void Main(string[] args)
    // {
    //     int N;
    //     Console.WriteLine("Enter the number");
    //     N = Convert.ToInt32(Console.ReadLine());
    //     int sum=0;
    //     for(int i=1;i<=N;i++)
    //     {
    //         sum += i;
    //     }

    //     Console.WriteLine($"Sum of first {N} natural number is {sum}");
    // }


    //-----------------------------------------------------------------------------------------------

    // Task6 First N even numbers

    public static void Main(string[] args)
    {
        int N;
        Console.WriteLine("Enter the number");
        N = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine($"First of {N} even numbers:");
        for(int i = 1; i <= N; i++)
        {
            if (i % 2 == 0)
            {
                Console.WriteLine(i);
            }
        }
    }
}
