using System;

class Math
{
    static void Main()
    {
        int n, LastDigit;
        Console.WriteLine("Enter a number: ");
        n = int.Parse(Console.ReadLine());
        LastDigit = n % 10;
        Console.WriteLine($"Last digit: {LastDigit}");
    }
}