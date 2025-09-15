using System;

class Math
{
    static void Main()
    {
        double a, b, c, product = 0;
        a = double.Parse(Console.ReadLine());
        b = double.Parse(Console.ReadLine());
        c = double.Parse(Console.ReadLine());
        if (a < 0)
            product++;

        if (b < 0)
            product++;

        if (c < 0)
            product++;

        if (product % 2 != 0)
            Console.WriteLine("Negative");
        
        else Console.WriteLine("Positive");
    }

}