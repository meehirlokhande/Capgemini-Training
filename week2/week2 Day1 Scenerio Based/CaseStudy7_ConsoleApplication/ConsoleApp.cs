using System;

class ConsoleApp
{
    public int Number1 { get; set; }
    public int Number2 { get; set; }

    // Addition method with out parameters
    public void Addition(int n1, int n2, out int result, out int n3, out int n4)
    {
        result = n1 + n2;
        n3 = n1;
        n4 = n2;
    }
}