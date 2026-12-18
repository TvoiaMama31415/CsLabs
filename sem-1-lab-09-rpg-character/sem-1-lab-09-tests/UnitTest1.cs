using System.Text;

class Program
{
    static void Main()
    {
        Player player;

        try
        {
            player = LoadPlayer();
        }
        catch (Exception ex) when (ex is IOException ||
                                   ex is ArgumentException ||
                                   ex is UnauthorizedAccessException)
        {
            Console.WriteLine(ex.Message);
            return;
        }

        while (true)
        {
            Console.WriteLine(
                "1 - Показать информацию о персонаже\n" +
                "2 - Получить урон\n" +
                "3 - Восстановить здоровье\n" +
                "4 - Получить опыт\n" +
                "5 - Получить золото\n" +
                "6 - Потратить золото\n" +
                "7 - Повысить уровень\n" +
                "8 - Добавить предмет\n" +
                "9 - Удалить предмет\n" +
                "10 - Показать инвентарь\n" +
                "0 - Выход");

            if (!ReadInt("Выберите команду:", out int command))
            {
                return;
            }

            switch (command)
            {
                case 1:
                    Console.WriteLine(player.GetInfo());
                    break;

                case 2:
                    if (!TakeDamage(player))
                    {
                        return;
                    }
                    break;

                case 3:
                    if (!RestoreHealth(player))
                    {
                        return;
                    }
                    break;

                case 4:
                    if (!GainExperience(player))
                    {
                        return;
                    }
                    break;

                case 5:
                    if (!GainGold(player))
                    {
                        return;
                    }
                    break;

                case 6:
                    if (!SpendGold(player))
                    {
                        return;
                    }
                    break;

                case 7:
                    if (!GainLevel(player))
                    {
                        return;
                    }
                    break;

                case 8:
                case 9:
                    if (!ChangeInventory(player, command == 8))
                    {
                        return;
                    }
                    break;

                case 10:
                    Console.WriteLine(player.GetInventoryInfo());
                    break;

                case 0:
                    return;

                default:
                    Console.WriteLine("Неизвестная команда!");
                    break;
            }
        }
    }

    private static bool ChangeInventory(Player player, bool add)
    {
        Console.WriteLine("Введите название предмета:");
        string? item = Console.ReadLine();

        if (item is null || !ReadInt("Введите количество:", out int count))
        {
            return false;
        }

        try
        {
            if (add)
            {
                player.AddItem(item, count);
                Console.WriteLine("Предмет добавлен!");
            }
            else
            {
                player.RemoveItem(item, count);
                Console.WriteLine("Предмет удалён!");
            }
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine(ex.Message);
        }

        return true;
    }

    private static Player LoadPlayer()
    {
        string fileContent = File.ReadAllText("character.txt");
        string[] characterFields = fileContent.Split('|');

        if (characterFields.Length != 8)
        {
            throw new ArgumentException(
                "Файл персонажа должен содержать 8 полей!");
        }

        string name = characterFields[0];
        string characterClass = characterFields[1];

        int maxHealth = ParseIntField(
            characterFields[2], "Максимальное здоровье");

        int level = ParseIntField(
            characterFields[3], "Уровень");

        int experience = ParseIntField(
            characterFields[4], "Опыт");

        if (!long.TryParse(characterFields[5], out long gold))
        {
            throw new ArgumentException(
                "Некорректное значение поля «Золото»!");
        }

        int strength = ParseIntField(
            characterFields[6], "Сила");

        int defense = ParseIntField(
            characterFields[7], "Защита");

        return new Player(
            name, characterClass, maxHealth, level,
            experience, gold, strength, defense);
    }

    private static int ParseIntField(string value, string fieldName)
    {
        if (!int.TryParse(value, out int number))
        {
            throw new ArgumentException(
                $"Некорректное значение поля «{fieldName}»!");
        }

        return number;
    }

    private static bool TakeDamage(Player player)
    {
        if (!ReadInt("Сколько урона было получено?", out int damage))
        {
            return false;
        }

        if (player.TakeDamage(damage))
        {
            Console.WriteLine("Урон получен");
            Console.WriteLine($"Здоровье равно: {player.Health}");
        }
        else
        {
            Console.WriteLine("Число не должно быть отрицательным!");
        }

        return true;
    }

    private static bool RestoreHealth(Player player)
    {
        if (!ReadInt(
            "Сколько здоровья нужно восстановить?", out int health))
        {
            return false;
        }

        if (player.RestoreHealth(health))
        {
            Console.WriteLine("Здоровье восстановлено");
            Console.WriteLine($"Здоровье равно: {player.Health}");
        }
        else
        {
            Console.WriteLine(
                "Число не должно быть отрицательным или больше максимально допустимого значения!");
        }

        return true;
    }

