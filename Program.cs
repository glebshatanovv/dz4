using System;

class Program
{
    static int Calculate(int[] mas, ref int product, out double average)
    {
        int sum = 0;
        product = 1;

        for (int i = 0; i < mas.Length; i++)
        {
            sum += mas[i];
            product *= mas[i];
        }

        average = (double)sum / mas.Length;

        return sum;
    }

    static int Calculate(params int[] mas)
    {
        int sum = 0;

        foreach (int x in mas)
        {
            sum += x;
        }

        return sum;
    }

    static void Main()
    {
        int product = 1;
        double average;

        int sum = Calculate(
            new int[] { 2, 3, 4, 5 },
            ref product,
            out average
        );

        Console.WriteLine("Сумма элементов: " + sum);
        Console.WriteLine("Произведение элементов: " + product);
        Console.WriteLine("Среднее арифметическое: " + average);

        Console.WriteLine("Сумма через params: " + Calculate(2, 3, 4, 5));
    }
}