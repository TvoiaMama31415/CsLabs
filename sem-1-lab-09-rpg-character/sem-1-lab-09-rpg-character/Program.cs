using System.Numerics;
using System.Security.Cryptography.X509Certificates;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

class Program
{
    static void Main()
    {
        string readFile = File.ReadAllText("character.txt");
        string[] text = readFile.Split('|');
        Player player;
        try
        {
            player = new Player(text[0], text[1],
            Convert.ToInt32(text[2]), Convert.ToInt32(text[3]),
            Convert.ToInt32(text[4]), Convert.ToInt64(text[5]),
            Convert.ToInt32(text[6]), Convert.ToInt32(text[7]));
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
            return;
        }
        while (true)
        {
            Console.WriteLine("1 - Показать информацию о персонаже\r\n" +
                "2 - Получить урон\r\n" +
                "3 - Восстановить здоровье\r\n" +
                "4 - Получить опыт\r\n" +
                "5 - Получить золото\r\n" +
                "6 - Потратить золото\r\n" +
                "7 - Повысить уровень\r\n" +
                "0 - Выход\r\n");
            bool chek = int.TryParse(Console.ReadLine(), out int number);
            if (chek == false)
            {
                Console.WriteLine("Введите целое число!");
                continue;
                // возвращается к тому while внутри которго находится
            }
            try
            {
                switch (number)
                {
                    case 1:
                        Console.WriteLine(player.GetInfo());
                        break;

                    case 2:
                        int damage = ReadInt("Сколько урона было получено?");
                        bool success = player.TakeDamage(damage);

                        if (success)
                        {
                            Console.WriteLine("Урон получен");
                            Console.WriteLine($"Здоровье равно: {player.Health}");
                        }
                        else
                        {
                            Console.WriteLine("Число не должно быть отрицательным");
                        }
                        break;

                    case 3:
                        int health = ReadInt("Сколько здоровья нужно восстановить?");
                        bool restoreSuccess = player.RestoreHealth(health);

                        if (restoreSuccess)
                        {
                            Console.WriteLine("Здоровье восстановлено");
                            Console.WriteLine($"Здоровье равно: {player.Health}");
                        }
                        else
                        {
                            Console.WriteLine("Число не должно быть отрицательным или больше максимально допустимого значения!");
                        }
                        break;

                    case 4:
                        int exp = ReadInt("Сколько опыта было получено?");
                        bool expSuccess = player.GainExperience(exp);

                        if (expSuccess)
                        {
                            Console.WriteLine("Опыт получен!");
                            Console.WriteLine($"Количество опыта: {player.Experience}");
                        }
                        else
                        {
                            Console.WriteLine("Число не должно быть отрицательным или больше максимально допустимого значения!");
                        }
                        break;

                    case 5:
                        {
                            long gold = ReadLong("Сколько золота было получено?");
                            bool goldSuccess = player.GainGold(gold);

                            if (goldSuccess)
                            {
                                Console.WriteLine("Золото получено");
                                Console.WriteLine($"На данный момент золота: {player.Gold}");
                            }
                            else
                            {
                                Console.WriteLine("Число не должно быть отрицательным или больше максимально допустимого значения!");
                            }
                            break;
                        }

                    case 6:
                        {
                            long gold = ReadLong("Сколько золота было потрачено?");
                            bool spend = player.SpendGold(gold);

                            if (spend)
                            {
                                Console.WriteLine("Золото потрачено");
                                Console.WriteLine($"На данный момент золота: {player.Gold}");
                            }
                            else if (gold < 0)
                            {
                                Console.WriteLine("Число не должно быть отрицательным!");
                            }
                            else
                            {
                                Console.WriteLine("У вас недостаточно золота!");
                            }
                            break;
                        }

                    case 7:
                        int level = ReadInt("Насколько был повышен уровень?");
                        bool levelSuccess = player.GainLevel(level);

                        if (levelSuccess)
                        {
                            Console.WriteLine("Уровень повышен");
                            Console.WriteLine($"Уровень равен: {player.Level}");
                        }
                        else
                        {
                            Console.WriteLine("Число не должно быть отрицательным или больше максимально допустимого значения!");
                        }
                        break;

                    case 0:
                        return;

                    default:
                        Console.WriteLine("Неизвестная команда!");
                        break;
                }
            }
            catch (FormatException ex)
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

    private static long ReadLong(string message)
    {
        Console.WriteLine(message);

        if (long.TryParse(Console.ReadLine(), out long number))
        {
            return number;
        }

        throw new FormatException("Введите целое число!");
    }

}
//private — из Main не можешь изменить или прочитать, но внутри методов можешь
//readonly — изменить впринципе нельзя
public class Player
{
    readonly string _name;
    readonly string _class;
    private int _health;
    public int Health
    {
        get { return _health; }
    }
    // свойство тож самой что и =
    // позволяет выводить private переменную
    readonly int _maxHealth;
    public int MaxHealth => _maxHealth;
    private int _level;
    public int Level => _level;
    private int _experience;
    public int Experience => _experience;

    private long _gold;
    public long Gold => _gold;
    readonly int _strength;
    readonly int _defense;
    private int _elsSpecifications;

    public Player(string name, string characterClass, int maxHealth, int level, int experience, long gold, int strength, int defense)
    {
        // если null/" "/"" то true
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Имя не может быть пустым!");
        }
        // Если условие выполняется, создаётся объект ArgumentException.
        // Переданный текст сохраняется в объекте и доступен через свойство Message.
        // throw прерывает выполнение конструктора.
        // Программа ищет ближайший подходящий catch.
        // Переменная ex получает ссылку на выброшенный объект исключения.
        if (string.IsNullOrWhiteSpace(characterClass))
        {
            throw new ArgumentException("Класс не может быть пустым!");
        }
        if (maxHealth <= 0)
        {
            throw new ArgumentException("Здоровье должно быть положительным");
        }
        if (experience < 0)
        {
            throw new ArgumentException("Количество опыта не должно быть отрицательным");
        }
        if (gold < 0)
        {
            throw new ArgumentException("Количество золота не должно быть отрицательным");
        }
        if (level < 0)
        {
            throw new ArgumentException("Уровень не должен быть отрицательным");
        }
        if (strength < 0)
        {
            throw new ArgumentException("Сила не должна быть отрицательной");
        }
        if (defense < 0)
        {
            throw new ArgumentException("Защита не должна быть отрицательной");
        }
        _name = name;
        _class = characterClass;
        _maxHealth = maxHealth;
        _health = maxHealth;
        _level = level;
        _experience = experience;
        _gold = gold;
        _strength = strength;
        _defense = defense;
    }
    public string GetInfo()
    {
        return $"Имя: {_name}\n" +
                $"Класс: {_class}\n" +
                $"Здоровье: {_health}\n" +
                $"Максимальное здоровье: {MaxHealth}\n" +
                $"Уровень: {_level}\n" +
                $"Опыт: {_experience}\n" +
                $"Золото: {_gold}\n" +
                $"Сила: {_strength}\n" +
                $"Защита: {_defense}";
    }
    public bool TakeDamage(int damage)
    {
        if (damage < 0)
        {
            return false;
        }
        _health -= damage;
        if (_health < 0)
        {
            _health = 0;
        }
        return true;

    }
    public bool RestoreHealth(int restore)
    {
        if (restore < 0 || restore > int.MaxValue - _health)
        {
            return false;
        }
        _health += restore;
        if (_health > MaxHealth)
        {
            _health = MaxHealth;
        }
        return true;
    }
    public bool GainExperience(int exp)
    {
        if (exp < 0 || exp > int.MaxValue - _experience)
        {
            return false;
        }
        _experience += exp;
        return true;
    }
    public bool GainLevel(int level)
    {
        if (level < 0 || level > int.MaxValue - _level)
        {
            return false;
        }
        _level += level;
        return true;
    }
    public bool GainGold(long gold)
    {
        if (gold < 0 || gold > long.MaxValue - _gold)
        {
            return false;
        }
        _gold += gold;
        return true;
    }
    public bool SpendGold(long gold)
    {
        if (gold < 0 || gold > _gold)
        {
            return false;
        }
        _gold -= gold;
        return true;
    }

}
