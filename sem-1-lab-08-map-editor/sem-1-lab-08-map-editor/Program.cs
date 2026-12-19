
using System;
using System.IO;
using System.Text;
using System.Collections.Generic;

public enum CellType
{
    Ground,
    Wall,
    Water,
    Lava
}

public struct Position
{
    public int X { get; }
    public int Y { get; }

    public Position(int x, int y)
    {
        X = x;
        Y = y;
    }
}

public struct Cell
{
    public CellType Type { get; set; }

    public Cell(CellType type)
    {
        Type = type;
    }
}

public struct Player
{
    public Position Position { get; private set; }

    public void MoveTo(Position position)
    {
        Position = position;
    }
}

public class MapSnapshot
{
    private readonly Cell[,] cells;

    public Position PlayerPosition { get; }
    public bool HasPlayer { get; }

    internal MapSnapshot(
        Cell[,] source, Position position, bool hasPlayer)
    {
        cells = (Cell[,])source.Clone();
        PlayerPosition = position;
        HasPlayer = hasPlayer;
    }

    internal Cell[,] CopyCells()
    {
        return (Cell[,])cells.Clone();
    }
}

public class Map
{
    private Cell[,] cells;
    private Player player;

    private readonly Dictionary<string, MapSnapshot> checkpoints = new();

    public int Width => cells.GetLength(1);
    public int Height => cells.GetLength(0);
    public Player Player => player;
    public bool HasPlayer { get; private set; }

    public IEnumerable<string> CheckpointNames => checkpoints.Keys;

    public Map(int width, int height)
    {
        if (width <= 0 || height <= 0)
            throw new ArgumentException(
                "Размер карты должен быть больше нуля.");

        cells = new Cell[height, width];
    }

    private void CheckPosition(Position p)
    {
        if (p.X < 0 || p.X >= Width ||
            p.Y < 0 || p.Y >= Height)
        {
            throw new ArgumentOutOfRangeException(
                nameof(p), "Координаты вне карты.");
        }
    }

    public Cell GetCell(Position p)
    {
        CheckPosition(p);
        return cells[p.Y, p.X];
    }

    public void SetCell(Position p, CellType type)
    {
        CheckPosition(p);

        if (!Enum.IsDefined(typeof(CellType), type))
            throw new ArgumentException("Неизвестный тип клетки.");

        cells[p.Y, p.X] = new Cell(type);
    }

    public void PlacePlayer(Position p)
    {
        CheckPosition(p);
        player.MoveTo(p);
        HasPlayer = true;
    }

    public void MovePlayer(Position p)
    {
        PlacePlayer(p);
    }

    public MapSnapshot CreateSnapshot()
    {
        return new MapSnapshot(
            cells, player.Position, HasPlayer);
    }

    public void Restore(MapSnapshot snapshot)
    {
        cells = snapshot.CopyCells();
        player.MoveTo(snapshot.PlayerPosition);
        HasPlayer = snapshot.HasPlayer;
    }

    // Дополнительное задание
    public void SaveCheckpoint(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException(
                "Введите название снимка.");

        if (checkpoints.ContainsKey(name))
            throw new ArgumentException(
                "Снимок с таким названием уже существует.");

        checkpoints.Add(name, CreateSnapshot());
    }

    public void RestoreCheckpoint(string name)
    {
        if (!checkpoints.TryGetValue(
                name, out MapSnapshot? snapshot))
        {
            throw new KeyNotFoundException("Снимок не найден.");
        }

        Restore(snapshot);
    }

    public static Map Load(string path)
    {
        if (!Path.IsPathRooted(path) && !File.Exists(path))
            path = Path.Combine(AppContext.BaseDirectory, path);

        string[] lines = File.ReadAllLines(path);

        if (lines.Length == 0)
            throw new FormatException("Файл пуст.");

        string[] size = lines[0].Split('|');

        if (size.Length != 2 ||
            !int.TryParse(size[0], out int width) ||
            !int.TryParse(size[1], out int height) ||
            width <= 0 || height <= 0)
        {
            throw new FormatException(
                "Неверный формат размеров карты.");
        }

        if (lines.Length - 1 != height)
            throw new FormatException(
                "Неверное количество строк карты.");

        Map map = new Map(width, height);

        for (int y = 0; y < height; y++)
        {
            if (lines[y + 1].Length != width)
                throw new FormatException(
                    "Неверная ширина строки карты.");

            for (int x = 0; x < width; x++)
            {
                Position p = new Position(x, y);
                char symbol = lines[y + 1][x];

                if (symbol == 'P')
                {
                    if (map.HasPlayer)
                        throw new FormatException(
                            "На карте больше одного игрока.");

                    map.PlacePlayer(p);
                    continue;
                }

                CellType type = symbol switch
                {
                    '.' => CellType.Ground,
                    '#' => CellType.Wall,
                    'W' or '~' => CellType.Water,
                    '^' => CellType.Lava,
                    _ => throw new FormatException(
                        "Неизвестный символ карты.")
                };

                map.SetCell(p, type);
            }
        }

        return map;
    }

