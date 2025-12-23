using System;

class Calculator
{
    public int Number1 { get; set; }
    public int Number2 { get; set; }

    //Default constructor
    public Calculator()
    {

    }

    public Calculator(int number1, int number2)
    {
        this.Number1 = number1;
        this.Number2 = number2;
    }

    public int add(int number1, int number2)
    {
        return number1 + number2;
    }

    public void substract()
    {
        Console.WriteLine($"The subtraction of {Number1} and {Number2} is {Number1 - Number2}");
    }

    public int Multiply(int number1, int number2)
    {
        return number1 * number2;
    }

    public void Divide()
    {
        Console.WriteLine($"The divison of numbers {Number1} and {Number2} is {Number1 / Number2}");
    }

}