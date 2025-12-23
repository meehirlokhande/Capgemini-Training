using System;

class Assignment
{

    public static void Main(string[] args)
    {
        int N;
        Console.WriteLine("Enter the number");
        N = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine($"First of {N} even numbers:");
        for (int i = 1; i <= N; i++)
        {
            if (i % 2 == 0)
            {
                Console.WriteLine(i);
            }
        }
    }
}