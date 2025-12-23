// 1)Sample C# program to print a welcome message
// 2)Write C# program to read a number user and display it */
// 3)Write C# program to read a floating point number from user 
// 4)Write C# program to read a string from user and display 
// it on the screen 
// 5)Write C# program to perform all arithmetic operations*/
// 6)Write C# program to find the area of circle */
// 7) program to find whether the given number is Even or Odd */
// 8)program to find the greatest of 2 numbers */
// 9) program to find whether a given number is positive , negative or zero*/
// 10 program to find the greatest of three numbers using nested if*/
// 11) program to find the greatest of 3 numbers

using System;

class Program
{
    public void Ques1()
    {
        Console.WriteLine("HelloWorld");
    }

    public void Ques2()
    {
        int input = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("The Input Read is:");
        Console.WriteLine(input);
    }

    public void Ques3()
    {
        float num = 0.0f;
        num = Convert.ToSingle(Console.ReadLine());
        Console.Write("Float Number is:");
        Console.WriteLine(num);
    }

    public void Ques4()
    {
        string? str=  Console.ReadLine();
        Console.WriteLine(str);
    }

    public void Ques5()
    {
        int num1;
        int num2;
        Console.WriteLine("Choose a first number:");
        num1 = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Choose second number: ");
        num2 = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Operations:");
        Console.WriteLine($"Addition of {num1} and {num2}: {num1+num2}");
        Console.WriteLine($"Substraction of {num1} and {num2}: {num1-num2}");
        Console.WriteLine($"Division of {num1} and {num2}: {num1/num2}");
        Console.WriteLine($"Multiplication of {num1} and {num2}: {num1*num2}");
        
    }

    public void Ques6()
    {
        Console.WriteLine("Enter the radius of circle to find area: ");
        int radius = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine($"Area of circle of radius {radius} is {3.14*radius*radius}");
    }
    
    public void Ques7()
    {
        int num;
        Console.WriteLine("Enter the number to find of odd or even:");
        num = Convert.ToInt32(Console.ReadLine());

        if (num % 2 == 0)
        {
            Console.WriteLine($"The number {num} is even");
        }
        else
        {
            Console.WriteLine($"The number {num} is odd");
        }
    }
    
    public void Ques8()
    {
        int num1;
        int num2;
        Console.WriteLine("Enter first number ");
        num1 = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Enter second number ");
        num2 = Convert.ToInt32(Console.ReadLine());

        if (num1 > num2)
        {
            Console.WriteLine($"{num1} is greater than {num2}");
        }
        else
        {
            Console.WriteLine($"{num2} is greater than {num1}");
        }
    }

    public void Ques9(){

        int num;
        Console.WriteLine("Enter first number ");
        num = Convert.ToInt32(Console.ReadLine());

        if(num < 0)
        {
            Console.Write($"{num} is less than zero");

        }else if(num > 0)
        {
            Console.WriteLine($"{num} is greater than zero");
        }
        else
        {
            Console.WriteLine($"{num} is zero");
        }
    }

    public void Ques10()
    {
        int num1;
        int num2;
        int num3;

        Console.WriteLine("Enter First number:");
        num1 = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Enter second number:");
        num2 = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Enter third number:");
        num3 = Convert.ToInt32(Console.ReadLine());

        if(num1 > num2)
        {
            if(num3 > num1)
            {
                Console.WriteLine($"{num3} is greater than {num1} and {num2}");
            }
        }

    }

    public void Ques11()
    {
        int num1;
        int num2;
        int num3;

        Console.WriteLine("Enter First number:");
        num1 = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Enter second number:");
        num2 = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Enter third number:");
        num3 = Convert.ToInt32(Console.ReadLine());

        if (num1 > num2)
        {
            if (num3 > num1)
            {
                Console.WriteLine($"{num3} is greater than {num1} and {num2}");
            }
        }
    }
    public static void Main(string[] args)
    {
            Program obj = new Program();
            
            obj.Ques1();
            obj.Ques2();
            obj.Ques3();
            obj.Ques4();
            obj.Ques5();
            obj.Ques6();
            obj.Ques7();
            obj.Ques8();
            obj.Ques9();
            obj.Ques10();
            obj.Ques11();
            
    }
}