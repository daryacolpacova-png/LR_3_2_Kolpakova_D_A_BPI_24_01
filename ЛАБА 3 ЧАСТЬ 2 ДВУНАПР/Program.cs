using System;
using System.Collections;
using System.Collections.Generic;

namespace LR_3_2_Kolpakova_D_A_BPI_24_01
{

    // КЛАСС УЗЛА ДВУНАПРАВЛЕННОГО СПИСКА

    public class DoubleNode<T>
    {
        public DoubleNode(T data)
        {
            Data = data;
            Prev = null;
            Next = null;
        }

        public T Data { get; set; }
        public DoubleNode<T> Prev { get; set; }
        public DoubleNode<T> Next { get; set; }
    }

    // КЛАСС ДВУНАПРАВЛЕННОГО СПИСКА

    public class DoubleLinkedList<T> : IEnumerable<T>
    {
        private DoubleNode<T> head;
        private DoubleNode<T> tail;
        private int count;

        public int Count { get { return count; } }
        public bool IsEmpty { get { return count == 0; } }

        // 1. ДОБАВЛЕНИЕ ЭЛЕМЕНТА В КОНЕЦ СПИСКА
        public void Add(T data)
        {
            DoubleNode<T> node = new DoubleNode<T>(data);

            if (head == null)
            {
                head = node;
                tail = node;
            }
            else
            {
                tail.Next = node;
                node.Prev = tail;
                tail = node;
            }
            count++;
        }

        // 2. ДОБАВЛЕНИЕ ЭЛЕМЕНТА В НАЧАЛО СПИСКА
        public void AppendFirst(T data)
        {
            DoubleNode<T> node = new DoubleNode<T>(data);

            if (head == null)
            {
                head = node;
                tail = node;
            }
            else
            {
                node.Next = head;
                head.Prev = node;
                head = node;
            }
            count++;
        }

        // 3. УДАЛЕНИЕ ЭЛЕМЕНТА ПО ЗНАЧЕНИЮ
        public bool Remove(T data)
        {
            DoubleNode<T> current = head;

            while (current != null)
            {
                if (current.Data.Equals(data))
                {
                    if (current.Prev != null)
                        current.Prev.Next = current.Next;
                    else
                        head = current.Next;

                    if (current.Next != null)
                        current.Next.Prev = current.Prev;
                    else
                        tail = current.Prev;

                    count--;
                    return true;
                }
                current = current.Next;
            }
            return false;
        }

        // 4. ОЧИСТКА СПИСКА
        public void Clear()
        {
            head = null;
            tail = null;
            count = 0;
        }

        // 5. ПОИСК НОМЕРА ЭЛЕМЕНТА ПО ЗНАЧЕНИЮ
        public int FindIndex(T data)
        {
            DoubleNode<T> current = head;
            int index = 0;

            while (current != null)
            {
                if (current.Data.Equals(data))
                    return index;
                current = current.Next;
                index++;
            }
            return -1;
        }

        // ПРОВЕРКА НАЛИЧИЯ ЭЛЕМЕНТА
        public bool Contains(T data)
        {
            DoubleNode<T> current = head;
            while (current != null)
            {
                if (current.Data.Equals(data))
                    return true;
                current = current.Next;
            }
            return false;
        }

        // ПОЛУЧЕНИЕ ЭЛЕМЕНТА ПО ИНДЕКСУ (БЕЗ ИНДЕКСАТОРА)
        public T GetElementAt(int index)
        {
            if (index < 0 || index >= count)
                throw new IndexOutOfRangeException("Индекс выходит за пределы списка");

            DoubleNode<T> current = head;
            for (int i = 0; i < index; i++)
            {
                current = current.Next;
            }
            return current.Data;
        }

        // ПРОСМОТР СПИСКА
        public void PrintAll()
        {
            if (head == null)
            {
                Console.WriteLine("Список пуст");
                return;
            }

            Console.Write("Список: ");
            DoubleNode<T> current = head;
            while (current != null)
            {
                Console.Write($"{current.Data}");
                if (current.Next != null)
                    Console.Write(" <-> ");
                current = current.Next;
            }
            Console.WriteLine($"Всего: {count}");
        }

        // ПРОСМОТР СПИСКА В ОБРАТНОМ ПОРЯДКЕ
        public void PrintReverse()
        {
            if (tail == null)
            {
                Console.WriteLine("Список пуст");
                return;
            }

            Console.Write("Обратный порядок: ");
            DoubleNode<T> current = tail;
            while (current != null)
            {
                Console.Write($"{current.Data}");
                if (current.Prev != null)
                    Console.Write(" <-> ");
                current = current.Prev;
            }
            Console.WriteLine();
        }

        // РЕАЛИЗАЦИЯ ИНТЕРФЕЙСА IEnumerable
        IEnumerator IEnumerable.GetEnumerator()
        {
            return ((IEnumerable)this).GetEnumerator();
        }

        public IEnumerator<T> GetEnumerator()
        {
            DoubleNode<T> current = head;
            while (current != null)
            {
                yield return current.Data;
                current = current.Next;
            }
        }
    }


    // ЕХАЛО