    private static bool GainExperience(Player player)
    {
        if (!ReadInt(
            "Сколько опыта было получено?", out int experience))
        {
            return false;
        }

        if (player.GainExperience(experience))
        {
            Console.WriteLine("Опыт получен!");
            Console.WriteLine($"Количество опыта: {player.Experience}");
        }
        else
        {
            Console.WriteLine(
                "Число не должно быть отрицательным или больше максимально допустимого значения!");
        }

        return true;
    }

    private static bool GainGold(Player player)
    {
        if (!ReadLong("Сколько золота было получено?", out long gold))
        {
            return false;
        }

        if (player.GainGold(gold))
        {
            Console.WriteLine("Золото получено");
            Console.WriteLine($"На данный момент золота: {player.Gold}");
        }
        else
        {
            Console.WriteLine(
                "Число не должно быть отрицательным или больше максимально допустимого значения!");
        }

        return true;
    }

    private static bool SpendGold(Player player)
    {
        if (!ReadLong("Сколько золота было потрачено?", out long gold))
        {
            return false;
        }

        if (player.SpendGold(gold))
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

        return true;
    }

    private static bool GainLevel(Player player)
    {
        if (!ReadInt("Насколько был повышен уровень?", out int level))
        {
            return false;
        }

        if (player.GainLevel(level))
        {
            Console.WriteLine("Уровень повышен");
            Console.WriteLine($"Уровень равен: {player.Level}");
        }
        else
        {
            Console.WriteLine(
                "Число не должно быть отрицательным или больше максимально допустимого значения!");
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

    private static bool ReadLong(string message, out long number)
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

            if (long.TryParse(input, out number))
            {
                return true;
            }

            Console.WriteLine("Введите целое число!");
        }
    }
}

public class Player
{
    private readonly Dictionary<string, int> _inventory =
        new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

    private readonly string _name;
    private readonly string _class;

    private int _health;
    public int Health => _health;

    private readonly int _maxHealth;
    public int MaxHealth => _maxHealth;

    private int _level;
    public int Level => _level;

    private int _experience;
    public int Experience => _experience;

    private long _gold;
    public long Gold => _gold;

    private readonly int _strength;
    private readonly int _defense;

    public Player(
        string name, string characterClass,
        int maxHealth, int level, int experience,
        long gold, int strength, int defense)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Имя не может быть пустым!");
        }

        if (string.IsNullOrWhiteSpace(characterClass))
        {
            throw new ArgumentException("Класс не может быть пустым!");
        }

        if (maxHealth <= 0)
        {
            throw new ArgumentException(
                "Здоровье должно быть положительным!");
        }

        if (experience < 0)
        {
            throw new ArgumentException(
                "Количество опыта не должно быть отрицательным!");
        }

        if (gold < 0)
        {
            throw new ArgumentException(
                "Количество золота не должно быть отрицательным!");
        }

        if (level < 0)
        {
            throw new ArgumentException(
                "Уровень не должен быть отрицательным!");
        }

        if (strength < 0)
        {
            throw new ArgumentException(
                "Сила не должна быть отрицательной!");
        }

        if (defense < 0)
        {
            throw new ArgumentException(
                "Защита не должна быть отрицательной!");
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

    public void AddItem(string item, int count = 1)
    {
        ValidateItem(item, count);
        item = item.Trim();
        _inventory.TryGetValue(item, out int currentCount);

        if (count > int.MaxValue - currentCount)
        {
            throw new InvalidOperationException("Слишком много предметов!");
        }

        _inventory[item] = currentCount + count;
    }

    public void RemoveItem(string item, int count = 1)
    {
        ValidateItem(item, count);
        item = item.Trim();

        if (!_inventory.TryGetValue(item, out int currentCount) ||
            count > currentCount)
        {
            throw new InvalidOperationException("Недостаточно предметов!");
        }

        if (count == currentCount)
        {
            _inventory.Remove(item);
        }
        else
        {
            _inventory[item] = currentCount - count;
        }
    }

    private static void ValidateItem(string item, int count)
    {
        if (string.IsNullOrWhiteSpace(item) || count <= 0)
        {
            throw new InvalidOperationException(
                "Название должно быть непустым, а количество положительным!");
        }
    }

    public string GetInventoryInfo()
    {
        if (_inventory.Count == 0)
        {
            return "Инвентарь пуст";
        }

        StringBuilder result = new StringBuilder();

        foreach (var item in _inventory)
        {
            result.AppendLine($"{item.Key} x{item.Value}");
        }

        return result.ToString();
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

        _health = Math.Max(0, _health - damage);

        return true;
    }

    public bool RestoreHealth(int restore)
    {
        if (restore < 0 || restore > int.MaxValue - _health)
        {
            return false;
        }

        _health = Math.Min(MaxHealth, _health + restore);

        return true;
    }

    public bool GainExperience(int experience)
    {
        if (experience < 0 ||
            experience > int.MaxValue - _experience)
        {
            return false;
        }

        _experience += experience;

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
