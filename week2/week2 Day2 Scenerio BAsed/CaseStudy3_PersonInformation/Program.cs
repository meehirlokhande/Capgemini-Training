using System;
using System.ComponentModel;

class Program
{
    public static void Main(string[] args)
    {
        
        Console.WriteLine("Enter Person's Information: ");
        Console.WriteLine("Enter Name: ");
        string name = Console.ReadLine();
        Console.WriteLine("Enter Age: ");
        int age = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Enter Address: ");
        string address = Console.ReadLine();
        Person obj = new Person(name,age,address);
        obj.display();

    }
}