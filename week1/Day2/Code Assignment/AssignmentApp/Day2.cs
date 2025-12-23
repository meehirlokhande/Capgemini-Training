// 17)Write C#  program to print numbers from 1 to n(user input)  using while loop */

// 18) Write C#  program to print even numbers from 1 to n(user input) 

// 19)Write C#  program to find the sum  of numbers from 1 to n (user input)using while loop */

// 20) Write C#  program to print multiplication table of  given number */

// 21) Write C#  program to calculate the power of a given number */

// 22)Write C#  program to generate fibbonacci series(0 1 1 2 3 5 8 13 21 34 55...) upto n(user input)*/

// 23)Write C#  program to find whether the given number is Armstrong or not

// 24)program to print armstrong numbers from n1 to n2

// 25) program to check whether the number is prime or  not 


// 12) program to read student num, name, mark of six subject and 
// calculate total and average and print result and division */

// 13)/*program to read eno,ename,basic salary and calculate  
// pf,hra,da,net salary and gross salary and print eno,ename,basic 
// salary,
// gross salary and net salary*/

// pf= 12% of basic salary.
// hra=20% of basic salary.
// da= 15% of basic salary.
// gross salary=pf+hra+da+basic salary;
// net salary = gross salary - pf;

// 29)
// C# Program to Print Odd Numbers in a Given Range
// This is a C# Program to generate odd numbers within a range.

// Problem Description
// This C# Program Generates Odd Numbers within a Range.

// Problem Solution
// Here Enumerable.Range generates a collection of odd numbers of a specified range.
// Runtime Test Cases

// 21
// 23
// 25
// 27
// 29
// 31
// 33
// 35
// 37
// 39


// =======================================================================
// 30)
// C# Program to Find the Sum of All the Multiples of 3 and 5
// This is a C# Program to print the sum of all the multiples of 3 and 5.

// Problem Description
// This C# Program Prints the Sum of all the Multiples of 3 and 5.

// Problem Solution
// Here the multiples of 3 and 5 are found and the sum of all the multiples are calculated and are displayed.

// Runtime Test Cases

// 3  5  6  9  10  12  15  18  20  21  24  25  27  30  33  35  36  
// 39  40  42  45  48 50  51  54  55  57  60  63  65  66  69  70  72  
// 75  78  80  81  84  85  87  90  93  95  96  99
// The Sum of all the Multiples of 3 or 5 Below 100 : 2318

// 26)program to print numbers from 1 to 5(R to L)

//      1
//     12
//    123
//   1234
//  12345

// 27)
// program to print the output as following 

//      *
//     **
//    *
//   **
//  ***

// */

// 28)
// program to read student details (no, name, marks)using do
//     while loop by accepting details till user enter y as an 
// input */


using System;

class Day2
{
    public void Ques17()
    {
        int n;
        n = Convert.ToInt32(Console.ReadLine());
        for(int i = 1; i <= n; i++)
        {
            Console.WriteLine($"The number is {i}");
        }
    }

    public void Ques18()
    {
        int n;
        n = Convert.ToInt32(Console.ReadLine());
        for (int i = 1; i <= n; i++)
        {
            if(i%2==0){
                Console.WriteLine($"The number is {i}");
            }
        }
    }

    public void Ques19()
    {
        int n;
        n = Convert.ToInt32(Console.ReadLine());
        int sum=0;

        for (int i = 1; i <= n; i++)
        {
            sum += i;
        }
        Console.WriteLine($"The number is {sum}");
    }

    public void Ques20()
    {
        int n;
        n = Convert.ToInt32(Console.ReadLine());
        for (int i = 1; i <= 10; i++)
        {
            Console.WriteLine($"The number is {n}*{i} = {n*i}");
        }
    }

    public void Ques21()
    {
        int n;
        n = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine($"The power of the number {n} is: {Math.Pow(n,n)}");
    }
    
    public void Ques22()
    {
        int a=0;
        int b =1;
        Console.Write(a);
        Console.Write(b);
        int n;
        n  = Convert.ToInt32(Console.ReadLine());
        for(int i = 2; i <= n; i++)
        {
            int c = a+b;
            Console.WriteLine(c);
            a = b;
            b = c;
        }
    }
   
   public void Ques23()
    {
        
        int n = Convert.ToInt32(Console.ReadLine());
        string temp = Convert.ToString(n);
        int numLength = temp.Length;
        int sum=0;
        while (n > 0)
        {
            int digit = n%10;
            n = n/10;
            sum += Convert.ToInt32(Math.Pow(digit,numLength));
        }
        if(sum == n)
        {
            Console.WriteLine($"{n} is armstrong number");
        }
        else
        {
            Console.WriteLine($"{n} is not a armstrong number");
        }

    }
    
