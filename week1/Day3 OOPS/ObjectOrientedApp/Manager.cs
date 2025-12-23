using System;

class Manager
{
    private int _ManagerId = 0;
    private string? _ManagerName = string.Empty;
    private double _ManagerBasicSalary = 0.0f;

    private double pf =0;
    private double hra=0;
    private double da=0;

    private double grossSalary = 0;
    private double netSalary = 0;
    

    
    public int ManagerId
    {
        get
        {
            return _ManagerId;
        }
        set
        {
            _ManagerId = value;
        }
    }
    public string ManagerName
    {
        get
        {
            return _ManagerName;
        }
        set
        {
            _ManagerName = value;
        }
    }
    public double ManagerBasicSalary
    {
        get
        {
            return _ManagerBasicSalary;
        }
        set
        {
            _ManagerBasicSalary = value;
        }
    }

    public void CalculateDetails()
    {
        pf = ManagerBasicSalary*(0.12);
        hra = ManagerBasicSalary*(0.2);
        da = ManagerBasicSalary*(0.15);
        grossSalary = pf+hra+da+ManagerBasicSalary;
        netSalary = grossSalary-pf;
    }
    public void DisplayManagerDetails()
    {
        Console.WriteLine("Manager's Salary Details: ");

        Console.WriteLine($"Manager's Id: {ManagerId}");
        Console.WriteLine($"Manager's Name: {ManagerName}");
        Console.WriteLine($"Manager's BasicSalary: {ManagerBasicSalary}");
        Console.WriteLine($"Manager's Manager's pf: {pf}");
        Console.WriteLine($"Manager's Manager's hra: {hra}");
        Console.WriteLine($"Manager's Manager's da: {da}");
        Console.WriteLine($"Manager's Manager's grossSalary: {grossSalary}");
        Console.WriteLine($"Manager's Manager's netSalary: {netSalary}");
    }

}

