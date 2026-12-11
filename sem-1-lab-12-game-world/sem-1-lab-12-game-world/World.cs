using System.IO;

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

                row[x] = gameObject == null
                    ? _map[y, x]
                    : gameObject.MapSymbol;
            }

            rows[y] = new string(row);
        }

        return rows;
    }
}