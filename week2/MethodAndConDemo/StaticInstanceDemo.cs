using System;


class StaticInstanceDemo
{
    public int var = 30;

    public static int var2 = 40;

    public void count()
    {
        var++;
    }

    public void display()
    {
        Console.WriteLine(var);
    }
}