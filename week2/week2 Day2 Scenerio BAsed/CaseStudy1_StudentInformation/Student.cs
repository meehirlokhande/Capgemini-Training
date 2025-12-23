using System;

class Student
{
    public string Name = string.Empty;
    public int Age=0;

    public string Grade=string.Empty;

    public Student()
    {
        Name = "Hellen Dose";
        Age = 21;
        Grade = "A";
    }

    public Student(string name,int age,string grade)
    {
        this.Name = name;
        this.Age = age;
        this.Grade = grade;
    }

    public void display()
    {
        Console.WriteLine($"Name: {Name}");
        Console.WriteLine($"Age: {Age}");
        Console.WriteLine($"Grade: {Grade}");

    }
}