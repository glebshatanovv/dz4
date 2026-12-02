using System;

class Program
{
    // Рекурсивный метод вычисления факториала
    static long Factorial(int n)
    {
        if (n < 0)
            throw new ArgumentException("Число не может быть отрицательным.");

        if (n == 0 || n == 1)
            return 1;

        return n * Factorial(n - 1);
    }

    static void Main()
    {
        Console.Write("Введите число: ");
        int n = int.Parse(Console.ReadLine());

        try
        {
            long result = Factorial(n);
            Console.WriteLine($"Факториал числа {n} равен {result}");
        }
        catch (OverflowException)
        {
            Console.WriteLine("Произошло переполнение!");
        }
    }
}