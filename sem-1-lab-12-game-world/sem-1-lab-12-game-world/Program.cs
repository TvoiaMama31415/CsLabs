using System;
using GameReplay;

using System;
using System.Collections.Generic;
using System.Text;
using GameReplay;

class Program
{
    static void Main()
    {
        try
        {
            string worldPath = Path.Combine(AppContext.BaseDirectory, "world.txt");
            string scenarioPath = Path.Combine(AppContext.BaseDirectory, "interactions.txt");

            GameSession session = new GameSession(worldPath, scenarioPath);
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
public class Player
{
    private const int MaxHealth = 30;
    private int _health = MaxHealth;
    public int Health => _health;

    public int TakeDamage(int damage)
    {
        if (damage < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(damage));
        }

        int actualDamage = Math.Min(damage, _health);
        _health -= actualDamage;
        return actualDamage;
    }

    public int Heal(int amount)
    {
        if (amount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount));
        }

        int actualHeal = Math.Min(amount, MaxHealth - _health);
        _health += actualHeal;
        return actualHeal;
    }
}

public abstract class GameObject
{
    public int X { get; }
    public int Y { get; }
    public abstract char MapSymbol { get; }

    protected GameObject(int x, int y)
    {
        X = x;
        Y = y;
    }

    public abstract string Interact(Player player);
}
public class Monster : GameObject
{
    public override char MapSymbol => 'M';

    public Monster(int x, int y) : base(x, y)
    {
    }

    public override string Interact(Player player)
    {
        int damage = player.TakeDamage(10);

        if (damage < 10)
        {
            return $"Монстр атаковал. Здоровье: {player.Health}.";
        }

        return $"Монстр нанёс 10 урона. Здоровье: {player.Health}.";
    }
}

public class Campfire : GameObject
{
    public override char MapSymbol => 'F';

    public Campfire(int x, int y) : base(x, y)
    {
    }

    public override string Interact(Player player)
    {
        int healed = player.Heal(5);

        if (healed == 0)
        {
            return "У игрока уже полное здоровье.";
        }

        return $"Костёр восстановил {healed} здоровья. Здоровье: {player.Health}.";
    }
}

public class Chest : GameObject
{
    private bool _isOpen;
    public override char MapSymbol => _isOpen ? 'c' : 'C';

    public Chest(int x, int y) : base(x, y)
    {
    }

    public override string Interact(Player player)
    {
        if (_isOpen)
        {
            return "Сундук уже открыт.";
        }

        _isOpen = true;
        return "Сундук открыт.";
    }
}
public class World
{
    private readonly char[,] _map;
    private readonly GameObject?[,] _objects;
    private readonly int _width;
    private readonly int _height;
    public Player Player { get; } = new Player();

    private World(int width, int height)
    {
        _width = width;
        _height = height;
        _map = new char[height, width];
        _objects = new GameObject?[height, width];
    }

    public static World Load(string path)
    {
        string[] lines = File.ReadAllLines(path);
        string[] sizes = lines[0].Split('|');
        int width = int.Parse(sizes[0]);
        int height = int.Parse(sizes[1]);

        World world = new World(width, height);
        world.FillMap(lines);
        return world;
    }

    private void FillMap(string[] lines)
    {
        for (int y = 0; y < _height; y++)
        {
            for (int x = 0; x < _width; x++)
            {
                char symbol = lines[y + 1][x];
                GameObject? gameObject = CreateObject(symbol, x, y);
                _objects[y, x] = gameObject;
                _map[y, x] = gameObject == null ? symbol : '.';
            }
        }
    }

    private static GameObject? CreateObject(char symbol, int x, int y)
    {
        switch (symbol)
        {
            case 'M':
                return new Monster(x, y);
            case 'F':
                return new Campfire(x, y);
            case 'C':
                return new Chest(x, y);
            default:
                return null;
        }
    }

    public GameObject? FindAt(int x, int y)
    {
        if (x < 0 || y < 0 || x >= _width || y >= _height)
        {
            return null;
        }

        return _objects[y, x];
    }

