using System;

class Progran
{
    public static void Main(string[] args)
    {
        int EmpId1 = 101;
        int EmpId2 = 202;

        Console.WriteLine($"Before Swap: EmpId1 : {EmpId1} and EmpId2: {EmpId2}");

        HrSystem obj = new HrSystem();
         //Swap 
        obj.swap(ref EmpId1,ref EmpId2);

        Console.WriteLine($"After Swap: EmpId1 : {EmpId1} and EmpId2: {EmpId2}");


    }
}