    public string Render()
    {
        StringBuilder result = new StringBuilder();

        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                if (HasPlayer &&
                    player.Position.X == x &&
                    player.Position.Y == y)
                {
                    result.Append('P');
                }
                else
                {
                    char symbol = cells[y, x].Type switch
                    {
                        CellType.Ground => '.',
                        CellType.Wall => '#',
                        CellType.Water => 'W',
                        CellType.Lava => '^',
                        _ => '?'
                    };

                    result.Append(symbol);
                }
            }

            if (y < Height - 1)
                result.AppendLine();
        }

        return result.ToString();
    }

    public void ShowMap()
    {
        Console.WriteLine(Render());
    }
}

public class Program
{
    public static void Main()
    {
        Map map = new Map(10, 6);

        string path = File.Exists("map.txt")
            ? "map.txt"
            : Path.Combine(AppContext.BaseDirectory, "map.txt");

        if (File.Exists(path))
        {
            try
            {
                map = Map.Load(path);
            }
            catch (Exception ex) when (
                ex is IOException ||
                ex is FormatException ||
                ex is ArgumentException ||
                ex is UnauthorizedAccessException)
            {
                Console.WriteLine(
                    "Ошибка загрузки: " + ex.Message);
            }
        }

        while (true)
        {
            Console.WriteLine("\n1 - Показать карту");
            Console.WriteLine("2 - Изменить клетку");
            Console.WriteLine("3 - Переместить игрока");
            Console.WriteLine("4 - Создать снимок");
            Console.WriteLine("5 - Восстановить снимок");
            Console.WriteLine("6 - Создать новую карту");
            Console.WriteLine("7 - Загрузить карту из файла");
            Console.WriteLine("8 - Разместить игрока");
            Console.WriteLine("9 - Список снимков");
            Console.WriteLine("0 - Выход");

            Console.Write("Выберите команду: ");

            string? command = Console.ReadLine();

            if (command == null || command == "0")
                return;

            try
            {
                switch (command)
                {
                    case "1":
                        map.ShowMap();
                        break;

                    case "2":
                        Position p = ReadPosition();

                        Console.WriteLine(
                            "1 - Земля, 2 - Стена, 3 - Вода, 4 - Лава");

                        int type = ReadInt("Тип: ");

                        if (type < 1 || type > 4)
                            throw new ArgumentException(
                                "Неверный тип клетки.");

                        map.SetCell(p, (CellType)(type - 1));
                        map.ShowMap();
                        break;

                    case "3":
                        map.MovePlayer(ReadPosition());
                        map.ShowMap();
                        break;

                    case "4":
                        Console.Write("Название снимка: ");

                        map.SaveCheckpoint(
                            Console.ReadLine() ?? "");

                        Console.WriteLine("Снимок сохранён.");
                        break;

                    case "5":
                        Console.WriteLine("Снимки: " +
                            string.Join(", ", map.CheckpointNames));

                        Console.Write("Название снимка: ");

                        map.RestoreCheckpoint(
                            Console.ReadLine() ?? "");

                        map.ShowMap();
                        break;

                    case "6":
                        int width = ReadInt("Ширина: ");
                        int height = ReadInt("Высота: ");

                        map.Restore(
                            new Map(width, height).CreateSnapshot());

                        map.ShowMap();
                        break;

                    case "7":
                        Console.Write("Путь к файлу: ");

                        map.Restore(
                            Map.Load(Console.ReadLine() ?? "")
                               .CreateSnapshot());

                        map.ShowMap();
                        break;

                    case "8":
                        map.PlacePlayer(ReadPosition());
                        map.ShowMap();
                        break;

                    case "9":
                        Console.WriteLine("Снимки: " +
                            string.Join(", ", map.CheckpointNames));
                        break;

                    default:
                        Console.WriteLine("Неизвестная команда.");
                        break;
                }
            }
            catch (Exception ex) when (
                ex is IOException ||
                ex is FormatException ||
                ex is ArgumentException ||
                ex is KeyNotFoundException ||
                ex is UnauthorizedAccessException)
            {
                Console.WriteLine("Ошибка: " + ex.Message);
            }
        }
    }

    private static int ReadInt(string message)
    {
        Console.Write(message);

        if (!int.TryParse(Console.ReadLine(), out int number))
            throw new ArgumentException("Введите целое число.");

        return number;
    }

    private static Position ReadPosition()
    {
        int x = ReadInt("X: ");
        int y = ReadInt("Y: ");

        return new Position(x, y);
    }
}