    public bool isArmstrong(int num)
    {
        int sum = 0;
        string temp = Convert.ToString(num);
        int numLength = temp.Length;
        while (num > 0)
        {
            int digit = num % 10;
            num = num / 10;
            sum += Convert.ToInt32(Math.Pow(digit, numLength));
        }
        if (sum == num)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    public void Ques24()
    {
        int n1 = Convert.ToInt32(Console.ReadLine());
        int n2 = Convert.ToInt32(Console.ReadLine());
        if (isArmstrong(n1))
        {
            Console.WriteLine($"{n1} is armstrong number");
        }
        else
        {
            Console.WriteLine($"{n1} is not a armstrong number");
        }
        if (isArmstrong(n2))
        {
            Console.WriteLine($"{n2} is armstrong number");
        }
        else
        {
            Console.WriteLine($"{n2} is not a armstrong number");
        }

    }
    
    public void Ques25()
    {
        int num = Convert.ToInt32(Console.ReadLine());
        bool check = false;
        for(int i = 2; i < num; i++)
        {
            if (num % i == 0)
            {
                Console.WriteLine($"{num} is not a prime number");
                check = true;
            }
        }
        if (!check)
        {
            Console.WriteLine($"{num} is prime number");
        }

    }
    
    public void Ques12()
    {
        int n=6;
        int[] arr = new Int32[n];
        int sum = 0;
        for(int i = 0; i < n; i++)
        {
            arr[i] = Convert.ToInt32(Console.ReadLine());
            sum += arr[i];
        }
        Console.WriteLine($"Average Marks of the class is {sum/n}");
        Console.WriteLine($"Total Marks of the class is {sum}");
    }


    public void Ques13()
    {
        int eno;
        string? ename;
        double basicSalary;

        Console.WriteLine("Enter Employee number:");
        eno = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Enter Employee name:");
        ename = Console.ReadLine();
        Console.WriteLine("Enter Employee number:");
        basicSalary = Convert.ToDouble(Console.ReadLine());
        int pf = Convert.ToInt32(12 / 100 * basicSalary);
        int hra = Convert.ToInt32(20 / 100 * basicSalary);
        int da = Convert.ToInt32(15 / 100 * basicSalary);
        Console.WriteLine($"The pf is {pf}");
        Console.WriteLine($"The hra is {hra} ");
        Console.WriteLine($"The da is {da}");
        Console.WriteLine($"The gross salary is {pf + hra + da + basicSalary} ");
        Console.WriteLine($"The net salary is {pf + hra + da + basicSalary - pf}");
    }

    public void Ques29()
    {
        int RangeS;
        int RangeE;
        Console.WriteLine("Enter the start of range: ");
        RangeS = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Enter the End of range: ");
        RangeE = Convert.ToInt32(Console.ReadLine());

        for(int i = RangeS; i <= RangeE; i++)
        {
            if (i % 2 != 0)
            {
                Console.WriteLine(i);
            }
        }

    }
   
    public void Ques30()
    {
        int sum=0;
        for(int i = 1; i <= 100; i++)
        {
            if(i%3==0 && i % 5 == 0)
            {
                sum += i;
            }
        }
        Console.WriteLine($"The sum of all the multiples of 3 and 5 with range 100 is {sum}");
    }
    
    public void Ques26()
    {
        for(int i = 1; i <= 5; i++)
        {
            int space = 5-i;
            while(space>0)
            {
                Console.Write(" ");
                space--;
            }
            for(int j = 1; j <= i; j++)
            {
                Console.Write(j);
            }
            Console.WriteLine("");

        }
        
    }
    
    public void Ques28()
    {
        char choice;
        do
        {
            int studentNo;
            string? studentName;
            double Studentmarks;

            Console.WriteLine("Enter student number:");
            studentNo = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter Student Name:");
            studentName = Console.ReadLine();

            Console.WriteLine("Enter the student Marks:");
            Studentmarks = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Student Details are: ");
            Console.WriteLine($"Student Name is: {studentName} ");
            Console.WriteLine($"Student Number is: {studentNo} ");
            Console.WriteLine($"Student Marks is: {Studentmarks} ");

            Console.WriteLine("Do you want to continue? ");
            choice = Convert.ToChar(Console.ReadLine()?? "n");
        }while(choice!='y' || choice!='Y');
    }
    public static void Main(string[] args)
    {
        Day2 obj = new Day2();

        obj.Ques17();
        obj.Ques18();
        obj.Ques19();
        obj.Ques20();
        obj.Ques21();
        obj.Ques22();
        obj.Ques23();
        obj.Ques24();
        obj.Ques25();
        obj.Ques12();
        obj.Ques13();
        obj.Ques29();
        obj.Ques30();
        obj.Ques26();
        obj.Ques28();
        

    }
}