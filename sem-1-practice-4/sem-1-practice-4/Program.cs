using System.Diagnostics.Tracing;
using System.Globalization;
using System.Net.Http.Headers;
class Program
{ 
    static void Main()
    {
        DoublyLinkedList list = new DoublyLinkedList();
        while (true)
        {
            Console.WriteLine(
                "Что вы хотите сделать?\n" +
                "1 - Удалить элемент\n" +
                "2 - Добавить элемент\n" +
                "3 - Получить данные по индексу\n" +
                "4 - Вывести текущий список\n"+
                "5 - Закрыть окно"
            );
            int nomber = Convert.ToInt32(Console.ReadLine());
            switch (nomber)
            {
                case 1:
                    Console.WriteLine("1-Удаление элемента в начале\n" +
                        "2-Удаление элемента по индексу\n" +
                        "3-Удаление элемента в конце");
                    int nomber1 = Convert.ToInt32(Console.ReadLine());
                    switch (nomber1)
                    {
                        case 1:
                            if (list.DelFirst(nomber1))
                            {
                                Console.WriteLine("Первый элемент удалён");
                                Console.WriteLine($"Теперь список выглядит так: {string.Join(" ", (list.PrintList()))}");
                            }
                            else
                            {
                                Console.WriteLine("Список пуст");
                            }
                            break;
                        case 2:
                            int ind2 = Convert.ToInt32(Console.ReadLine());
                            if (list.DelIndex(nomber1, ind2))
                            {
                                Console.WriteLine("Элемент удален");
                                Console.WriteLine($"Теперь список выглядит так: {string.Join(" ", (list.PrintList()))}");
                            }
                            else
                            {
                                Console.WriteLine("Список пуст");
                            }
                            break;
                        case 3:
                            if (list.DelLast(nomber1))
                            {
                                Console.WriteLine("Последний элемент удален");
                                Console.WriteLine($"Теперь список выглядит так: {string.Join(" ", (list.PrintList()))}");
                            }
                            else
                            {
                                Console.WriteLine("Список пуст");
                            }
                            break;
                            break;
                    }
                    break;
                case 2:
                    Console.WriteLine("Введите значение элемента");
                    int num = Convert.ToInt32(Console.ReadLine());

                    Console.WriteLine("1-Добавление элемента в начале\n" +
                        "2-Добавление элемента в конце\n" +
                        "3-Добавление элемента по индексу");

                    int nomber2 = Convert.ToInt32(Console.ReadLine());
                    switch (nomber2)
                    {
                        case 1:
                            list.AddFirst(num);
                            Console.WriteLine($"Теперь список выглядит так: {string.Join(" ", (list.PrintList()))}");
                            break;
                        case 2:
                            list.AddLast(num);
                            Console.WriteLine($"Теперь список выглядит так: {string.Join(" ", (list.PrintList()))}");
                            break;
                        case 3:
                            Console.WriteLine("Введите индекс");
                            if (int.TryParse(Console.ReadLine(), out int index))
                            {
                                if (index >= 0 && index <= list.count)
                                {
                                    list.AddByIndex(num, index);
                                }
                                else
                                {
                                    Console.WriteLine("Такого индекса нет!");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Вы ввели не число >:(");
                            }
                            Console.WriteLine($"Теперь список выглядит так: {string.Join(" ", (list.PrintList()))}");
                            // string.Join() объединяет все элементы в одну строку
                            break;
                    }
                    break;
                case 3:
                    Console.WriteLine("Выберете номер индекса");
                    int nomber3 = Convert.ToInt32(Console.ReadLine());
                    int ind = list.FindInfoByIndex(nomber3);
                    if (ind == 0 || nomber3 >= list.count)
                    {
                        Console.WriteLine("Данные индекса не найдены");
                    }
                    else
                    {
                        Console.WriteLine($"Данные индекса: {ind}");
                    }

                    break;
                case 4:
                    if (list.count == 0)
                    {
                        Console.WriteLine("Список пуст");
                    }
                    else
                    {
                        Console.WriteLine($"Теперь список выглядит так: {string.Join(" ", (list.PrintList()))}");
                    }
                    break;
                case 5:
                    return;
            }
        }
    }
    class Node
    {
        public int Data;
        public Node Next;
        public Node Prev;
    }
    class DoublyLinkedList
    {
        private Node head;
        private Node tail;
        public int count;
        public List<int> PrintList()
        {
            List<int> elements = new List<int>();
            Node cursor = head;
            while (cursor!=null)
            {
                elements.Add(cursor.Data);
                cursor = cursor.Next;
            }
            return elements;
        }
        public bool DelFirst(int data)
        {
            if (head==null)
            {
                return false;
            }
            if (head.Next==null)
            {
                head = null;
                tail = null;
                count--;
                return true;
            }
            else
            {
                head=head.Next;
                head.Prev = null;
                count--;
                return true;
            }
        }
        public bool DelIndex(int data, int nomber)
        {
            if (head==null || nomber >= count || nomber<0)
            {
                return false;
            }
            if (nomber == 0)
            {
                return DelFirst(data);
            }
            if (nomber==count-1)
            {
                return DelLast(data);
            }
            else
            {
                Node cursor = head;
                for (int i = 0; i < nomber; i++)
                {
                    cursor = cursor.Next;
                }
                cursor.Prev.Next = cursor.Next;
                cursor.Next.Prev = cursor.Prev;
                count--;
                return true;
            }
        }
        public bool DelLast(int data)
        {
            if(head==null)
            {
                return false;
            }
            if(tail.Prev==null)
            {
                head = null;
                tail = null;
                count--;
                return true;
            }
            else
            {
                tail = tail.Prev;
                tail.Next = null;
                count--;
                return true;
            }
        }
        public void AddFirst(int data)
        {
            Node newNode = new Node();
            newNode.Data = data;
            if (head == null)
            {
                head = newNode;
                tail = newNode;
            }
            else
            {
                newNode.Next = head;
                head.Prev= newNode;
                head = newNode;
            }
            count++;
        }
        public void AddLast(int data)
        {
            Node newNode = new Node();
            newNode.Data = data;
            if (head == null)
            {
                head = newNode;
                tail = newNode;
            }
            else
            {
                tail.Next = newNode;
                newNode.Prev = tail;
                tail = newNode;
            }
            count++;
        }
        public void AddByIndex(int data, int nomber)
        {
            Node newNode = new Node();
            newNode.Data = data;
            if (nomber == 0)
            {
                AddFirst(data);
                return;
                //return чтобы дальше остальное в методе не проверялось
            }
                if (nomber == count)
                {
                    AddLast(data);
                    return;
                }
                else
                {
                    Node cursor = head;
                    for (int i = 0; i < nomber; i++)
                    {
                        cursor = cursor.Next;
                    }
                    newNode.Prev = cursor.Prev;
                    newNode.Next = cursor;
                    cursor.Prev.Next = newNode;
                    cursor.Prev = newNode;
                    count++;
                }
        }
        public int FindInfoByIndex(int nomber)
        {
            if (head == null || count == 0)
            {
                return 0;
            }
            else
            {
                Node cursor = head;
                for (int i = 0; i < nomber; i++)
                {
                    cursor = cursor.Next;
                }
                return cursor.Data;
            }
        }
    }
}