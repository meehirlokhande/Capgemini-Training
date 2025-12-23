using System;


class Program
{
    public static void Main()
    {
        Calculator calculator1 = new Calculator();
        calculator1.Number1 = 50;
        calculator1.Number2 = 30;

        int number1 = 0;
        Console.WriteLine("Enter first number:");
        number1 = Convert.ToInt32(Console.ReadLine());

        int number2 = 0;
        Console.WriteLine("Enter second number:");
        number2 = Convert.ToInt32(Console.ReadLine());


        Calculator calculator2 = new Calculator(number1,number2);

        //Addition
        int Sum = calculator2.add(number1,number2);
        Console.WriteLine($"Sum of the numbers {number1} and {number2} is {Sum}");

        //Substraction
        calculator1.substract();

        //Multiplication
        int Multiplication = calculator2.Multiply(number1,number2);
        Console.WriteLine($"The multiplication of {number1} and {number2} is {Multiplication}");

        //Division
        calculator1.Divide();

    }
}