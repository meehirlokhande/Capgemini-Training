using System;
class Employee
{
    public int EmployeeId = 0;
    public string EmployeeName = string.Empty;
    public int EmployeeSalary = 0;

    public Employee()
    {
        
    }

    public Employee(int Eid,string Ename,int  Esalary)
    {
        this.EmployeeId = Eid;
        this.EmployeeName = Ename;
        this.EmployeeSalary = Esalary;
    }

    public override string ToString()
    {
        return $"EmployeeID: {EmployeeId}, Name: {EmployeeName}, Salary: {EmployeeSalary}";
    }

    
}