    class Program
    {
        static void Main(string[] args)
        {
            DoubleLinkedList<double> list = new DoubleLinkedList<double>();
            bool exit = false;

            // ВВОД ИСХОДНОГО СПИСКА
            Console.WriteLine("ВВОД ИСХОДНОГО СПИСКА");
            Console.Write("Введите количество пар n (n >= 2): ");
            int n;
            while (!int.TryParse(Console.ReadLine(), out n) || n < 2)
            {
                Console.Write("Ошибка. Введите n >= 2: ");
            }

            int totalElements = 2 * n;
            Console.WriteLine($"\nВведите {totalElements} действительных чисел (a1, a2, ..., a{totalElements}):");

            for (int i = 0; i < totalElements; i++)
            {
                Console.Write($"a{i + 1} = ");
                double value;
                while (!double.TryParse(Console.ReadLine(), out value))
                {
                    Console.Write("Ошибка. Введите число: ");
                }
                list.Add(value);
            }

            Console.WriteLine("\nИсходный список успешно создан");
            list.PrintAll();
            list.PrintReverse();
            Console.WriteLine();

            // ВЫЧИСЛЕНИЕ ПО ФОРМУЛЕ

            Console.WriteLine("ВЫЧИСЛЕНИЕ МАКСИМАЛЬНОГО ПРОИЗВЕДЕНИЯ");


            double maxProduct = double.MinValue;
            string maxPair = "";

            int leftIndex = n - 1;
            int rightIndex = n;

            Console.WriteLine("\nВычисляем произведения:");

            while (leftIndex >= 0 && rightIndex < totalElements)
            {
                double leftValue = list.GetElementAt(leftIndex);
                double rightValue = list.GetElementAt(rightIndex);
                double product = leftValue * rightValue;

                Console.WriteLine($"a{leftIndex + 1} * a{rightIndex + 1} = {leftValue} * {rightValue} = {product:F4}");

                if (product > maxProduct)
                {
                    maxProduct = product;
                    maxPair = $"a{leftIndex + 1} * a{rightIndex + 1} = {leftValue} * {rightValue} = {product:F4}";
                }

                leftIndex--;
                rightIndex++;
            }

            Console.WriteLine($"МАКСИМАЛЬНОЕ ПРОИЗВЕДЕНИЕ: {maxProduct:F4}");
            Console.WriteLine($"({maxPair})");


            // МЕНЮ ДЛЯ РАБОТЫ СО СПИСКОМ
            while (!exit)
            {
                Console.WriteLine("МЕНЮ ВЫБОРА ФУНКЦИЙ:");
                Console.WriteLine("1 - Добавить число в конец списка");
                Console.WriteLine("2 - Добавить число в начало списка");
                Console.WriteLine("3 - Удалить число по значению");
                Console.WriteLine("4 - Очистить весь список");
                Console.WriteLine("5 - Найти номер числа по значению");
                Console.WriteLine("6 - Просмотреть весь список");
                Console.WriteLine("7 - Показать список в обратном порядке");
                Console.WriteLine("0 - Выход");
                Console.Write("Ваш выбор: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Введите число для добавления в конец: ");
                        if (double.TryParse(Console.ReadLine(), out double addEnd))
                        {
                            list.Add(addEnd);
                            Console.WriteLine($"Число {addEnd} добавлено в конец списка");
                        }
                        else
                            Console.WriteLine("Ошибка ввода.");
                        break;

                    case "2":
                        Console.Write("Введите число для добавления в начало: ");
                        if (double.TryParse(Console.ReadLine(), out double addBeginning))
                        {
                            list.AppendFirst(addBeginning);
                            Console.WriteLine($"Число {addBeginning} добавлено в начало списка");
                        }
                        else
                            Console.WriteLine("Ошибка ввода");
                        break;

                    case "3":
                        if (list.IsEmpty)
                        {
                            Console.WriteLine("Список пуст");
                            break;
                        }
                        Console.Write("Введите число для удаления: ");
                        if (double.TryParse(Console.ReadLine(), out double delValue))
                        {
                            bool removed = list.Remove(delValue);
                            if (removed)
                                Console.WriteLine($"Число {delValue} удалено из списка");
                            else
                                Console.WriteLine($"Число {delValue} не найдено в списке");
                        }
                        else
                            Console.WriteLine("Ошибка ввода.");
                        break;

                    case "4":
                        list.Clear();
                        Console.WriteLine("Список полностью очищен.");
                        break;

                    case "5":
                        if (list.IsEmpty)
                        {
                            Console.WriteLine("Список пуст");
                            break;
                        }
                        Console.Write("Введите число для поиска: ");
                        if (double.TryParse(Console.ReadLine(), out double findValue))
                        {
                            int index = list.FindIndex(findValue);
                            if (index != -1)
                                Console.WriteLine($"Число {findValue} найдено на позиции {index}.");
                            else
                                Console.WriteLine($"Число {findValue} не найдено в списке");
                        }
                        else
                            Console.WriteLine("Ошибка ввода");
                        break;

                    case "6":
                        if (list.IsEmpty)
                            Console.WriteLine("Список пуст");
                        else
                            list.PrintAll();
                        break;

                    case "7":
                        if (list.IsEmpty)
                            Console.WriteLine("Список пуст");
                        else
                            list.PrintReverse();
                        break;

                    case "0":
                        exit = true;
                        Console.WriteLine("Программа завершена. Зачтите работу, пожалуйста");
                        break;

                    default:
                        Console.WriteLine("Пожалуйста, выберите пункт от 0 до 7");
                        break;
                }
            }
            Console.ReadKey();
        }
    }
}