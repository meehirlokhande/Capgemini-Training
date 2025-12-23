using System;
using System.ComponentModel;

class Program
{
    public void Add()
    {
        Console.WriteLine("Enter the first number: ");
        int num1 = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Enter the second number: ");
        int num2 = Convert.ToInt32(Console.ReadLine());
        int result = num1+num2;

        Console.WriteLine($"Addition Result of {num1} and {num2}: {result}");
    }

    public void Subtract()
    {
        Console.WriteLine("Enter the First Number: ");
        int num1 = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Enter the Second Number: ");
        int num2 = Convert.ToInt32(Console.ReadLine());

        int result  = num1-num2;
        Console.WriteLine($"Substraction Result: {result}");
    }

    public void MultiPly()
    {
        Console.WriteLine("Enter the First Number: ");
        int num1 = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Enter the Second Number: ");
        int num2 = Convert.ToInt32(Console.ReadLine());

        int result = num1 * num2;
        Console.WriteLine($"Multiplication Result: {result}");
    }

    public void Division()
    {
        Console.WriteLine("Enter the First Number: ");
        int num1 = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Enter the Seconf number: ");
        int num2 = Convert.ToInt32(Console.ReadLine());

        int result = num1/num2;
        Console.WriteLine($"Division Result: {result}");
    }

    public void ForLoop()
    {
        Console.WriteLine("Loop till ? :");
        int choice = Convert.ToInt32(Console.ReadLine());
        for(int i = 1; i <= choice; i++)
        {
            Console.WriteLine($"The number is {i}");
        }
    }

    public void WhileLoop()
    {
        Console.WriteLine("Loop till ? :");
        int choice = Convert.ToInt32(Console.ReadLine());
        int i=1;
        while (i <= choice)
        {
            Console.WriteLine($"The number is {i}");
            i++;
        }
    }

    public void DoWhile()
    {
        Console.WriteLine("Loop till ? :");
        int choice = Convert.ToInt32(Console.ReadLine());
        int i = 1;
        do{
            Console.WriteLine($"The number is {i}");
            i++;
        } while (i <= choice);
    }

    public void ForEach()
    {
        int[] arr = {1,2,3,4,5,6};
        foreach (int  item in arr)
        {
            Console.WriteLine($"The number is {item}");
        }
    }


    public static void Main(string[] args)
    {
        Program obj  = new Program();
        Console.WriteLine("Selection Which Operation to Perform: ");
        Console.WriteLine("1. Addition ");
        Console.WriteLine("2. Substraction ");
        Console.WriteLine("3. Multiplication ");
        Console.WriteLine("4. Division ");
        Console.WriteLine("5. ForLoop ");
        Console.WriteLine("6. WhileLoop ");
        Console.WriteLine("7. DoWhileLoop ");
        Console.WriteLine("8. ForEachLoop ");
        int n = Convert.ToInt32(Console.ReadLine());
        switch (n)
        {
            case 1:
                obj.Add();
                break;
            case 2:
                obj.Subtract();
                break;
            case 3:
                obj.MultiPly();
                break;
            case 4:
                obj.Division();
                break;
            case 5:
                obj.ForLoop();
                break;
            case 6:
                obj.WhileLoop();
                break;
            case 7:
                obj.DoWhile();
                break;
            case 8:
                obj.ForEach();
                break;
            default: Console.WriteLine("Invalid input");
                break;
       
        }

    }
}