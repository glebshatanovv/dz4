using System;

class Program
{
    static int Max(int a, int b)
    {
        if (a > b)
            return a;
        else
            return b;
    }

    static void Main(string[] args)
    {
        Console.WriteLine("Введите первое число: ");
        int a1 = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Введите второе число: ");
        int b = Convert.ToInt32(Console.ReadLine());

        int result = Max(a1, b);

        Console.WriteLine("Наибольшее число: " + result);
    }
}