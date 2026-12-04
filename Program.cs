
using System;
using System.Threading;

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.Write("Введите число (или exit / закрыть): ");
            string input = Console.ReadLine();

            if (input.ToLower() == "exit" || input.ToLower() == "закрыть")
            {
                break;
            }

            if (!int.TryParse(input, out int number))
            {
                throw new FormatException("Вы ввели не число!");
            }

            // Проверка диапазона
            if (number < 0 || number > 9)
            {
                Console.BackgroundColor = ConsoleColor.Red;
                Console.Clear();

                Console.WriteLine("ОШИБКА! Число должно быть от 0 до 9.");

                Thread.Sleep(3000);

                Console.ResetColor();
                Console.Clear();
            }
            else
            {
                // Рисование цифры
                string[] digits = GetDigit(number);

                foreach (string line in digits)
                {
                    Console.WriteLine(line);
                }
            }
        }
    }

    static string[] GetDigit(int number)
    {
        string[][] digits =
        {
            new string[] { " ### ", "#   #", "#   #", "#   #", " ### " },
            new string[] { "  #  ", " ##  ", "  #  ", "  #  ", " ### " },
            new string[] { " ### ", "#   #", "   # ", "  #  ", "#####" },
            new string[] { "#### ", "    #", " ### ", "    #", "#### " },
            new string[] { "#   #", "#   #", "#####", "    #", "    #" },
            new string[] { "#####", "#    ", "#### ", "    #", "#### " },
            new string[] { " ### ", "#    ", "#### ", "#   #", " ### " },
            new string[] { "#####", "    #", "   # ", "  #  ", " #   " },
            new string[] { " ### ", "#   #", " ### ", "#   #", " ### " },
            new string[] { " ### ", "#   #", " ####", "    #", " ### " }
        };
        return digits[number];
    }
}
