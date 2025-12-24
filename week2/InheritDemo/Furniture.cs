using System;

public abstract class Furniture
{
    
    protected int num;
    protected string color = string.Empty;
    protected int width;
    protected int height;
    public abstract void Accept();
    public abstract void Display();

    public virtual void MyMethod()
    {
        Console.WriteLine("My method");
    }
}