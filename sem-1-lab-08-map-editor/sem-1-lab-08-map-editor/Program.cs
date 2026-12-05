using System.Runtime.ConstrainedExecution;

class Program
{
    static void Main()
    // . - земля
    // # - стена
    // W - вода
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
        
            int nomber = Convert.ToInt32(Console.ReadLine());
            switch (nomber)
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
                        if (xCell > 0 && xCell < 11)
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
                        if (yCell > 0 && yCell < 7)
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
                    int TypeCell;
                    while (true)
                    {
                        TypeCell = Convert.ToInt32(Console.ReadLine());
                        if (TypeCell > 0 && TypeCell < 5)
                        {
                            break;
                        }
                        Console.WriteLine("Введите число от 1 до 4!");
                    }
                    newMap.ChangeCell(xCell - 1, yCell - 1, TypeCell);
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
                        if (xPl > 0 && xPl<11)
                        {
                            break;
                        }
                        Console.WriteLine("Введите число от 1 до 10!");
                    }
                    while (true)
                    {
                        Console.WriteLine("Введите координату Y: ");
                        yPl = Convert.ToInt32(Console.ReadLine());
                        if (yPl > 0 && yPl < 7)
                        {
                            newMap.PlayerCell(xPl - 1, yPl - 1);
                            Console.WriteLine("Клетка изменена!");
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
                    newMap.recovery();
                    Console.WriteLine("Снимок восстановлен!");
                    Console.WriteLine(newMap.ShowMap());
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
    public Position position;
}
class Map
{
    string[] lines = File.ReadAllLines("map.txt");
    int width;
    int height;
    string lineSnapshot;
    Cell[,] cells;
    Player player;

    public Map()
    {
        string[] size = lines[0].Split("|");
        width = Convert.ToInt32(size[0]);
        height = Convert.ToInt32(size[1]);
        cells = new Cell[width, height];
        player.position.X = 5;
        player.position.Y = 3;
    }
    public void recovery()
    {
        string[] lineInterim=lineSnapshot.Split("\n");
        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < width; j++)
            {
                cells[j, i].Type = lineInterim[i][j];
                if (cells[j, i].Type == 'P')
                {
                    cells[j, i].Type = '.';
                    player.position.X = j;
                    player.position.Y = i;
                }
            }
        }
    }
    public void Snapshot()
    {
        lineSnapshot = "";
        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < width; j++)
            {
                if (j == player.position.X && i == player.position.Y)
                {
                    lineSnapshot += "P";
                }
                else lineSnapshot += cells[j,i].Type;
            }
            lineSnapshot += "\n";
        }
    }
    public void ChangeCell(int x, int y, int Tupe)
    {
        switch (Tupe)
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
        player.position.X= x;
        player.position.Y= y;
    }
    public void AnotherCell(int width, int height)
    {
        player.position.X = width;
        player.position.Y = height;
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
                if (i==player.position.Y && j== player.position.X)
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

