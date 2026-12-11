
class Program
{
    static void Main()
    {
        Map newMap = new Map();
        newMap.FillMap();

        while (true)
        {
            Console.WriteLine(
                "1 - Показать карту\n" +
                "2 - Изменить клетку\n" +
                "3 - Переместить игрока\n" +
                "4 - Создать снимок карты\n" +
                "5 - Восстановить снимок\n" +
                "6 - Создать новую карту\n"+
                "0 - Выход");

            try
            {
                int command = ReadInt("Выберите команду:");

                switch (command)
                {
                    case 1:
                        Console.WriteLine(newMap.ShowMap());
                        break;

                    case 2:
                        int xCell;

                        while (true)
                        {
                            xCell = ReadInt("Введите координату X:");

                            if (xCell > 0 && xCell <= newMap.GetWidth())
                            {
                                break;
                            }

                            Console.WriteLine($"Введите число от 1 до {newMap.GetWidth()}!");
                        }

                        int yCell;

                        while (true)
                        {
                            yCell = ReadInt("Введите координату Y:");

                            if (yCell > 0 && yCell <= newMap.GetHeight())
                            {
                                break;
                            }

                            Console.WriteLine($"Введите число от 1 до {newMap.GetHeight()}!");
                        }

                        Console.WriteLine(
                            "1 - Земля\n" +
                            "2 - Стена\n" +
                            "3 - Вода\n" +
                            "4 - Лава\n");

                        int cellType;

                        while (true)
                        {
                            cellType = ReadInt("Выберите новый тип клетки:");

                            if (cellType > 0 && cellType < 5)
                            {
                                break;
                            }

                            Console.WriteLine("Введите число от 1 до 4!");
                        }

                        newMap.ChangeCell(xCell - 1, yCell - 1, cellType);
                        Console.WriteLine("Клетка изменена!");
                        Console.WriteLine(newMap.ShowMap());
                        break;

                    case 3:
                        int xPl;
                        int yPl;

                        Console.WriteLine("Введите новые координаты игрока:");

                        while (true)
                        {
                            xPl = ReadInt("Введите координату X:");

                            if (xPl > 0 && xPl <= newMap.GetWidth())
                            {
                                break;
                            }

                            Console.WriteLine($"Введите число от 1 до {newMap.GetWidth()}!");
                        }

                        while (true)
                        {
                            yPl = ReadInt("Введите координату Y:");

                            if (yPl > 0 && yPl <= newMap.GetHeight())
                            {
                                break;
                            }

                            Console.WriteLine($"Введите число от 1 до {newMap.GetHeight()}!");
                        }

                        newMap.PlayerCell(xPl - 1, yPl - 1);
                        Console.WriteLine("Игрок перемещён!");
                        Console.WriteLine(newMap.ShowMap());
                        break;

                    case 4:
                        newMap.Snapshot();
                        Console.WriteLine("Снимок создан!");
                        break;

                    case 5:
                        if (newMap.Recovery())
                        {
                            Console.WriteLine("Снимок восстановлен!");
                            Console.WriteLine(newMap.ShowMap());
                        }
                        else
                        {
                            Console.WriteLine("Снимок ещё не создан!");
                        }
                        break;
                    case 6:
                        {
                            while (true)
                            {
                                int width = ReadInt("Введите ширину:");
                                int height = ReadInt("Введите высоту:");
                                newMap = new Map(width, height);
                                Console.WriteLine("Карта создана!");
                                Console.WriteLine(newMap.ShowMap());
                                break;
                            }
                            break;
                        }
                    case 0:
                        return;

                    default:
                        Console.WriteLine("Неизвестная команда!");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }

    private static int ReadInt(string message)
    {
        Console.WriteLine(message);

        if (int.TryParse(Console.ReadLine(), out int number))
        {
            return number;
        }

        throw new FormatException("Введите целое число!");
    }
}
struct Position
{
    public int X;
    public int Y;
}
struct Cell
{
    public char Type;
}
struct Player
{
    public Position Position;
}
public class Map
{
    string[] lines = Array.Empty<string>(); int width;
    //создание пустого массива строк

    int height;
    string lineSnapshot;
    Cell[,] cells;
    Player player;
    Player playerSnapshot;

    public Map()
    {
        lines = File.ReadAllLines("map.txt");

        string[] size = lines[0].Split("|");
        width = Convert.ToInt32(size[0]);
        height = Convert.ToInt32(size[1]);
        cells = new Cell[width, height];
    }
    public Map(int width, int height)
    {
        if (width <= 0 || height <= 0)
        {
            throw new ArgumentException("Размеры карты должны быть положительными!");
        }

        this.width = width;
        this.height = height;

        cells = new Cell[width, height];

        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < width; j++)
            {
                cells[j, i].Type = '.';
            }
        }
    }
    private void ValidatePosition(int x, int y)
    {
        if (x < 0 || x >= width || y < 0 || y >= height)
        {
            throw new ArgumentException("Недопустимые координаты!");
        }
    }
    public int GetWidth()
    {
        return width;
    }
    public int GetHeight()
    {
        return height;
    }
    public bool Recovery()
    {
        if (lineSnapshot == null)
        {
            return false;
        }
        else
        {
            player = playerSnapshot;
            string[] lineInterim = lineSnapshot.Split("\n");
            for (int i = 0; i < height; i++)
            {
                for (int j = 0; j < width; j++)
                {
                    cells[j, i].Type = lineInterim[i][j];
                    //приравниваем осн игрока к структуре, которую копировали с него в Snapshot
                }
            }
            return true;

        }
    }
    public void Snapshot()
    {
        lineSnapshot = "";
        playerSnapshot = player;
        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < width; j++)
            {
                lineSnapshot += cells[j, i].Type;
            }
            lineSnapshot += "\n";
        }
    }
    public void ChangeCell(int x, int y, int Type)
    {
        ValidatePosition(x, y);
        switch (Type)
        {
            case 1:
                cells[x, y].Type = '.';
                break;
            case 2:
                cells[x, y].Type = '#';
                break;
            case 3:
                cells[x, y].Type = 'W';
                break;
            case 4:
                cells[x, y].Type = '^';
                break;
        }
    }
    public void PlayerCell(int x, int y)
    {
        ValidatePosition(x, y);
        player.Position.X = x;
        player.Position.Y = y;
    }
    public void FillMap()
    {
        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < width; j++)
            {
                cells[j, i].Type = lines[i + 1][j];
                //сначала находим в cells нужную клетку по индексу а потом обращаемся к ней
                //сначала находим нужнкю строчку потом нужный эл из этой строчки
                if (cells[j, i].Type == 'P')
                {
                    player.Position.X = j;
                    player.Position.Y = i;
                    cells[j, i].Type = '.';
                    // char ' ' str " "
                }
            }
        }
    }
    public string ShowMap()
    {
        string lines = "";

        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < width; j++)
            {
                if (i == player.Position.Y && j == player.Position.X)
                {
                    lines += 'P';
                }
                else lines += Convert.ToString(cells[j, i].Type);
            }
            lines += "\n";
        }

        return lines;
    }

}

