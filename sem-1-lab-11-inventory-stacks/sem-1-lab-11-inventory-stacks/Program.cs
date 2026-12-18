
using System.Text;

class Program
{
    static void Main()
    {
        Inventory inventory = new Inventory();
        LoadStacks(inventory);

        while (true)
        {
            Console.WriteLine("""
                1 - Создать стопку
                2 - Объединить стопки
                3 - Разделить стопку
                4 - Сравнить стопки
                5 - Показать все стопки
                0 - Выход
                """);

            if (!int.TryParse(Console.ReadLine(), out int command))
            {
                Console.WriteLine("Введите число");
                continue;
            }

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
                    Console.WriteLine("Неизвестная команда");
                    break;
            }
        }
    }

    private static void LoadStacks(Inventory inventory)
    {
        if (!File.Exists("stacks.txt"))
        {
            Console.WriteLine("Файл stacks.txt не найден");
            return;
        }

        string[] lines = File.ReadAllLines("stacks.txt");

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
                ItemStack stack = new ItemStack(parts[0], count);
                inventory.AddStack(stack);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }

    private static void CreateStack(Inventory inventory)
    {
        Console.WriteLine("Введите название предмета:");
        string? name = Console.ReadLine();

        while (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Введите название повторно:");
            name = Console.ReadLine();
        }

        int quantity = ReadNumber("Введите количество:");

        while (quantity <= 0)
        {
            quantity = ReadNumber(
                "Число должно быть положительным. Повторите ввод:");
        }

        ItemStack stack = new ItemStack(name, quantity);
        inventory.AddStack(stack);

        Console.WriteLine("Предметы добавлены");
    }

    private static void MergeStacks(Inventory inventory)
    {
        Console.WriteLine(inventory.GetInfo());

        int stack1 = ReadNumber("Введите номер первой стопки:");
        int stack2 = ReadNumber("Введите номер второй стопки:");

        try
        {
            bool result = inventory.MergeStacks(stack1, stack2);

            if (result)
            {
                Console.WriteLine("Стопки объединены");
            }
            else
            {
                Console.WriteLine("Некорректные номера стопок");
            }
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    private static void SplitStack(Inventory inventory)
    {
        Console.WriteLine(inventory.GetInfo());

        int stack = ReadNumber("Введите номер стопки:");
        int parts = ReadNumber("На сколько частей хотите разделить?");

        try
        {
            inventory.DivideStacks(stack, parts);
            Console.WriteLine("Стопка разделена");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    private static void CompareStacks(Inventory inventory)
    {
        Console.WriteLine(inventory.GetInfo());

        int stack1 = ReadNumber("Введите номер первой стопки:");
        int stack2 = ReadNumber("Введите номер второй стопки:");

        try
        {
            ItemStack first = inventory.FindStackForNumber(stack1);
            ItemStack second = inventory.FindStackForNumber(stack2);

            if (first == second)
            {
                Console.WriteLine("Стопки одинаковые");
            }
            else
            {
                Console.WriteLine("Стопки различны");
            }
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    private static int ReadNumber(string message)
    {
        while (true)
        {
            Console.WriteLine(message);

            if (int.TryParse(Console.ReadLine(), out int number))
            {
                return number;
            }

            Console.WriteLine("Введите целое число");
        }
    }
}

class Inventory
{
    private readonly List<ItemStack> _stacks = new List<ItemStack>();

    public ItemStack FindStackForNumber(int stackNumber)
    {
        if (stackNumber <= 0 || stackNumber > _stacks.Count)
        {
            throw new InvalidOperationException(
                "Такой стопки не существует");
        }

        return _stacks[stackNumber - 1];
    }

    public void AddStack(ItemStack stack)
    {
        _stacks.AddRange(stack.SplitWithOverflow());
    }

    public string GetInfo()
    {
        StringBuilder line = new StringBuilder();

        for (int i = 0; i < _stacks.Count; i++)
        {
            line.AppendLine($"{i + 1}. {_stacks[i]}");
        }

        return line.ToString();
    }

    public bool MergeStacks(int stack1, int stack2)
    {
        if (stack1 <= 0 || stack1 > _stacks.Count ||
            stack2 <= 0 || stack2 > _stacks.Count ||
            stack1 == stack2)
        {
            return false;
        }

        ItemStack firstStack = FindStackForNumber(stack1);
        ItemStack secondStack = FindStackForNumber(stack2);

        ItemStack result = firstStack + secondStack;

        List<ItemStack> newStacks = result.SplitWithOverflow();

        _stacks.RemoveAt(Math.Max(stack1, stack2) - 1);
        _stacks.RemoveAt(Math.Min(stack1, stack2) - 1);

        _stacks.InsertRange(
            Math.Min(stack1, stack2) - 1, newStacks);

        return true;
    }

    public void DivideStacks(int numberStack, int parts)
    {
        ItemStack stack = FindStackForNumber(numberStack);

        List<ItemStack> result = stack.Split(parts);

        _stacks.RemoveAt(numberStack - 1);
        _stacks.InsertRange(numberStack - 1, result);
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
                "Название не может быть пустым");
        }

        if (count <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(count),
                "Количество должно быть положительным");
        }

        Item = item;
        Count = count;
        MaxCount = GetMaxCount(item);
    }

    private static int GetMaxCount(string item)
    {
        switch (item.ToLowerInvariant())
        {
            case "камень":
            case "stone":
                return 999;

            case "факел":
            case "torch":
                return 99;

            case "железный слиток":
            case "iron ingot":
                return 999;

            default:
                return 999;
        }
    }

    public static ItemStack operator +(ItemStack first, ItemStack second)
    {
        if (first.Item != second.Item)
        {
            throw new InvalidOperationException(
                "Нельзя объединять разные предметы");
        }

        long totalCount = (long)first.Count + second.Count;

        if (totalCount > int.MaxValue)
        {
            throw new InvalidOperationException(
                "Слишком большое количество предметов!");
        }

        return new ItemStack(first.Item, (int)totalCount);
    }

    public static ItemStack operator -(ItemStack stack, int count)
    {
        if (count <= 0 || stack.Count <= count)
        {
            throw new InvalidOperationException(
                "Нельзя уменьшить количество предметов");
        }

        return new ItemStack(stack.Item, stack.Count - count);
    }

    public static bool operator ==(ItemStack? first, ItemStack? second)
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

    public static bool operator !=(ItemStack? first, ItemStack? second)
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
                "Недопустимое количество частей");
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
