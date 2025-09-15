using System;

class Math
{
    static void Main()
    {
        Console.WriteLine("Enter a,b and c: ");
        int a = int.Parse(Console.ReadLine());
        int b = int.Parse(Console.ReadLine());
        int c = int.Parse(Console.ReadLine());
        double average = (a + b + c) / 3.0;
        Console.WriteLine($"Average = {average}");
    }
}