    public string[] GetMapRows()
    {
        string[] rows = new string[_height];

        for (int y = 0; y < _height; y++)
        {
            char[] row = new char[_width];
            for (int x = 0; x < _width; x++)
            {
                GameObject? gameObject = _objects[y, x];
                row[x] = gameObject == null ? _map[y, x] : gameObject.MapSymbol;
            }

            rows[y] = new string(row);
        }

        return rows;
    }
}
public static class GameLogExtensions
{
    public static void AppendGameEvent(this StringBuilder builder, int step,
        ReplayCell target, string result)
    {
        builder.AppendLine($"Ход {step} | ({target.X}, {target.Y}) | {result}");
    }
}

public class GameSession : IReplaySession
{
    private readonly World _world;
    private readonly List<ReplayCell> _targets;
    private readonly StringBuilder _log = new StringBuilder();
    private readonly string _logPath;
    private int _completedSteps;
    private ReplayCell? _lastTarget;

    public GameSession(string worldPath, string scenarioPath, string logPath = "game.log")
    {
        _world = World.Load(worldPath);
        _targets = LoadTargets(scenarioPath);
        _logPath = logPath;
    }

    private static List<ReplayCell> LoadTargets(string path)
    {
        List<ReplayCell> targets = new List<ReplayCell>();
        string[] lines = File.ReadAllLines(path);

        foreach (string line in lines)
        {
            string[] parts = line.Split('|');
            int x = int.Parse(parts[0]);
            int y = int.Parse(parts[1]);
            targets.Add(new ReplayCell(x, y));
        }

        return targets;
    }

    public ReplayFrame GetFrame()
    {
        return new ReplayFrame(_world.GetMapRows(), _world.Player.Health,
            _completedSteps, _targets.Count, _lastTarget, _log.ToString());
    }

    public void Step()
    {
        if (_completedSteps >= _targets.Count)
        {
            return;
        }

        ReplayCell target = _targets[_completedSteps];
        GameObject? gameObject = _world.FindAt(target.X, target.Y);
        string result = gameObject == null
            ? "Объект для взаимодействия отсутствует."
            : gameObject.Interact(_world.Player);

        _lastTarget = target;
        _completedSteps++;
        _log.AppendGameEvent(_completedSteps, target, result);

        if (_completedSteps == _targets.Count)
        {
            SaveLog();
        }
    }

    private void SaveLog()
    {
        _log.AppendLine($"Итоговое здоровье: {_world.Player.Health}.");
        File.WriteAllText(_logPath, _log.ToString());
    }
}

//internal static class Program
//{
//    private static void Main()
//    {
//        ReplayScreen.Run(new DemoSession());
//    }
//}

//// В демо карта и результаты двух ходов заданы прямо в массиве снимков.
//// В своей реализации загрузите карту из world.txt и действия из interactions.txt.
//// Передайте в ReplayScreen.Run свой сеанс, который выполняет действия и формирует снимки.
//sealed class DemoSession : IReplaySession
//{
//    private static readonly ReplayFrame[] Frames =
//    {
//        new ReplayFrame(new[] { "#####", "#PCM#", "#####" }, 30, 0, 2, null, ""),
//        new ReplayFrame(new[] { "#####", "#PcM#", "#####" }, 30, 1, 2,
//            new ReplayCell(2, 1), "Ход 1 | (2, 1) | Сундук открыт."),
//        new ReplayFrame(new[] { "#####", "#PcM#", "#####" }, 20, 2, 2,
//            new ReplayCell(3, 1),
//            "Ход 1 | (2, 1) | Сундук открыт." + Environment.NewLine
//            + "Ход 2 | (3, 1) | Монстр нанёс 10 урона. Здоровье: 20." + Environment.NewLine
//            + "Итоговое здоровье: 20.")
//    };

//    private int _step;

//    public ReplayFrame GetFrame() => Frames[_step];

//    public void Step()
//    {
//        if (_step < Frames.Length - 1)
//        {
//            _step++;
//        }
//    }
//}