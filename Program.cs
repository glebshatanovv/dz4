
using System;

enum Grumpiness
{
    Low,
    Medium,
    High,
    VeryHigh
}

struct Ded
{
    public string Name;
    public Grumpiness Level;
    public string[] Phrases;
    public int Bruises;

    // Конструктор
    public Ded(string name, Grumpiness level, string[] phrases)
    {
        Name = name;
        Level = level;
        Phrases = phrases;
        Bruises = 0;
    }

    public int CheckWords(Ded ded, params string[] badWords)
    {
        int count = 0;

        foreach (string phrase in ded.Phrases)
        {
            foreach (string word in badWords)
            {
                if (phrase.Contains(word))
                {
                    count++;
                }
            }
        }

        ded.Bruises += count;
        return count;
    }
}

class Program
{
    static void Main()
    {
        Ded[] grandfathers =
        {
            new Ded("Иван", Grumpiness.Low,
                new string[] { "Проститутки!", "Гады!" }),

            new Ded("Пётр", Grumpiness.Medium,
                new string[] { "Гады!", "Чёрт!", "Бездельники!" }),

            new Ded("Семён", Grumpiness.High,
                new string[] { "Чёрт!", "Дураки!", "Гады!", "Проститутки!" }),

            new Ded("Алексей", Grumpiness.VeryHigh,
                new string[] { "Гады!", "Чёрт!", "Бездельники!", "Дураки!", "Проститутки!" }),

            new Ded("Николай", Grumpiness.Low,
                new string[] { "Эх!", "Опять!", "Ну и дела!" })
        };

        string[] badWords = { "Проститутки", "Гады", "Дураки" };

        for (int i = 0; i < grandfathers.Length; i++)
        {
            int bruises = grandfathers[i].CheckWords(
                grandfathers[i],
                badWords
            );

            grandfathers[i].Bruises = bruises;

            Console.WriteLine("Дед: " + grandfathers[i].Name);
            Console.WriteLine("Ворчливость: " + grandfathers[i].Level);
            Console.WriteLine("Количество фингалов: " + bruises);
            Console.WriteLine();
        }
    }
}
