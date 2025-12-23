using System;

class Car
{
    public string Make;

    public string Model;

    public int Year;


    public Car(string make, string model, int year)
    {
        this.Make = make;
        this.Model = model;
        this.Year = year;
    }

    public void DisplayDetails()
    {
        Console.WriteLine($"Make: {Make}");
        Console.WriteLine($"Model: {Model}");
        Console.WriteLine($"Year: {Year}");
    }

    public void DisplayAge()
    {
        Console.WriteLine($"Car Age: {2024 - Year} years");
    }

}