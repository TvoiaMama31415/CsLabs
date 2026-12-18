
using System.Diagnostics;

class Program
{
    private const int SearchRepetitions = 10000;

    static void Main()
    {
        Server server = new Server();

        if (!LoadPlayers(server))
        {
            return;
        }

        while (true)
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

            if (!ReadInt("Выберите команду:", out int command))
            {
                return;
            }

            switch (command)
            {
                case 1:
                    if (!ConnectPlayer(server))
                    {
                        return;
                    }
                    break;

                case 2:
                    if (!DisconnectPlayer(server))
                    {
                        return;
                    }
                    break;

                case 3:
                    ShowPlayers(server);
                    break;

                case 4:
                    if (!SearchPlayer(server))
                    {
                        return;
                    }
                    break;

                case 5:
                    if (!ChangeCharacteristics(server))
                    {
                        return;
                    }
                    break;

                case 6:
                    if (!ShowPlayerInfo(server))
                    {
                        return;
                    }
                    break;

                case 7:
                    if (!MeasurePerformance(server))
                    {
                        return;
                    }
                    break;

                case 0:
                    return;

                default:
                    Console.WriteLine("Неизвестная команда!");
                    break;
            }
        }
    }

    private static bool LoadPlayers(Server server)
    {
        string[] lines;

        try
        {
            lines = File.ReadAllLines("players.csv");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Ошибка чтения файла: {ex.Message}");
            return false;
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine("Нет доступа к файлу!");
            return false;
        }

        for (int i = 0; i < lines.Length; i++)
        {
            string[] playerFields = lines[i].Split('|');

            if (playerFields.Length != 4)
            {
                Console.WriteLine(
                    $"Строка {i + 1}: неверное количество полей!");
                continue;
            }

            string login = playerFields[0];

            if (string.IsNullOrWhiteSpace(login))
            {
                Console.WriteLine(
                    $"Строка {i + 1}: пустой логин!");
                continue;
            }

            if (!int.TryParse(playerFields[1], out int level) ||
                level < 1)
            {
                Console.WriteLine(
                    $"Строка {i + 1}: некорректный уровень!");
                continue;
            }

            if (!int.TryParse(playerFields[2], out int health) ||
                health < 0)
            {
                Console.WriteLine(
                    $"Строка {i + 1}: некорректное здоровье!");
                continue;
            }

            if (!bool.TryParse(playerFields[3], out bool isOnline))
            {
                Console.WriteLine(
                    $"Строка {i + 1}: некорректный статус!");
                continue;
            }

            if (server.FindByDictionary(login))
            {
                Console.WriteLine(
                    $"Строка {i + 1}: повторяющийся логин!");
                continue;
            }

            Player player = new Player(
                login, level, health, isOnline);

            server.AddPlayer(player);
        }

        return true;
    }

    private static bool ReadInt(string message, out int number)
    {
        while (true)
        {
            Console.WriteLine(message);
            string? input = Console.ReadLine();

            if (input is null)
            {
                number = 0;
                return false;
            }

            if (int.TryParse(input, out number))
            {
                return true;
            }

            Console.WriteLine("Введите целое число!");
        }
    }

    private static bool ReadLogin(out string login)
    {
        while (true)
        {
            Console.WriteLine("Введите логин:");
            string? input = Console.ReadLine();

            if (input is null)
            {
                login = "";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(input))
            {
                login = input;
                return true;
            }

            Console.WriteLine("Логин не должен быть пустым!");
        }
    }

    private static bool ConnectPlayer(Server server)
    {
        if (!ReadLogin(out string login))
        {
            return false;
        }

        if (server.ConnectPlayer(login))
        {
            Console.WriteLine("Вы онлайн");
        }
        else
        {
            Console.WriteLine(
                "Создан новый аккаунт. Вы успешно подключены");
        }

        return true;
    }

    private static bool DisconnectPlayer(Server server)
    {
        if (!ReadLogin(out string login))
        {
            return false;
        }

        if (server.DisconnectPlayer(login))
        {
            Console.WriteLine("Вы отключены");
        }
        else
        {
            Console.WriteLine("Аккаунт не найден");
        }

        return true;
    }

    private static void ShowPlayers(Server server)
    {
        foreach (Player player in server.Players)
        {
            Console.WriteLine(server.GetInfo(player));
        }
    }

    private static bool SearchPlayer(Server server)
    {
        if (!ReadLogin(out string login))
        {
            return false;
        }

        if (server.FindByDictionary(login))
        {
            Console.WriteLine("Игрок найден");
        }
        else
        {
            Console.WriteLine("Игрок не найден");
        }

        return true;
    }

    private static bool ShowPlayerInfo(Server server)
    {
        if (!ReadLogin(out string login))
        {
            return false;
        }

        if (server.TryGetPlayerInfo(login, out string info))
        {
            Console.WriteLine("Информация об игроке:");
            Console.WriteLine(info);
        }
        else
        {
            Console.WriteLine("Игрок не найден");
        }

        return true;
    }

    private static bool ChangeCharacteristics(Server server)
    {
        if (!ReadLogin(out string login))
        {
            return false;
        }

        if (!server.FindByDictionary(login))
        {
            Console.WriteLine("Игрок не найден");
            return true;
        }

        Console.WriteLine(
            """
            1 - Изменить уровень
            2 - Изменить здоровье
            """);

        if (!ReadInt("Выберите характеристику:", out int choice))
        {
            return false;
        }

        switch (choice)
        {
            case 1:
                return ReadCharacteristic(
                    server, login, true);

            case 2:
                return ReadCharacteristic(
                    server, login, false);

            default:
                Console.WriteLine("Неизвестная команда!");
                return true;
        }
    }

    private static bool ReadCharacteristic(
        Server server, string login, bool isLevel)
    {
        string message = isLevel
            ? "Введите новый уровень:"
            : "Введите новое здоровье:";

        while (ReadInt(message, out int value))
        {
            bool isChanged = isLevel
                ? server.ChangeLevel(login, value)
                : server.ChangeHealth(login, value);

            if (isChanged)
            {
                Console.WriteLine(isLevel
                    ? "Уровень изменён"
                    : "Здоровье изменено");

                return true;
            }

            Console.WriteLine(isLevel
                ? "Уровень должен быть не меньше 1!"
                : "Здоровье должно быть не меньше 0!");
        }

        return false;
    }

    private static bool MeasurePerformance(Server server)
    {
        if (!ReadLogin(out string login))
        {
            return false;
        }

        if (!server.FindByDictionary(login))
        {
            Console.WriteLine("Игрок не найден");
            return true;
        }

        // Прогрев обоих методов перед измерением.
        server.FindByList(login);
        server.FindByDictionary(login);

        Stopwatch stopwatch = Stopwatch.StartNew();

        for (int i = 0; i < SearchRepetitions; i++)
        {
            server.FindByList(login);
        }

        stopwatch.Stop();
        double listTime = stopwatch.Elapsed.TotalMilliseconds;

        stopwatch.Restart();

        for (int i = 0; i < SearchRepetitions; i++)
        {
            server.FindByDictionary(login);
        }

        stopwatch.Stop();
        double dictionaryTime = stopwatch.Elapsed.TotalMilliseconds;

        Console.WriteLine(
            $"Количество повторов: {SearchRepetitions}");

        Console.WriteLine(
            $"Время поиска через список: {listTime:F4} мс");

        Console.WriteLine(
            $"Время поиска через словарь: {dictionaryTime:F4} мс");

        return true;
    }
}

