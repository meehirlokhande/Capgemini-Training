using System;

class Program
{
    public static void Main()
    {


        Calculator calc1 = new Calculator();  // Default constructor
        Console.WriteLine($"Calculator initialized with default values:");
        Console.WriteLine($"Number1 = {calc1.Number1}, Number2 = {calc1.Number2}");

        calc1.Number1 = 1000;
        calc1.Number2 = 200;

        Console.WriteLine($"After setting values: Number1 = {calc1.Number1}, Number2 = {calc1.Number2}");
        calc1.substract();
        Console.WriteLine();

     
        Console.Write("Enter customer's bill amount: ");
        int billAmount = Convert.ToInt32(Console.ReadLine());



        Console.Write("Enter discount amount: ");
        int discount = Convert.ToInt32(Console.ReadLine());

        Calculator calc2 = new Calculator(billAmount, discount);  // Parameterized constructor
        Console.WriteLine($"Bill Amount = {calc2.Number1}, Discount = {calc2.Number2}");

        
        int finalAmount = calc2.add(calc2.Number1, -calc2.Number2);  
        Console.WriteLine($"Final Amount after discount: {finalAmount}");
        Console.WriteLine();


    }
}