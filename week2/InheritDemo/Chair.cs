using System;

class Chair : Furniture
{
    public override void Accept()
    {
        Console.WriteLine("Enter the no. of chair: ");
        num = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Enter the Color of chair:");
        color = Console.ReadLine();
        Console.WriteLine("Enter the width of chair: ");
        width = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Enter the height of chair: ");
        height = Convert.ToInt32(Console.ReadLine());
    }

    public override void Display()
    {
        Console.WriteLine($"Number of Chairs: {num}");
        Console.WriteLine($"Color of Chairs: {color}");
        Console.WriteLine($"Width of Chairs: {width}");
        Console.WriteLine($"Height of Chairs: {height}");
    }
}