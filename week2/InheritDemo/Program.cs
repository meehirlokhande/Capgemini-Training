using System;

class Program
{

    public int Add(params int[] arr)
    {
        int sum = 0;
        for (int i = 0; i < arr.Length; i++)
        {
            sum += arr[i];
        }
        return sum;
    }

    public static void Main(string[] args)
    {
        Employee employee = new Employee
        {
            EmployeeId = 101,
            EmployeeName = "Meehir",
            EmployeeSalary = 34567889,

        };

        System.Console.WriteLine(employee);

        Program p = new Program();
        int[] arr = [12, 12, 1, 2, 12, 33, 3, 3, 3, 3];
        Console.WriteLine(p.Add(arr));


        Calculator calc = new Calculator();

        // Different Add methods - same name, different parameters
        Console.WriteLine("Add(10, 5): " + calc.Add(10, 5));
        Console.WriteLine("Add(10, 5, 3): " + calc.Add(10, 5, 3));
        Console.WriteLine("Add(10.5, 5.3): " + calc.Add(10.5, 5.3));
        Console.WriteLine("Add(1,2,3,4,5): " + calc.Add(1, 2, 3, 4, 5));
        Console.WriteLine(calc.Add("Hello", " World"));

        double distance = 50.00;
        double hour = 3.0;
        double fuel = 10.0;

        Vehical vehical = new Vehical(distance, hour, fuel);

        vehical.Average();
        vehical.Speed();

        Car car = new Car(distance, hour, fuel);
        car.Average();
        car.Speed();

        //Object of abstract class
        // Furniture furniture = new Furniture(); //Cannot Create
        //Reference variable of abstract class
        Furniture furniture;

        BookShelves bookShelves = new BookShelves();
        bookShelves.Accept();
        bookShelves.Display();

        furniture = new Chair();
        Chair chair = new Chair();
        chair.Accept();
        chair.Display();






    }
}