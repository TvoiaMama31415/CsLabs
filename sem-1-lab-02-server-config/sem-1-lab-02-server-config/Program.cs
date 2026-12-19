using System.Text;

public class Program
{
    static void Main()
    {
        try
        {
            int port = ReadInt("Введите порт сервера:");
            int ram = ReadInt("Введите объём оперативной памяти (ГБ):");
            int players = ReadInt("Введите максимальное количество игроков:");
            int diskSpace = ReadInt("Введите свободное место на диске (ГБ):");

            bool pvp = ReadBool("Включён ли PvP?");
            bool peaceful = ReadBool("Включён ли мирный режим?");
            bool backup = ReadBool("Включено ли резервное копирование?");

            Console.WriteLine(CheckConfig(
                port, ram, players, diskSpace,
                pvp, peaceful, backup));
        }
        catch (EndOfStreamException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    public static string CheckConfig(
        int port, int ram, int players, int diskSpace,
        bool pvp, bool peaceful, bool backup)
    {
        StringBuilder errors = new StringBuilder();
        StringBuilder warnings = new StringBuilder();

        CheckPort(port, errors, warnings);
        CheckMemory(ram, errors, warnings);
        CheckPlayers(players, ram, errors, warnings);
        CheckDiskSpace(diskSpace, errors, warnings);

        if (pvp && peaceful)
        {
            errors.AppendLine(
                "Нельзя одновременно включить PvP и мирный режим.");
        }

        if (!backup)
        {
            warnings.AppendLine(
                "Резервное копирование отключено.");
        }

        return GetResult(errors, warnings);
    }

    private static void CheckPort(
        int port, StringBuilder errors, StringBuilder warnings)
    {
        if (port < 1 || port > 65535)
        {
            errors.AppendLine(
                "Порт должен находиться в диапазоне от 1 до 65535.");
        }
        else if (port < 1024)
        {
            warnings.AppendLine(
                "Для выбранного порта могут потребоваться дополнительные права.");
        }
    }

    private static void CheckMemory(
        int ram, StringBuilder errors, StringBuilder warnings)
    {
        if (ram < 2)
        {
            errors.AppendLine(
                "Для запуска необходимо минимум 2 ГБ оперативной памяти.");
        }
        else if (ram < 4)
        {
            warnings.AppendLine(
                "Рекомендуется использовать не менее 4 ГБ оперативной памяти.");
        }
    }

    private static void CheckPlayers(
        int players, int ram,
        StringBuilder errors, StringBuilder warnings)
    {
        if (players <= 0)
        {
            errors.AppendLine(
                "Количество игроков должно быть положительным.");
            return;
        }

        if (ram <= 0)
        {
            return;
        }

        if (players > (long)ram * 20)
        {
            errors.AppendLine(
                "Недостаточно оперативной памяти для указанного количества игроков.");
        }
        else if (players > (long)ram * 10)
        {
            warnings.AppendLine(
                "При указанном количестве игроков возможны задержки.");
        }
    }

    private static void CheckDiskSpace(
        int diskSpace,
        StringBuilder errors, StringBuilder warnings)
    {
        if (diskSpace < 5)
        {
            errors.AppendLine(
                "Для запуска необходимо минимум 5 ГБ свободного места.");
        }
        else if (diskSpace < 10)
        {
            warnings.AppendLine(
                "На диске может не хватить места для дальнейшей работы сервера.");
        }
    }

    private static string GetResult(
        StringBuilder errors, StringBuilder warnings)
    {
        if (errors.Length == 0 && warnings.Length == 0)
        {
            return "Сервер готов к запуску.";
        }

        StringBuilder result = new StringBuilder();

        if (errors.Length > 0)
        {
            result.AppendLine("Запуск сервера невозможен.");
            result.AppendLine("Обнаруженные ошибки:");
            result.Append(errors);
        }
        else
        {
            result.AppendLine(
                "Сервер можно запустить, но необходимо предупредить администратора.");
        }

        if (warnings.Length > 0)
        {
            result.AppendLine("Предупреждения:");
            result.Append(warnings);
        }

        return result.ToString();
    }

    private static int ReadInt(string message)
    {
        while (true)
        {
            Console.WriteLine(message);

            string input = Console.ReadLine()
                ?? throw new EndOfStreamException("Ввод завершён.");

            if (int.TryParse(input, out int number))
            {
                return number;
            }

            Console.WriteLine("Введите целое число.");
        }
    }

    private static bool ReadBool(string message)
    {
        while (true)
        {
            Console.WriteLine($"{message} (да/нет)");

            string input = Console.ReadLine()
                ?? throw new EndOfStreamException("Ввод завершён.");

            input = input.Trim().ToLowerInvariant();

            if (input == "да")
            {
                return true;
            }

            if (input == "нет")
            {
                return false;
            }

            Console.WriteLine("Введите «да» или «нет».");
        }
    }
}