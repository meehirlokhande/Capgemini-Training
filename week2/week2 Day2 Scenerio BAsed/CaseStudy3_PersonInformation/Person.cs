using System;

class Person
{
    private string name = string.Empty;
    private int age = 0;
    private string address = string.Empty;

    public string Name { get; set; }
    public int Age { get; set; }
    public string Address { get; set; }

    public Person(string name, int age, string address)
    {
        this.Name = name;
        this.Age = age;
        this.Address = address;
    }

    public void display()
    {
        Console.WriteLine($"Name: {Name}");
        Console.WriteLine($"Age: {Age}");
        Console.WriteLine($"Address:{Address}");

    }



}
