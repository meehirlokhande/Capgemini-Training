using System;

class PayrollCalculator
{
    public void swap(int num1,int num2)
    {
        int temp = num1;
        num1 = num2;
        num2 = temp;

        Console.WriteLine($"Inside Swap: num1 = {num1} and num2 = {num2}");
    }
}