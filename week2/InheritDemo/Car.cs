using System;

class Car:Vehical // Create a child class Car from base class Vehical
{
    public Car(double distance,double hour,double fuel) : base(distance, hour, fuel)
    {
        
    }

    public new void Average()
    {
        double Average = 0.0;
        Average = distance/fuel;
        Console.WriteLine($"Car Average: {Average}");
    }

    public override void Speed()
    {
        double Speed = 0.0;
        Speed = distance/hour;
        Console.WriteLine($"Car Speed : {Speed}");
    }
    
}