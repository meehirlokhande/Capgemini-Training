using System;



class Employee
{
    //Using private access modifier i am unable access these variables in other files
    public int _EmpId=0;
    private string? _EmpName = string.Empty;

    private string? _EmpDepartment = string.Empty;

    private double _EmpSalary = 0.0f;

    private bool _EmpStatus = true;


    //Getter Setter method for Employee Id
    public int EmpId
    {
        get
        {
            return _EmpId;
        }
        set
        {
            _EmpId = value;
        }
    }

    public string EmpName
    {
        get
        {
            return _EmpName;
        }
        set
        {
            _EmpName = value;
        }
    }
    public string EmpDepartment
    {
        get
        {
            return _EmpDepartment;
        }
        set
        {
            _EmpDepartment = value;
        }
    }
    public double EmpSalary
    {
        get
        {
            return _EmpSalary;
        }
        set
        {
            _EmpSalary = value;
        }
    }
    public bool EmpStatus
    {
        get
        {
            return _EmpStatus;
        }
        set
        {
            _EmpStatus = value;
        }
    }

    public void AcceptDetails()
    {
        Console.WriteLine("Enter Employee Details ");
        Console.WriteLine("Enter Employee Id ");
        EmpId = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Enter Employee Name ");
        EmpName = Console.ReadLine();
        Console.WriteLine("Enter Employee Department ");
        EmpDepartment = Console.ReadLine();
        Console.WriteLine("Enter Employee Salary ");
        EmpSalary = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Enter Employee status ");
        EmpStatus = Convert.ToBoolean(Console.ReadLine());
    }

    public void DisplayDetails()
    {
        Console.WriteLine($"Employee Id: {EmpId}");
        Console.WriteLine($"Employee Name: {EmpName}");
        Console.WriteLine($"Employee Department: {EmpDepartment}");
        Console.WriteLine($"Employee Salary: {EmpSalary}");
        Console.WriteLine($"Employee Status: {EmpStatus}");
    }

}