using System;

class Math
{
    static void Main()
    {
        Console.WriteLine("Enter a,b and h: ");
        double a = double.Parse(Console.ReadLine());
        double b = double.Parse(Console.ReadLine());
        double h = double.Parse(Console.ReadLine());
        double area = ((a + b)/2)*h;
        Console.WriteLine($"Area = {area}");
    }
}