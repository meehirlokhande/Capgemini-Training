using System;

class Program
{
    public static void Main(string[] args)
    {
        Employee employee = new Employee();
        Manager m1 = new Manager();


        // employee.AcceptDetails();
        employee.EmpId = 2;
        employee.EmpName = "Random Student";
        employee.EmpDepartment = "CSE";
        employee.EmpSalary = 20000000;
        employee.EmpStatus = false;
        // employee.DisplayDetails();


        //Manager's
        m1.ManagerId = 11;
        m1.ManagerName = "Random Manager";
        m1.ManagerBasicSalary = 30000000;
        m1.CalculateDetails();
        m1.DisplayManagerDetails();
        
        
        

    }
}