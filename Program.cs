using System;

class Program
{
    static void Swap(ref int a, ref int b)
    {
        int temp = a;
        a = b;
        b = temp;
    }

    static void Main(string[] args)
    {
        int x = 10;
        int y = 20;

        Console.WriteLine("До обмена:");
        Console.WriteLine($"x = {x}, y = {y}");

        Swap(ref x, ref y);

        Console.WriteLine("После обмена:");
        Console.WriteLine($"x = {x}, y = {y}");
    }
}