public class Player
{
    private readonly string _login;
    public string Login => _login;

    private int _level;
    public int Level => _level;

    private int _health;
    public int Health => _health;

    private bool _isOnline;
    public bool IsOnline => _isOnline;

    public Player(string login, int level, int health, bool isOnline)
    {
        if (string.IsNullOrWhiteSpace(login))
        {
            throw new ArgumentException(
                "Логин не должен быть пустым!");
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

    public bool ChangeLevel(int level)
    {
        if (level < 1)
        {
            return false;
        }

        _level = level;
        return true;
    }

    public bool ChangeHealth(int health)
    {
        if (health < 0)
        {
            return false;
        }

        _health = health;
        return true;
    }

    public void SetOnline(bool isOnline)
    {
        _isOnline = isOnline;
    }

    public bool LevelChange(int level)
    {
        return ChangeLevel(level);
    }

    public bool HealthChange(int health)
    {
        return ChangeHealth(health);
    }
}

public class Server
{
    private readonly List<Player> _players = new List<Player>();

    private readonly Dictionary<string, Player> _playersByLogin =
        new Dictionary<string, Player>();

    public IReadOnlyList<Player> Players { get; }

    public Server()
    {
        Players = _players.AsReadOnly();
    }

    public string GetInfo(Player player)
    {
        return $"Логин: {player.Login}\n" +
               $"Уровень: {player.Level}\n" +
               $"Здоровье: {player.Health}\n" +
               $"Онлайн: {player.IsOnline}\n";
    }

    public bool ConnectPlayer(string login)
    {
        if (string.IsNullOrWhiteSpace(login))
        {
            throw new ArgumentException(
                "Логин не должен быть пустым!");
        }

        if (_playersByLogin.TryGetValue(login, out Player? player))
        {
            player.SetOnline(true);
            return true;
        }

        Player newPlayer = new Player(login, 1, 100, true);
        AddPlayer(newPlayer);

        return false;
    }

    public bool DisconnectPlayer(string login)
    {
        if (string.IsNullOrWhiteSpace(login) ||
            !_playersByLogin.TryGetValue(login, out Player? player))
        {
            return false;
        }

        player.SetOnline(false);
        return true;
    }

    public void AddPlayer(Player player)
    {
        ArgumentNullException.ThrowIfNull(player);

        if (_playersByLogin.TryAdd(player.Login, player))
        {
            _players.Add(player);
        }
    }

    public bool TryGetPlayerInfo(string login, out string info)
    {
        if (!string.IsNullOrWhiteSpace(login) &&
            _playersByLogin.TryGetValue(login, out Player? player))
        {
            info = GetInfo(player);
            return true;
        }

        info = "";
        return false;
    }

    public bool ChangeLevel(string login, int level)
    {
        return !string.IsNullOrWhiteSpace(login) &&
               _playersByLogin.TryGetValue(login, out Player? player) &&
               player.ChangeLevel(level);
    }

    public bool ChangeHealth(string login, int health)
    {
        return !string.IsNullOrWhiteSpace(login) &&
               _playersByLogin.TryGetValue(login, out Player? player) &&
               player.ChangeHealth(health);
    }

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
    }

    public bool FindByDictionary(string login)
    {
        return login is not null &&
               _playersByLogin.ContainsKey(login);
    }

    public bool FindPlayer(string login)
    {
        return ConnectPlayer(login);
    }

    public bool DisablePlayer(string login)
    {
        return DisconnectPlayer(login);
    }

    public bool IsPlayerContain(string login, out string info)
    {
        return TryGetPlayerInfo(login, out info);
    }
}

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