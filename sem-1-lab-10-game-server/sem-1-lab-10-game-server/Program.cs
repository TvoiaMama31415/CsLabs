using System.ComponentModel.DataAnnotations;
using System.Numerics;
using System.Diagnostics;
class Program
{
    static void Main()
    {
        ///
        Server server = new Server();
        string[] lines = File.ReadAllLines("players.csv");

        foreach (string line in lines)
        {
            string[] parts = line.Split('|');
            try
            {
                Player player = new Player(parts[0], Convert.ToInt32(parts[1]), Convert.ToInt32(parts[2]), Convert.ToBoolean(parts[3]));
                server.AddPlayer(player);
            }
            catch (ArgumentOutOfRangeException)
            {
                Console.WriteLine("Некорректные характеристики игрока!");
            }
        }
        while(true)
        {
            Console.WriteLine(
                """
                1 - Подключить игрока
                2 - Отключить игрока
                3 - Показать всех игроков
                4 - Найти игрока
                5 - Изменить характеристики
                6 - Показать информацию
                7 - Исследование производительности
                0 - Выход
                """);
            bool isValidCommand = int.TryParse(Console.ReadLine(), out int command);
            if (isValidCommand == false)
            {
                Console.WriteLine("Введите число!");
                continue;
            }
            switch (command)
            {
                case 1:
                    {
                        Console.WriteLine("Введите логин:");
                        string login = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(login))
                        {
                            Console.WriteLine("Логин не должен быть пустым");
                            break;
                        }
                        if (server.FindPlayer(login))
                        {
                            Console.WriteLine("Вы онлайн");
                        }
                        else Console.WriteLine("Создан новый аккаунт. Вы успешно подключены");
                        break;
                    }
                case 2:
                    {
                        Console.WriteLine("Введите логин:");
                        string login = Console.ReadLine();
                        if (server.DisablePlayer(login))
                        {
                            Console.WriteLine("Вы отключены");
                        }
                        else Console.WriteLine("Аккаунт не найден");
                        break;
                    }
                case 3:
                    foreach(Player player in server.Players)
                    {
                        Console.WriteLine(server.GetInfo(player));
                    }
                    break;
                case 4:
                    {
                        Console.WriteLine("Введите логин");
                        string login = Console.ReadLine();
                        if (server.IsPlayerContain(login, out string info))
                        {
                            Console.WriteLine("Игрок найден");
                        }
                        else Console.WriteLine("Игрок не найден");
                        break; 
                    }
                case 5:
                    {
                        Console.WriteLine("Введите логин:");
                        string login = Console.ReadLine();
                        if (server.IsPlayerContain(login,out string info))
                        {
                            Console.WriteLine("1 - Изменить уровень\n" + "2 - Изменить здоровье\n");
                            bool isValidChoice = int.TryParse(Console.ReadLine(), out int choice);
                            if (isValidChoice)
                            {
                                switch (choice)
                                {
                                    case 1:
                                        Console.Write("Введите новый уровень: ");
                                        bool changelvl = int.TryParse(Console.ReadLine(), out int lvl);
                                        if (changelvl)
                                        {
                                            if(server.ChangeLevel(login, lvl))
                                            {
                                                Console.WriteLine("Уровень изменен");
                                            }
                                            else Console.WriteLine("Введите положительное число!");
                                        }
                                        else Console.WriteLine("Введите число!");
                                        break;
                                    case 2:
                                        Console.Write("Введите новое здоровье: ");
                                        bool changehealth = int.TryParse(Console.ReadLine(), out int health);
                                        if (changehealth)
                                        {
                                            if(server.ChangeHealth(login, health))
                                            {
                                                Console.WriteLine("Здоровье изменено");
                                            }
                                            else Console.WriteLine("Введите положительное число!");
                                        }
                                        else Console.WriteLine("Введите число!");
                                        break;
                                    default:
                                        Console.WriteLine("Неизвестная команда!");
                                        break;
                                }
                            }
                            else Console.WriteLine("Введите число!");
                        }
                        else Console.WriteLine("Пользователь не найден");
                        break;
                    }
                case 6:
                    {
                        Console.WriteLine("Введите логин");
                        string login = Console.ReadLine();
                        if (server.IsPlayerContain(login, out string info))
                        {
                            Console.WriteLine("Информация об игроке:");
                            Console.WriteLine(info);
                        }
                        else Console.WriteLine("Игрок не найден");
                        break;
                    }
                case 7:
                    {
                        Console.WriteLine("Введите логин:");
                        string login = Console.ReadLine();
                        //server.FindByList(login);
                        //server.FindByDictionary(login);
                        if (!server.FindByDictionary(login))
                        {
                            Console.WriteLine("Игрок не найден");
                            break;
                        }
                        Stopwatch stopwatch = Stopwatch.StartNew();
                        for (int i = 0; i < 10000; i++)
                        {
                            server.FindByList(login);
                        }
                        stopwatch.Stop();
                        Console.WriteLine($"Время поиска через список: {stopwatch.Elapsed.TotalMilliseconds} мс");
                        stopwatch.Restart(); //обнуляем
                        for (int i = 0; i < 10000; i++)
                        {
                            server.FindByDictionary(login);
                        }
                        stopwatch.Stop();
                        Console.WriteLine($"Время поиска через словарь: {stopwatch.Elapsed.TotalMilliseconds} мс"); break;
                    }
                case 0:
                    return;
                default:
                    Console.WriteLine("Неизвестная команда!");
                    break;
            }
        }
    }
}
public class Player
{
    private readonly string _login;
    public string Login => _login;
    // { get } можно читать
    // { set } можно записать 
    // { get; private set } читать и обр внутри класса
    private int _level;
    public int Level => _level;
    public bool LevelChange(int level)
    {
        if (level < 1)
        {
            return false;
        }

        _level = level;
        return true;
    }
    private int _health;
    public int Health => _health;
    public bool HealthChange(int health)
    {
        if (health < 0)
        {
            return false;
        }    
        _health = health;
        return true;
    }

