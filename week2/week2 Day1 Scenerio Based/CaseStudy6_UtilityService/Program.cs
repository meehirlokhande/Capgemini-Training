using System;

class Program
{
    public static void Main(string[] args)
    {
        UtilityService obj = new UtilityService();

        obj.Number1 = 100;
        obj.Number2 = 50;

        Console.WriteLine($"Number1 set to: {obj.Number1}");
        Console.WriteLine($"Number2 set to: {obj.Number2}");

        Console.WriteLine("Performing Calculations:");

        obj.Addition();
        Console.WriteLine($"Addition Result: {obj.Result}");

        obj.Subtraction();
        Console.WriteLine($"Subtraction Result: {obj.Result}");
        

        // Multiplication
        obj.Multiplication();
        Console.WriteLine($"Multiplication Result: {obj.Result}");
        

        // Division
        obj.Division();
        Console.WriteLine($"Division Result: {obj.Result}");


        Console.WriteLine("--- Reusing Stored Values ---");
        obj.Number1 = 200;
        obj.Number2 = 25;
        Console.WriteLine($"Updated: Number1 = {obj.Number1}, Number2 = {obj.Number2}");

        obj.Addition();
        Console.WriteLine($"New Addition Result: {obj.Result}");


        // Display all stored values
        Console.WriteLine("--- Current State of Utility Service ---");
        Console.WriteLine($"Number1: {obj.Number1}");
        Console.WriteLine($"Number2: {obj.Number2}");
        Console.WriteLine($"Last Result: {obj.Result}");

    }
}