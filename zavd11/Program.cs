using System;

class NDigit
{
    static void Main()
    {
        int number, n;
        double Ndigit;
        Console.WriteLine("Enter number and n: ");
        number = int.Parse(Console.ReadLine());
        n = int.Parse(Console.ReadLine());
        Ndigit = (int)(number / Math.Pow(10, n - 1)) % 10;
        Console.WriteLine(Ndigit);
    }
}