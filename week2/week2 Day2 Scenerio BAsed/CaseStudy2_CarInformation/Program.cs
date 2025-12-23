using System;


class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Enter Car Details: ");
        Console.WriteLine("Enter Make: ");
        string? Make = Console.ReadLine();
        Console.WriteLine("Enter Model: ");
        string? Model = Console.ReadLine();
        Console.WriteLine("Enter Year: ");
        int Year = Convert.ToInt32(Console.ReadLine());

        Car obj = new Car(Make,Model,Year);
        
        
        obj.DisplayDetails();
        obj.DisplayAge();



    }
}