using System;
using System.Collections.Generic;

public class Program
{
    static void Main()
    {
        Console.WriteLine("Введите максимальное количество игроков:");
        if (!int.TryParse(Console.ReadLine(), out int maxPlayers))
        {
            Console.WriteLine("Необходимо ввести целое число.");
            return;
        }

        Console.WriteLine("Введите количество оперативной памяти (ГБ):");
        if (!int.TryParse(Console.ReadLine(), out int memory))
        {
            Console.WriteLine("Необходимо ввести целое число.");
            return;
        }

        Console.WriteLine("Сервер публичный? (true/false)");
        if (!bool.TryParse(Console.ReadLine(), out bool isPublic))
        {
            Console.WriteLine("Введите true или false.");
            return;
        }

        Console.WriteLine("Сервер защищён паролем? (true/false)");
        if (!bool.TryParse(Console.ReadLine(), out bool hasPassword))
        {
            Console.WriteLine("Введите true или false.");
            return;
        }

        Console.WriteLine(CheckConfiguration(
            maxPlayers, memory, isPublic, hasPassword));

        List<string> problems = GetConfigurationProblems(
            maxPlayers, memory, isPublic, hasPassword);

        if (problems.Count > 1)
        {
            Console.WriteLine("Дополнительные проблемы:");

            for (int i = 1; i < problems.Count; i++)
            {
                Console.WriteLine(problems[i]);
            }
        }
    }

    public static string CheckConfiguration(
        int maxPlayers, int memory,
        bool isPublic, bool hasPassword)
    {
        List<string> problems = GetConfigurationProblems(
            maxPlayers, memory, isPublic, hasPassword);

        if (problems.Count == 0)
        {
            return "Сервер готов к запуску.";
        }

        if (maxPlayers <= 0 || memory < 2)
        {
            return "Запуск невозможен: " + problems[0];
        }

        return "Запуск возможен с предупреждением: " + problems[0];
    }

    public static List<string> GetConfigurationProblems(
        int maxPlayers, int memory,
        bool isPublic, bool hasPassword)
    {
        List<string> problems = new List<string>();

        if (maxPlayers <= 0)
        {
            problems.Add("количество игроков должно быть больше нуля.");
        }

        if (memory < 2)
        {
            problems.Add("серверу недостаточно оперативной памяти.");
        }

        if (isPublic && hasPassword)
        {
            problems.Add("публичный сервер защищён паролем.");
        }

        if (maxPlayers > 100 && memory < 8)
        {
            problems.Add("для такого количества игроков рекомендуется больше оперативной памяти.");
        }

        return problems;
    }
}