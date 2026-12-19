class Program
{
    static void Main()
    {
        Character character;

        try
        {
            character = Character.Load("character.txt");
        }
        catch (Exception ex) when (
            ex is IOException ||
            ex is ArgumentException ||
            ex is FormatException ||
            ex is UnauthorizedAccessException)
        {
            Console.WriteLine(ex.Message);
            return;
        }

        while (true)
        {
            Console.WriteLine(
                """
                1 - Показать информацию о персонаже
                2 - Получить урон
                3 - Восстановить здоровье
                4 - Получить опыт
                5 - Получить золото
                6 - Потратить золото
                7 - Повысить уровень
                8 - Добавить предмет
                9 - Удалить предмет
                10 - Показать инвентарь
                0 - Выход
                """);

            try
            {
                int command = ReadInt("Выберите команду:");

                switch (command)
                {
                    case 1:
                        Console.WriteLine(character.GetInfo());
                        break;

                    case 2:
                        TakeDamage(character);
                        break;

                    case 3:
                        RestoreHealth(character);
                        break;

                    case 4:
                        GainExperience(character);
                        break;

                    case 5:
                        GainGold(character);
                        break;

                    case 6:
                        SpendGold(character);
                        break;

                    case 7:
                        character.LevelUp();
                        Console.WriteLine(
                            $"Уровень повышен: {character.Level}");
                        break;

                    case 8:
                        character.AddItem(
                            ReadText("Введите название предмета:"));

                        Console.WriteLine("Предмет добавлен.");
                        break;

                    case 9:
                        character.RemoveItem(
                            ReadText("Введите название предмета:"));

                        Console.WriteLine("Предмет удалён.");
                        break;

                    case 10:
                        ShowInventory(character);
                        break;

                    case 0:
                        return;

                    default:
                        Console.WriteLine("Неизвестная команда.");
                        break;
                }
            }
            catch (EndOfStreamException)
            {
                return;
            }
            catch (Exception ex) when (
                ex is ArgumentException ||
                ex is InvalidOperationException ||
                ex is FormatException ||
                ex is OverflowException)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }

    private static void TakeDamage(Character character)
    {
        int damage = ReadInt("Сколько урона было получено?");

        character.TakeDamage(damage);

        Console.WriteLine($"Здоровье: {character.Health}");
    }

    private static void RestoreHealth(Character character)
    {
        int health = ReadInt("Сколько здоровья восстановить?");

        character.Heal(health);

        Console.WriteLine($"Здоровье: {character.Health}");
    }

    private static void GainExperience(Character character)
    {
        int experience = ReadInt("Сколько опыта получено?");

        character.GainExperience(experience);

        Console.WriteLine($"Опыт: {character.Experience}");
    }

    private static void GainGold(Character character)
    {
        int gold = ReadInt("Сколько золота получено?");

        character.GainGold(gold);

        Console.WriteLine($"Золото: {character.Gold}");
    }

    private static void SpendGold(Character character)
    {
        int gold = ReadInt("Сколько золота потрачено?");

        character.SpendGold(gold);

        Console.WriteLine($"Золото: {character.Gold}");
    }

    private static void ShowInventory(Character character)
    {
        if (character.Inventory.Count == 0)
        {
            Console.WriteLine("Инвентарь пуст.");
            return;
        }

        foreach (string item in character.Inventory)
        {
            Console.WriteLine(item);
        }
    }

    private static string ReadText(string message)
    {
        Console.WriteLine(message);

        return Console.ReadLine()
            ?? throw new EndOfStreamException();
    }

    private static int ReadInt(string message)
    {
        string input = ReadText(message);

        if (!int.TryParse(input, out int number))
        {
            throw new FormatException("Введите целое число.");
        }

        return number;
    }
}

public class Character
{
    private readonly string _name;
    private readonly string _characterClass;
    private readonly int _maxHealth;

    private int _health;
    private int _level;
    private int _experience;
    private int _gold;

    private readonly int _strength;
    private readonly int _defense;

    private readonly List<string> _inventory =
        new List<string>();

    public string Name => _name;
    public string CharacterClass => _characterClass;
    public int MaxHealth => _maxHealth;
    public int Health => _health;
    public int Level => _level;
    public int Experience => _experience;
    public int Gold => _gold;
    public int Strength => _strength;
    public int Defense => _defense;

    public IReadOnlyList<string> Inventory =>
        _inventory.AsReadOnly();

    public Character(string name, int maxHealth)
        : this(name, "Не выбран", maxHealth, 1, 0, 0, 0, 0)
    {
    }

    public Character(
        string name, string characterClass,
        int maxHealth, int level, int experience,
        int gold, int strength, int defense)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException(
                "Имя не может быть пустым.");
        }

        if (string.IsNullOrWhiteSpace(characterClass))
        {
            throw new ArgumentException(
                "Класс не может быть пустым.");
        }

        if (maxHealth <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(maxHealth), "Здоровье должно быть положительным.");
        }

        if (level < 1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(level), "Уровень должен быть не меньше 1.");
        }

        CheckAmount(experience, nameof(experience));
        CheckAmount(gold, nameof(gold));
        CheckAmount(strength, nameof(strength));
        CheckAmount(defense, nameof(defense));

        _name = name;
        _characterClass = characterClass;
        _maxHealth = maxHealth;
        _health = maxHealth;
        _level = level;
        _experience = experience;
        _gold = gold;
        _strength = strength;
        _defense = defense;
    }

    private static void CheckAmount(int amount, string name)
    {
        if (amount < 0)
        {
            throw new ArgumentOutOfRangeException(
                name, "Число не может быть отрицательным.");
        }
    }

    public void TakeDamage(int damage)
    {
        CheckAmount(damage, nameof(damage));

        _health = Math.Max(0, _health - damage);
    }

    public void Heal(int amount)
    {
        CheckAmount(amount, nameof(amount));

        int actualHeal = Math.Min(amount, MaxHealth - _health);

        _health += actualHeal;
    }

    public void GainExperience(int amount)
    {
        CheckAmount(amount, nameof(amount));

        _experience = checked(_experience + amount);
    }

    public void GainGold(int amount)
    {
        CheckAmount(amount, nameof(amount));

        _gold = checked(_gold + amount);
    }

    public void SpendGold(int amount)
    {
        CheckAmount(amount, nameof(amount));

        if (amount > _gold)
        {
            throw new InvalidOperationException(
                "Недостаточно золота.");
        }

        _gold -= amount;
    }

    public void LevelUp()
    {
        _level = checked(_level + 1);
    }

    public string GetInfo()
    {
        return $"Имя: {Name}\n" +
               $"Класс: {CharacterClass}\n" +
               $"Здоровье: {Health}\n" +
               $"Максимальное здоровье: {MaxHealth}\n" +
               $"Уровень: {Level}\n" +
               $"Опыт: {Experience}\n" +
               $"Золото: {Gold}\n" +
               $"Сила: {Strength}\n" +
               $"Защита: {Defense}";
    }

    public static Character Load(string path)
    {
        if (!Path.IsPathRooted(path) && !File.Exists(path))
        {
            path = Path.Combine(AppContext.BaseDirectory, path);
        }

        string text = File.ReadAllText(path);
        string[] fields = text.Split('|');

        if (fields.Length != 8)
        {
            throw new FormatException(
                "Файл персонажа должен содержать 8 полей.");
        }

        return new Character(
            fields[0],
            fields[1],
            ParseField(fields[2], "Здоровье"),
            ParseField(fields[3], "Уровень"),
            ParseField(fields[4], "Опыт"),
            ParseField(fields[5], "Золото"),
            ParseField(fields[6], "Сила"),
            ParseField(fields[7], "Защита"));
    }

    private static int ParseField(string text, string fieldName)
    {
        if (!int.TryParse(text, out int number))
        {
            throw new FormatException(
                $"Некорректное значение поля: {fieldName}");
        }

        return number;
    }

    // Дополнительное задание

    public void AddItem(string item)
    {
        if (string.IsNullOrWhiteSpace(item))
        {
            throw new InvalidOperationException(
                "Название предмета не может быть пустым.");
        }

        if (_inventory.Contains(item))
        {
            throw new InvalidOperationException(
                "Такой предмет уже есть в инвентаре.");
        }

        _inventory.Add(item);
    }

    public void RemoveItem(string item)
    {
        if (!_inventory.Remove(item))
        {
            throw new InvalidOperationException(
                "Предмет не найден в инвентаре.");
        }
    }
}