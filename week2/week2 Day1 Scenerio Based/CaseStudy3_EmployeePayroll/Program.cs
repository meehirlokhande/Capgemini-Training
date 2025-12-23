using System;

class Program
{
    public static void Main(string[] args)
    {
        int basicSalary = 50000;
        int bonusAmount = 3000;

        Console.WriteLine($"Before Swapping: \n");
        Console.WriteLine($"Basic Salary: {basicSalary}");
        Console.WriteLine($"Bonus Amount: {bonusAmount}");

        PayrollCalculator payroll = new PayrollCalculator();

        //swap
        payroll.swap(basicSalary,bonusAmount);

        Console.WriteLine($"After SWap:");
        Console.WriteLine($"Basic Salary: {basicSalary}");
        Console.WriteLine($"Bonus Amount: {bonusAmount}");

    }
}