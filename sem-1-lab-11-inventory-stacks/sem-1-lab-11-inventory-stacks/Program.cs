using System.Text;

class Program
{
    static void Main()
    {
        Inventory inventory = new Inventory();

        try
        {
            LoadStacks(inventory);
        }
        catch (Exception ex) when (
            ex is IOException ||
            ex is UnauthorizedAccessException)
        {
            Console.WriteLine($"Ошибка загрузки: {ex.Message}");
        }

        while (true)
        {
            Console.WriteLine(
                """
                1 - Создать стопку
                2 - Объединить стопки
                3 - Разделить стопку
                4 - Сравнить стопки
                5 - Показать все стопки
                0 - Выход
                """);

            try
            {
                int command = ReadNumber("Выберите команду:");

                switch (command)
                {
                    case 1:
                        CreateStack(inventory);
                        break;

                    case 2:
                        MergeStacks(inventory);
                        break;

                    case 3:
                        SplitStack(inventory);
                        break;

                    case 4:
                        CompareStacks(inventory);
                        break;

                    case 5:
                        Console.WriteLine(inventory.GetInfo());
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
                ex is InvalidOperationException ||
                ex is ArgumentException ||
                ex is FormatException)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }

    private static void LoadStacks(Inventory inventory)
    {
        string path = Path.Combine(
            AppContext.BaseDirectory, "stacks.txt");

        string[] lines = File.ReadAllLines(path);

        foreach (string line in lines)
        {
            string[] parts = line.Split('|');

            if (parts.Length != 2 ||
                !int.TryParse(parts[1], out int count))
            {
                Console.WriteLine($"Некорректная строка: {line}");
                continue;
            }

            try
            {
                inventory.AddStack(new ItemStack(parts[0], count));
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }

    private static void CreateStack(Inventory inventory)
    {
        string name = ReadText("Введите название предмета:");
        int count = ReadNumber("Введите количество:");

        ItemStack stack = new ItemStack(name, count);

        inventory.AddStack(stack);

        Console.WriteLine("Предметы добавлены.");
    }

    private static void MergeStacks(Inventory inventory)
    {
        Console.WriteLine(inventory.GetInfo());

        int first = ReadNumber("Номер первой стопки:");
        int second = ReadNumber("Номер второй стопки:");

        if (inventory.MergeStacks(first, second))
        {
            Console.WriteLine("Стопки объединены.");
        }
        else
        {
            Console.WriteLine("Некорректные номера стопок.");
        }
    }

    private static void SplitStack(Inventory inventory)
    {
        Console.WriteLine(inventory.GetInfo());

        int number = ReadNumber("Введите номер стопки:");
        int parts = ReadNumber("На сколько частей разделить?");

        inventory.DivideStacks(number, parts);

        Console.WriteLine("Стопка разделена.");
    }

    private static void CompareStacks(Inventory inventory)
    {
        Console.WriteLine(inventory.GetInfo());

        int first = ReadNumber("Номер первой стопки:");
        int second = ReadNumber("Номер второй стопки:");

        ItemStack firstStack = inventory.FindStackForNumber(first);
        ItemStack secondStack = inventory.FindStackForNumber(second);

        Console.WriteLine(firstStack == secondStack
            ? "Стопки одинаковые."
            : "Стопки различаются.");
    }

    private static string ReadText(string message)
    {
        Console.WriteLine(message);

        return Console.ReadLine()
            ?? throw new EndOfStreamException();
    }

    private static int ReadNumber(string message)
    {
        string text = ReadText(message);

        if (!int.TryParse(text, out int number))
        {
            throw new FormatException("Введите целое число.");
        }

        return number;
    }
}

public class Inventory
{
    private readonly List<ItemStack> _stacks =
        new List<ItemStack>();

    public ItemStack FindStackForNumber(int stackNumber)
    {
        if (!IsValidNumber(stackNumber))
        {
            throw new InvalidOperationException(
                "Такой стопки не существует.");
        }

        return _stacks[stackNumber - 1];
    }

    private bool IsValidNumber(int number)
    {
        return number > 0 && number <= _stacks.Count;
    }

    public void AddStack(ItemStack stack)
    {
        ArgumentNullException.ThrowIfNull(stack);

        _stacks.AddRange(stack.SplitWithOverflow());
    }

    public string GetInfo()
    {
        if (_stacks.Count == 0)
        {
            return "Инвентарь пуст.";
        }

        StringBuilder result = new StringBuilder();

        for (int i = 0; i < _stacks.Count; i++)
        {
            result.AppendLine($"{i + 1}. {_stacks[i]}");
        }

        return result.ToString();
    }

    public bool MergeStacks(int stack1, int stack2)
    {
        if (!IsValidNumber(stack1) ||
            !IsValidNumber(stack2) ||
            stack1 == stack2)
        {
            return false;
        }

        ItemStack first = FindStackForNumber(stack1);
        ItemStack second = FindStackForNumber(stack2);

        ItemStack merged = first + second;

        List<ItemStack> result = merged.SplitWithOverflow();

        int firstIndex = Math.Min(stack1, stack2) - 1;
        int secondIndex = Math.Max(stack1, stack2) - 1;

        _stacks.RemoveAt(secondIndex);
        _stacks.RemoveAt(firstIndex);

        _stacks.InsertRange(firstIndex, result);

        return true;
    }

    public void DivideStacks(int stackNumber, int parts)
    {
        ItemStack stack = FindStackForNumber(stackNumber);

        List<ItemStack> result = stack.Split(parts);

        _stacks.RemoveAt(stackNumber - 1);
        _stacks.InsertRange(stackNumber - 1, result);
    }
}

public class ItemStack
{
    public string Item { get; }
    public int Count { get; }
    public int MaxCount { get; }

    public ItemStack(string item, int count)
    {
        if (string.IsNullOrWhiteSpace(item))
        {
            throw new ArgumentException(
                "Название не может быть пустым.");
        }

        if (count <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(count), "Количество должно быть положительным.");
        }

        Item = item;
        Count = count;
        MaxCount = GetMaxCount(item);
    }

    private static int GetMaxCount(string item)
    {
        switch (item.ToLowerInvariant())
        {
            case "факел":
            case "torch":
                return 99;

            default:
                return 999;
        }
    }

    public static ItemStack operator +(
        ItemStack first, ItemStack second)
    {
        if (first.Item != second.Item)
        {
            throw new InvalidOperationException(
                "Нельзя объединять разные предметы.");
        }

        long totalCount = (long)first.Count + second.Count;

        if (totalCount > int.MaxValue)
        {
            throw new InvalidOperationException(
                "Слишком большое количество предметов.");
        }

        return new ItemStack(first.Item, (int)totalCount);
    }

    public static ItemStack operator -(ItemStack stack, int count)
    {
        if (count <= 0 || count >= stack.Count)
        {
            throw new InvalidOperationException(
                "Нельзя уменьшить количество предметов.");
        }

        return new ItemStack(stack.Item, stack.Count - count);
    }

    public static bool operator ==(
        ItemStack? first, ItemStack? second)
    {
        if (ReferenceEquals(first, second))
        {
            return true;
        }

        if (first is null || second is null)
        {
            return false;
        }

        return first.Item == second.Item &&
               first.Count == second.Count;
    }

    public static bool operator !=(
        ItemStack? first, ItemStack? second)
    {
        return !(first == second);
    }

    public override bool Equals(object? obj)
    {
        return obj is ItemStack other && this == other;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Item, Count);
    }

    public override string ToString()
    {
        return $"{Item} x{Count}";
    }

    public List<ItemStack> Split(int parts)
    {
        if (parts <= 1 || parts > Count)
        {
            throw new InvalidOperationException(
                "Недопустимое количество частей.");
        }

        int count = Count / parts;
        int remainder = Count % parts;

        List<ItemStack> result = new List<ItemStack>();

        result.Add(new ItemStack(Item, count + remainder));

        for (int i = 1; i < parts; i++)
        {
            result.Add(new ItemStack(Item, count));
        }

        return result;
    }

    // Дополнительное задание

    public List<ItemStack> SplitWithOverflow()
    {
        List<ItemStack> result = new List<ItemStack>();

        int remaining = Count;

        while (remaining > 0)
        {
            int count = Math.Min(remaining, MaxCount);

            result.Add(new ItemStack(Item, count));

            remaining -= count;
        }

        return result;
    }
}