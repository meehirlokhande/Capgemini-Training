using System;
using System.ComponentModel;

class Program
{
    public static void Main(string[] args)
    {
        string input = string.Empty;
        int choice = 0;

        Console.WriteLine("Enter a string:");
        input = Console.ReadLine();
        Console.WriteLine("Choose conversion type:");
        Console.WriteLine("1 - Uppercase");
        Console.WriteLine("2 - Lowercase");
        Console.WriteLine("3 - Title Case");
        choice = Convert.ToInt32(Console.ReadLine());

        StringConverter obj = new StringConverter();
        string result = string.Empty;
        switch (choice)
        {
            case 1:
                result = obj.ConvertString(input);
                Console.WriteLine(result);
                break;
            case 2:
                result = obj.ConvertString(input, false);
                Console.WriteLine(result);
                break;
            case 3:
                result = obj.ConvertString(input, 0);
                Console.WriteLine(result);
                break;
            default:
                Console.WriteLine("Invalid Input");
                break;

        }
    }
}