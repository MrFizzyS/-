using System;

class TF
{
    static void Main()
    {
        int n;
        bool result;
        n = int.Parse(Console.ReadLine());
        if (n % 2 == 1 && n > 20)
            result = true;
        else
            result = false;
        Console.WriteLine(result);
    }
}