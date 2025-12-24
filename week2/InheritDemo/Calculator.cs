using System;
class Calculator
{
    // Method 1: Add two integers
    public int Add(int num1, int num2)
    {
        return num1 + num2;
    }

    // Method 2: Add three integers
    public int Add(int num1, int num2, int num3)
    {
        return num1 + num2 + num3;
    }

    // Method 3: Add two doubles
    public double Add(double num1, double num2)
    {
        return num1 + num2;
    }

    // Method 4: Add array of integers (params)
    public int Add(params int[] numbers)
    {
        int sum = 0;
        foreach (int num in numbers)
        {
            sum += num;
        }
        return sum;
    }

    // Method 5: Add two strings (concatenation)
    public string Add(string str1, string str2)
    {
        return str1 + str2;
    }
}