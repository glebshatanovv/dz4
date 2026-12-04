using System;

class Program
{
    static void Main()
    {
        Random rand = new Random();
        int[] mas = new int[20];

        for (int i = 0; i < 20; i++)
        {
            mas[i] = rand.Next(1, 100);
        }

        Console.WriteLine("Исходный массив:");
        for (int i = 0; i < 20; i++)
        {
            Console.WriteLine(mas[i] + " ");
        }

        Console.WriteLine("\nВведите два номера элементов (от 0 до 19):");
        int a = int.Parse(Console.ReadLine());
        int b = int.Parse(Console.ReadLine());

        int temp = mas[a];
        mas[a] = mas[b];
        mas[b] = temp;

        Console.WriteLine("Массив после обмена:");
        for (int i = 0; i < 20; i++)
        {
            Console.Write(mas[i] + " ");
        }
    }
}