using System;

class UtilityService
{
   
    public int Number1 { get; set; }
    public int Number2 { get; set; }
    public int Result { get; set; }

    // Additional properties for demonstration
    public string OperationName { get; set; }
    public DateTime LastCalculationTime { get; set; }

    // Constructor
    public UtilityService()
    {
        // Initialize with default values
        Number1 = 0;
        Number2 = 0;
        Result = 0;
        OperationName = "None";
        Console.WriteLine("UtilityService initialized with default values");
    }

    // Method: Perform Addition
    public void Addition()
    {
        Result = Number1 + Number2;
        OperationName = "Addition";
        LastCalculationTime = DateTime.Now;
        Console.WriteLine($"Operation: {OperationName}");
        Console.WriteLine($"Calculation: {Number1} + {Number2} = {Result}");
    }

    // Method: Perform Subtraction
    public void Subtraction()
    {
        Result = Number1 - Number2;
        OperationName = "Subtraction";
        LastCalculationTime = DateTime.Now;
        Console.WriteLine($"Operation: {OperationName}");
        Console.WriteLine($"Calculation: {Number1} - {Number2} = {Result}");
    }

    // Method: Perform Multiplication
    public void Multiplication()
    {
        Result = Number1 * Number2;
        OperationName = "Multiplication";
        LastCalculationTime = DateTime.Now;
        Console.WriteLine($"Operation: {OperationName}");
        Console.WriteLine($"Calculation: {Number1} × {Number2} = {Result}");
    }

    // Method: Perform Division
    public void Division()
    {
        if (Number2 == 0)
        {
            Console.WriteLine("Error: Cannot divide by zero!");
            Result = 0;
            return;
        }

        Result = Number1 / Number2;
        OperationName = "Division";
        LastCalculationTime = DateTime.Now;
        Console.WriteLine($"Operation: {OperationName}");
        Console.WriteLine($"Calculation: {Number1} ÷ {Number2} = {Result}");
    }

    // Method: Display all stored information
    public void DisplayServiceState()
    {
        Console.WriteLine("\n=== Utility Service Current State ===");
        Console.WriteLine($"Number1: {Number1}");
        Console.WriteLine($"Number2: {Number2}");
        Console.WriteLine($"Result: {Result}");
        Console.WriteLine($"Last Operation: {OperationName}");
        Console.WriteLine($"Last Calculation Time: {LastCalculationTime}");
    }

    // Method: Reset all values
    public void Reset()
    {
        Number1 = 0;
        Number2 = 0;
        Result = 0;
        OperationName = "None";
        Console.WriteLine("Utility Service has been reset to default values");
    }
}