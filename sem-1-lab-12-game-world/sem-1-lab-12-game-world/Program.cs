using System;
using GameReplay;

class Program
{
    static void Main()
    {
        try
        {
            string worldPath = Path.Combine(
                AppContext.BaseDirectory, "world.txt");

            string scenarioPath = Path.Combine(
                AppContext.BaseDirectory, "interactions.txt");

            GameSession session = new GameSession(
                worldPath, scenarioPath);

            ReplayScreen.Run(session);
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Ошибка работы с файлом: {ex.Message}");
        }
        catch (UnauthorizedAccessException ex)
        {
            Console.WriteLine($"Нет доступа к файлу: {ex.Message}");
        }
    }
}