using System;

class Math
{
    static void Main()
    {
        int n, factorial=1;
        Console.WriteLine("Enter number: ");
        n = int.Parse(Console.ReadLine());

        for (int i = 2; i <= n; i++ )
            factorial = factorial * i;

        Console.WriteLine($"N!: {factorial}");
    }
}