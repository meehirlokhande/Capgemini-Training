using System;

class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("=== Calculator Testing Application ===\n");

        
        Console.Write("Enter first number: ");
        int num1 = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter second number: ");
        int num2 = Convert.ToInt32(Console.ReadLine());

    
        ConsoleApp calculator2 = new ConsoleApp();

      
        int result;
        int num3;
        int num4;

        // Call calculation method
        calculator2.Addition(num1, num2, out result, out num3, out num4);

        // Display final output
        Console.WriteLine($"Results: ");
        Console.WriteLine($"Number 1: {num3}");
        Console.WriteLine($"Number 2: {num4}");
        Console.WriteLine($"Total: {result}");
    }
}