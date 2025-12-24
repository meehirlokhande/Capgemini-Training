using System;

class BookShelves : Furniture
{
    public override void Accept()
    {
        Console.WriteLine("Enter the no. of shelves: ");
        num = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Enter the Color of shelves: ");
        color = Console.ReadLine();
        Console.WriteLine("Enter the width of shelves: ");
        width = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Enter the height of shelves: ");
        height = Convert.ToInt32(Console.ReadLine());

    }

    public override void Display()
    {
        Console.WriteLine($"Number of Sheleves: {num}");
        Console.WriteLine($"Color of Sheleves: {color}");
        Console.WriteLine($"Width of Sheleves: {width}");
        Console.WriteLine($"Height of Sheleves: {height}");
    }


}