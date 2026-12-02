using System;

class Program
{
    // Метод вычисления факториала
    static bool Factorial(int n, out long result)
    {
        result = 1;

        try
        {
            checked
            {
                for (int i = 1; i <= n; i++)
                {
                    result *= i;
                }
            }

            return true;
        }
        catch (OverflowException)
        {
            result = 0;
            return false;
        }
    }

    static void Main()
    {
        Console.Write("Введите число: ");
        int n = int.Parse(Console.ReadLine());

        if (n < 0)
        {
            Console.WriteLine("Факториал отрицательного числа не определён.");
        }
        else if (Factorial(n, out long result))
        {
            Console.WriteLine($"Факториал числа {n} равен {result}");
        }
        else
        {
            Console.WriteLine("Произошло переполнение!");
        }
    }
}