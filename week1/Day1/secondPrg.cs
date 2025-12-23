using System;
using MyRetailLogic;
class AddPrg
{
    static void Main()
    {
        int num1;
        int num2;
        // int numResult;
        RetailLogic rlObj = new RetailLogic();
        

        //Taking input Below
        Console.WriteLine("Enter first Number");
        num1 = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Enter second Number");
        num2 = Convert.ToInt32(Console.ReadLine());

        // numResult = num1+num2;
        int disc = rlObj.CalcDiscount(num1 + num2);


        Console.WriteLine(disc);
    }
}