
using System;
using System.IO;
using System.Collections.Generic;

public class Character
{
    private readonly string name;
    private readonly int maxHealth;
    private readonly List<string> inventory = new();

    public string Name => name;
    public string CharacterClass { get; }
    public int MaxHealth => maxHealth;
    public int Health { get; private set; }
    public int Level { get; private set; }
    public int Experience { get; private set; }
    public int Gold { get; private set; }
    public int Strength { get; }
    public int Defense { get; }

    public IReadOnlyList<string> Inventory => inventory.AsReadOnly();

    public Character(string name, int maxHealth)
        : this(name, "Adventurer", maxHealth, 1, 0, 0, 0, 0)
    {
    }

    public Character(string name, string characterClass,
        int maxHealth, int level, int experience,
        int gold, int strength, int defense)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException(
                "Имя не может быть пустым.");

        if (string.IsNullOrWhiteSpace(characterClass))
            throw new ArgumentException(
                "Класс не может быть пустым.");

        if (maxHealth <= 0)
            throw new ArgumentOutOfRangeException(nameof(maxHealth));

        if (level < 1)
            throw new ArgumentOutOfRangeException(nameof(level));

        CheckAmount(experience);
        CheckAmount(gold);
        CheckAmount(strength);
        CheckAmount(defense);

        this.name = name;
        this.maxHealth = maxHealth;
        CharacterClass = characterClass;
        Health = maxHealth;
        Level = level;
        Experience = experience;
        Gold = gold;
        Strength = strength;
        Defense = defense;
    }

    private static void CheckAmount(int amount)
    {
        if (amount < 0)
            throw new ArgumentOutOfRangeException(nameof(amount),
                "Количество не может быть отрицательным.");
    }

    public void TakeDamage(int amount)
    {
        CheckAmount(amount);
        Health = Math.Max(0, Health - amount);
    }

    public void Heal(int amount)
    {
        CheckAmount(amount);
        Health = (int)Math.Min(MaxHealth, (long)Health + amount);
    }

    public void GainExperience(int amount)
    {
        CheckAmount(amount);
        Experience = checked(Experience + amount);
    }

    public void GainGold(int amount)
    {
        CheckAmount(amount);
        Gold = checked(Gold + amount);
    }

    public void SpendGold(int amount)
    {
        CheckAmount(amount);

        if (amount > Gold)
            throw new InvalidOperationException(
                "Недостаточно золота.");

        Gold -= amount;
    }

    public void LevelUp()
    {
        Level = checked(Level + 1);
    }

    // Дополнительное задание: инвентарь

    public void AddItem(string item)
    {
        if (string.IsNullOrWhiteSpace(item))
            throw new InvalidOperationException(
                "Название предмета пустое.");

        item = item.Trim();

        if (inventory.Contains(item))
            throw new InvalidOperationException(
                "Предмет уже есть в инвентаре.");

        inventory.Add(item);
    }

    public void RemoveItem(string item)
    {
        if (string.IsNullOrWhiteSpace(item) ||
            !inventory.Remove(item.Trim()))
        {
            throw new InvalidOperationException(
                "Предмет не найден.");
        }
    }

    public static Character Load(string path)
    {
        if (!Path.IsPathRooted(path) && !File.Exists(path))
            path = Path.Combine(AppContext.BaseDirectory, path);

        string[] data = File.ReadAllText(path)
            .TrimEnd('\r', '\n').Split('|');

        if (data.Length != 8)
            throw new FormatException(
                "Неверный формат файла персонажа.");

        return new Character(
            data[0],
            data[1],
            int.Parse(data[2]),
            int.Parse(data[3]),
            int.Parse(data[4]),
            int.Parse(data[5]),
            int.Parse(data[6]),
            int.Parse(data[7]));
    }

    public void ShowInfo()
    {
        Console.WriteLine("Имя: " + Name);
        Console.WriteLine("Класс: " + CharacterClass);
        Console.WriteLine("Уровень: " + Level);
        Console.WriteLine("Опыт: " + Experience);
        Console.WriteLine("Здоровье: " + Health + "/" + MaxHealth);
        Console.WriteLine("Золото: " + Gold);
        Console.WriteLine("Сила: " + Strength);
        Console.WriteLine("Защита: " + Defense);
    }

    public void ShowInventory()
    {
        if (inventory.Count == 0)
        {
            Console.WriteLine("Инвентарь пуст.");
            return;
        }

        Console.WriteLine("Инвентарь:");

        foreach (string item in inventory)
            Console.WriteLine("- " + item);
    }
}

public class Program
{
    public static void Main()
    {
        Character character;

        try
        {
            character = Character.Load("character.txt");
        }
        catch (Exception ex) when (
            ex is IOException ||
            ex is FormatException ||
            ex is ArgumentException ||
            ex is OverflowException ||
            ex is UnauthorizedAccessException)
        {
            Console.WriteLine("Ошибка загрузки: " + ex.Message);
            return;
        }

        while (true)
        {
            Console.WriteLine("\n1 - Показать информацию");
            Console.WriteLine("2 - Получить урон");
            Console.WriteLine("3 - Восстановить здоровье");
            Console.WriteLine("4 - Получить опыт");
            Console.WriteLine("5 - Получить золото");
            Console.WriteLine("6 - Потратить золото");
            Console.WriteLine("7 - Повысить уровень");
            Console.WriteLine("8 - Добавить предмет");
            Console.WriteLine("9 - Удалить предмет");
            Console.WriteLine("10 - Показать инвентарь");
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
                        character.ShowInfo();
                        break;

                    case "2":
                        character.TakeDamage(ReadInt("Урон: "));
                        Console.WriteLine(
                            "Здоровье: " + character.Health);
                        break;

                    case "3":
                        character.Heal(ReadInt("Лечение: "));
                        Console.WriteLine(
                            "Здоровье: " + character.Health);
                        break;

                    case "4":
                        character.GainExperience(ReadInt("Опыт: "));
                        Console.WriteLine(
                            "Опыт: " + character.Experience);
                        break;

                    case "5":
                        character.GainGold(ReadInt("Золото: "));
                        Console.WriteLine(
                            "Золото: " + character.Gold);
                        break;

                    case "6":
                        character.SpendGold(ReadInt("Стоимость: "));
                        Console.WriteLine(
                            "Золото: " + character.Gold);
                        break;

                    case "7":
                        character.LevelUp();
                        Console.WriteLine(
                            "Уровень: " + character.Level);
                        break;

                    case "8":
                        Console.Write("Название предмета: ");

                        character.AddItem(
                            Console.ReadLine() ?? "");

                        Console.WriteLine("Предмет добавлен.");
                        break;

                    case "9":
                        Console.Write("Название предмета: ");

                        character.RemoveItem(
                            Console.ReadLine() ?? "");

                        Console.WriteLine("Предмет удалён.");
                        break;

                    case "10":
                        character.ShowInventory();
                        break;

                    default:
                        Console.WriteLine("Неизвестная команда.");
                        break;
                }
            }
            catch (Exception ex) when (
                ex is ArgumentException ||
                ex is InvalidOperationException ||
                ex is OverflowException)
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
}
