
using System.Collections;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Text;

class Program
{
    //static означает, что метод принадлежит самому классу, а не конкретному объекту этого класса.
    static void Main()
    {
        string[] lines = File.ReadAllLines("stacks.txt");
        Inventory inventory = new Inventory();
        foreach (string line in lines)
        {
            string[] parts = line.Split("|");
            string item = parts[0];
            int count = Convert.ToInt32(parts[1]);           
            try
            {
                ItemStack stack = new ItemStack(item, count);
                inventory.AddStack(stack);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
            // ArgumentException - Передали некорректный аргумент
        }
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
            bool isValidCommand = int.TryParse(Console.ReadLine(), out int command);
            if (isValidCommand == false)
            {
                Console.WriteLine("Введите число");
                continue;
            }
            switch (command)
            {


                case 1:
                    {
                        Console.WriteLine("Введите название предмета:");
                        string name = Console.ReadLine();

                        while (string.IsNullOrWhiteSpace(name))
                        {
                            Console.WriteLine("Введите название повторно:");
                            name = Console.ReadLine();
                        }

                        int quantity = ReadNumber("Введите количество:");

                        while (quantity <= 0)
                        {
                            quantity = ReadNumber("Число должно быть положительным. Повторите ввод:");
                        }

                        ItemStack stack = new ItemStack(name, quantity);
                        inventory.AddStack(stack);

                        Console.WriteLine("Стопка создана");
                        break;
                    }
                case 2:
                    {
                        Console.WriteLine(inventory.GetInfo());

                        int stack1 = ReadNumber("Введите номер первой стопки:");
                        int stack2 = ReadNumber("Введите номер второй стопки:");
                        try
                        {
                            bool result = inventory.MergeStacks(stack1-1, stack2-1);
                            if (result) Console.WriteLine("Стопки объеденены");
                            else Console.WriteLine("Некорректные номера стопок");
                        }
                        catch (InvalidOperationException ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                        break;
                        //  InvalidOperationException - Невозможно выполнить операцию
                    }
                case 3:
                    {
                        int stack = ReadNumber("Введите номер стопки:");
                        Console.WriteLine(inventory.GetInfo());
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
                        break;
                    }
                case 4:
                    {
                        int stack1 = ReadNumber("Введите номер первой стопки:");
                        Console.WriteLine(inventory.GetInfo());

                        int stack2 = ReadNumber("Введите номер второй стопки:");
                        Console.WriteLine(inventory.GetInfo());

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

                        break;
                    }
                case 5:
                    {
                        Console.WriteLine(inventory.GetInfo());
                        break;
                    }
                case 0:
                    return;
                default: Console.WriteLine("Неизвестная команда"); break;
            }
        }
    }
    private static int ReadNumber(string message)
    {
        while (true)
        {
            Console.Write(message);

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

        return _stacks[stackNumber-1];
    }
    public void AddStack(ItemStack stack)
    {
        _stacks.Add(stack);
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
        if (stack1 < 0 || stack1 >= _stacks.Count ||
        stack2 < 0 || stack2 >= _stacks.Count || stack1 == stack2)
        {
            return false;
        }
        ItemStack firstStack = _stacks[stack1];
        ItemStack secondStack = _stacks[stack2];
        ItemStack result = firstStack + secondStack;

        _stacks[stack1] = result;
        _stacks.RemoveAt(stack2);

        return true;
    } //case2
    // проверка в FindStackForNumber() есть
    public void DivideStacks(int numberStack, int parts)
    {

        ItemStack stack = FindStackForNumber(numberStack);

        List<ItemStack> result = stack.Split(parts);

        _stacks.RemoveAt(numberStack-1);
        _stacks.AddRange(result);
        // добавляет все стопки из списка result
    } //case3
}
public class ItemStack
{
    public string Item { get; }
    public int Count { get; }

    public ItemStack(string item, int count)
    {
        if (string.IsNullOrWhiteSpace(item))
        {
            throw new ArgumentException("Название не может быть пустым");
        }

        if (count <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(count));
        }

        Item = item;
        Count = count;
    }

    public static ItemStack operator +(ItemStack first, ItemStack second)
    {
        if (first.Item != second.Item)
        {
            throw new InvalidOperationException("Нельзя объединять разные предметы");
        }

        long totalCount = (long)first.Count + second.Count;

        if (totalCount > int.MaxValue)
        {
            throw new InvalidOperationException("Слишком большое количество предметов!");
        }

        return new ItemStack(first.Item, (int)totalCount);
    }
    public static ItemStack operator - (ItemStack stack, int count)
    {
        if (count <= 0 || stack.Count <= count)
        {
            throw new InvalidOperationException("Нельзя уменьшить количество предметов");
        }
        return new ItemStack(stack.Item, stack.Count - count);

    }

    public static bool operator == (ItemStack first, ItemStack second)
    {
        if (ReferenceEquals(first, second)) // ссылаются ли на один объект
        {
            return true;
        }
        if (first is null || second is null)
        {
            return false;
        }
        if (first.Item == second.Item && first.Count == second.Count)
        {
            return true;
        }
        return false;
    }
    public static bool operator != (ItemStack first, ItemStack second)
    {
        return !(first == second);
    }

    public override string ToString()
    {
        return $"{Item} x{Count}";
    }
    // override - переопределение унаследованного виртуального метода

    public List<ItemStack> Split(int parts)
    {
        if (parts <= 1 || parts > Count)
        {
            throw new InvalidOperationException("Недопустимое количество частей");
        }
        int count = Count / parts;
        int remainder = Count % parts;

        List<ItemStack> result = new List<ItemStack>();
        result.Add(new ItemStack(Item, (count + remainder)));
        for (int i = 1; i < parts; i++)
        {
            result.Add(new ItemStack(Item, count));
        }

        return result;
    }
}

