using System;
using System.IO;
using System.Globalization;

public class Program
{
    private const string EventStart = "Событие началось:";
    private const string WinnerMarker = " объявлены победителями события";
    private const string PointsMarker = " получили ";
    private const string LootMarker = " получили ивентовый предмет:";
    private const string ConsolationMarker = " получили утешительную награду: ";
    private const string PointsEnd = " очков события";

    static void Main()
    {
        try
        {
            string[] lines = File.ReadAllLines("event_server.log");
            Console.WriteLine(BuildReport(lines));
        }
        catch (Exception ex) when
            (ex is IOException ||
             ex is FormatException ||
             ex is UnauthorizedAccessException)
        {
            Console.WriteLine(ex.Message);
        }
    }

    public static string BuildReport(string[] lines)
    {
        string eventName = "";
        DateTime eventDate = default;

        string winner = "";
        int? winnerPoints = null;
        string loot = "";

        string consolationClan = "";
        int? consolationPoints = null;

        int warningCount = 0;
        int errorCount = 0;

        int startIndex = -1;
        int endIndex = -1;

        // Определяем границы события и его победителя.
        for (int i = 0; i < lines.Length; i++)
        {
            if (!TryParseLine(lines[i], out DateTime date,
                out string level, out string category,
                out string message))
            {
                continue;
            }

            if (startIndex == -1)
            {
                if (!message.StartsWith(EventStart))
                {
                    continue;
                }

                eventName = message.Substring(EventStart.Length).Trim();

                if (eventName.Length == 0)
                {
                    continue;
                }

                eventDate = date;
                startIndex = i;
            }

            if (level == "Warning")
            {
                warningCount++;
            }

            if (level == "Error")
            {
                errorCount++;
            }

            if (category == "Reward")
            {
                int winnerEnd = message.IndexOf(WinnerMarker);

                if (winnerEnd > 0)
                {
                    winner = message.Substring(0, winnerEnd).Trim();
                }
            }

            if (message == $"Событие \"{eventName}\" закрыто")
            {
                endIndex = i;
                break;
            }
        }

        if (startIndex == -1)
        {
            throw new FormatException("Начало события не найдено!");
        }

        if (endIndex == -1)
        {
            throw new FormatException("Завершение события не найдено!");
        }

        // Ищем награды после определения победителя.
        for (int i = startIndex; i <= endIndex; i++)
        {
            if (!TryParseLine(lines[i], out _,
                out _, out string category, out string message))
            {
                continue;
            }

            if (category == "Reward")
            {
                string winnerPrefix = winner + PointsMarker;

                if (winner.Length > 0 &&
                    message.StartsWith(winnerPrefix))
                {
                    string pointsText =
                        message.Substring(winnerPrefix.Length);

                    if (TryParsePoints(pointsText, out int points))
                    {
                        winnerPoints = points;
                    }
                }

                int consolationIndex =
                    message.IndexOf(ConsolationMarker);

                if (consolationIndex > 0)
                {
                    string pointsText = message.Substring(
                        consolationIndex + ConsolationMarker.Length);

                    if (TryParsePoints(pointsText, out int points))
                    {
                        consolationClan = message.Substring(
                            0, consolationIndex).Trim();

                        consolationPoints = points;
                    }
                }
            }

            if (category == "Loot" && winner.Length > 0)
            {
                string lootPrefix = winner + LootMarker;

                if (message.StartsWith(lootPrefix))
                {
                    loot = message.Substring(lootPrefix.Length).Trim();
                }
            }
        }

        string winnerText = winner.Length > 0
            ? winner
            : "Не найден";

        string pointsResult = winnerPoints.HasValue
            ? winnerPoints.Value.ToString()
            : "Не найдены";

        string lootText = loot.Length > 0
            ? loot
            : "Не найден";

        string consolationText = consolationPoints.HasValue
            ? $"{consolationClan} — {consolationPoints.Value} очков"
            : "Не найдена";

        return
            $"# Итоги события: {eventName}\n\n" +
            $"Дата: {eventDate:dd.MM.yyyy}\n" +
            $"Победитель: {winnerText}\n" +
            $"Очки победителя: {pointsResult}\n" +
            $"Ивентовый предмет: {lootText}\n" +
            $"Утешительная награда: {consolationText}\n" +
            $"Предупреждений во время события: {warningCount}\n" +
            $"Ошибок во время события: {errorCount}";
    }

    private static bool TryParseLine(
        string line,
        out DateTime date,
        out string level,
        out string category,
        out string message)
    {
        date = default;
        level = "";
        category = "";
        message = "";

        if (string.IsNullOrWhiteSpace(line))
        {
            return false;
        }

        int levelStart = line.IndexOf('[');

        if (levelStart == -1)
        {
            return false;
        }

        int levelEnd = line.IndexOf(']', levelStart + 1);

        if (levelEnd == -1)
        {
            return false;
        }

        int categoryStart = line.IndexOf('[', levelEnd + 1);

        if (categoryStart == -1)
        {
            return false;
        }

        int categoryEnd = line.IndexOf(']', categoryStart + 1);

        if (categoryEnd == -1)
        {
            return false;
        }

        string dateText = line.Substring(0, levelStart).Trim();

        if (!DateTime.TryParseExact(
            dateText,
            "yyyy-MM-dd HH:mm:ss.fff",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out date))
        {
            return false;
        }

        level = line.Substring(
            levelStart + 1,
            levelEnd - levelStart - 1);

        category = line.Substring(
            categoryStart + 1,
            categoryEnd - categoryStart - 1);

        message = line.Substring(categoryEnd + 1).Trim();

        return true;
    }

    private static bool TryParsePoints(string text, out int points)
    {
        points = 0;

        if (!text.EndsWith(PointsEnd))
        {
            return false;
        }

        string numberText = text.Substring(
            0, text.Length - PointsEnd.Length).Trim();

        return int.TryParse(numberText, out points) && points >= 0;
    }
}