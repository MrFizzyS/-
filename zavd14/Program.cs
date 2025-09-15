using System;

class Biggest
{
    static void Main()
    {
        int a, b, c;
        Console.WriteLine("Enter three numbers: ");
        a = int.Parse(Console.ReadLine());
        b = int.Parse(Console.ReadLine());
        c = int.Parse(Console.ReadLine());

        if (a >= b && a >= c)
            Console.WriteLine($"Biggest number: {a}");
        if (b >= a && b >= c)
            Console.WriteLine($"Biggest number: {b}");
        if (c>=a && c>=b)
            Console.WriteLine($"Biggest number: {c}");

    }
}