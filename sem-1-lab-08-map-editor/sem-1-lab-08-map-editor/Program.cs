
class Program
{
    static void Main()
    // . - земля
    // # - стена
    // ~ - вода
    // ^ - лава
    // P - игрок
    {
        Map newMap = new Map();
        newMap.FillMap();
        while (true)
        {
            Console.WriteLine(
            "1 - Показать карту\n"+
            "2 - Изменить клетку\n"+
            "3 - Переместить игрока\n"+
            "4 - Создать снимок карты\n"+
            "5 - Восстановить снимок\n"+
            "0 - Выход");
        
            int command = Convert.ToInt32(Console.ReadLine());
            switch (command)
            {
                case 1:
                Console.WriteLine(newMap.ShowMap());
                break;
            case 2:
                    Console.WriteLine("Введите координату X: ");
                    int xCell;
                    while (true)
                    {
                        xCell = Convert.ToInt32(Console.ReadLine());
                        // width 10 и height 6
                        if (xCell > 0 && xCell <= newMap.GetWidth())
                        {
                            break;
                        }
                        Console.WriteLine("Введите число от 1 до 10!");
                    }
                    Console.WriteLine("Введите координату Y: ");
                    int yCell;
                    while (true)
                    {
                        yCell = Convert.ToInt32(Console.ReadLine());
                        if (yCell > 0 && yCell <= newMap.GetHeight())
                        {
                            break;
                        }
                        Console.WriteLine("Введите число от 1 до 6!");
                    }
                        
                    Console.WriteLine("Выберите новый тип клетки:");
                    Console.WriteLine(
                        "1 - Земля\n" +
                        "2 - Стена\n" +
                        "3 - Вода\n" +
                        "4 - Лава\n");
                    int cellType;
                    while (true)
                    {
                        cellType = Convert.ToInt32(Console.ReadLine());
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
                        Console.WriteLine("Введите координату X: ");
                        xPl = Convert.ToInt32(Console.ReadLine());
                        if (xPl > 0 && xPl<= newMap.GetWidth())
                        {
                            break;
                        }
                        Console.WriteLine("Введите число от 1 до 10!");
                    }
                    while (true)
                    {
                        Console.WriteLine("Введите координату Y: ");
                        yPl = Convert.ToInt32(Console.ReadLine());
                        if (yPl > 0 && yPl <= newMap.GetHeight())
                        {
                            newMap.PlayerCell(xPl - 1, yPl - 1);
                            Console.WriteLine("Игрок перемещён!");
                            Console.WriteLine(newMap.ShowMap());
                            break;
                        }
                        Console.WriteLine("Введите число от 1 до 6!");
                    }
                    break;
                case 4:
                    newMap.Snapshot();
                    Console.WriteLine("Снимок создан!");
                    break;
                case 5:
                    if (newMap.Recovery() == true)
                    {
                        Console.WriteLine("Снимок восстановлен!");
                        Console.WriteLine(newMap.ShowMap());
                        break;
                    }
                    else Console.WriteLine("Снимок ещё не создан!");
                    break;
                case 0:
                    return;
            }
        }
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
class Map
{
    string[] lines = File.ReadAllLines("map.txt");
    int width;
    int height;
    string lineSnapshot;
    Cell[,] cells;
    Player player;
    Player playerSnapshot;

    public Map()
    {
        string[] size = lines[0].Split("|");
        width = Convert.ToInt32(size[0]);
        height = Convert.ToInt32(size[1]);
        cells = new Cell[width, height];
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
            string[] lineInterim=lineSnapshot.Split("\n");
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
        switch (Type)
        {
            case 1:
                cells[x, y].Type = '.';
                break;
            case 2:
                cells[x, y].Type = '#';
                break;
            case 3:
                cells[x, y].Type = '~';
                break;
            case 4:
                cells[x, y].Type = '^';
                break;
        }
    }
    public void PlayerCell(int x,int y)
    {
        player.Position.X= x;
        player.Position.Y= y;
    }
    public void FillMap()
    {
        for (int i=0;i< height; i++)
        {
            for (int j=0;j< width; j++)
            {
                cells[j, i].Type = lines[i + 1][j];
                //сначала находим в cells нужную клетку по индексу а потом обращаемся к ней
                //сначала находим нужнкю строчку потом нужный эл из этой строчки
                if (cells[j, i].Type=='P')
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
                if (i==player.Position.Y && j== player.Position.X)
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