    private bool _isOnline;
    public bool IsOnline => _isOnline;
    public void SetOnline(bool isOnline)
    {
        _isOnline = isOnline;
    }
    public Player(string login, int level, int health, bool isOnline)
    {
        if (string.IsNullOrWhiteSpace(login))
        {
            throw new ArgumentException("Логин не должен быть пустым!");
        }

        if (level < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(level));
        }

        if (health < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(health));
        }

        _login = login;
        _level = level;
        _health = health;
        _isOnline = isOnline;
    }
}
public class Server
{
    private readonly List<Player> _players = new List<Player>();

    public IReadOnlyList<Player> Players => _players.AsReadOnly();
    // IReadOnlyList интерфейс, который предоставляет возможность читать элементы списка, но не позволяет добавлять или удалять их через него.
    // AsReadOnly() создаёт доступную только для чтения оболочку над списком.
    private Dictionary<string, Player> _playersByLogin = new Dictionary<string, Player>();
    public string GetInfo(Player player) 
    {
        return ($"Логин: {player.Login}\n" +
            $"Уровень: {player.Level}\n" +
            $"Здоровье: {player.Health}\n" +
            $"Онлайн: {player.IsOnline}\n");
    } //case3
    public bool FindPlayer(string login)
    {
        if (_playersByLogin.ContainsKey(login))
        // проверяет есть ли login в _playersByLogin - true/false
        {
            Player player = _playersByLogin[login];
            player.SetOnline(true);
            return true;
        }
        else
        {
            Player player=new Player(login, 1, 100, true);
            AddPlayer(player);
            return false;
        }
    } //case1
    public bool DisablePlayer(string login)
    {
        if (_playersByLogin.ContainsKey(login))
        {
            Player player = _playersByLogin[login];
            player.SetOnline(false);
            return true;
        }
        else
        {
            return false;
        }
    } //case2
    public void AddPlayer(Player player)
    {
        if (string.IsNullOrWhiteSpace(player.Login))
        {
            return;
        }
        if (!_playersByLogin.ContainsKey(player.Login))
        {

            _players.Add(player);
            _playersByLogin.Add(player.Login, player);
        }

    }
    public bool IsPlayerContain(string login, out string info)
    {
        if (_playersByLogin.ContainsKey(login))
        {
            Player player = _playersByLogin[login];
            info = GetInfo(player);
            return true;
        }
        else
        {
            info = "";
            return false;
        }
    } //case4
    public bool ChangeLevel(string login, int level)
    {
        Player player = _playersByLogin[login];
        return player.LevelChange(level);
    } //case5
    public bool ChangeHealth(string login, int health)
    {
        Player player = _playersByLogin[login];
        return (player.HealthChange(health));
    } //case5
    public bool FindByList(string login) 
    {
        foreach (Player player in _players)
        {
            if (player.Login == login)
            {
                return true;
            }
        }
        return false;
    } //case7
    public bool FindByDictionary(string login) 
    {
        return (_playersByLogin.ContainsKey(login));
    } //case7
}

// NorthernFox:
// List — 1,2418 мс
// Dictionary — 1,0044 мс
// Dictionary быстрее в 1,24 раза.

// PixelMage:
// List — 2,7541 мс
// Dictionary — 1,5235 мс
// Dictionary быстрее в 1,81 раза.

// StoneWolf:
// List — 4,2328 мс
// Dictionary — 0,4661 мс
// Dictionary быстрее в 9,08 раза.

// RiverPilot:
// List — 1,4105 мс
// Dictionary — 0,3920 мс
// Dictionary быстрее в 3,60 раза.

// OldMiner:
// List — 1,3932 мс
// Dictionary — 0,2206 мс
// Dictionary быстрее в 6,32 раза.

// Среднее время поиска:
// List — 2,2065 мс
// Dictionary — 0,7213 мс


// поиск через словарь
// оказался в среднем в 3,06 раза быстрее поиска через список.