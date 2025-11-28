using System;
using System.Collections.Generic;
using System.Linq;

public class Heap<T> where T : IComparable<T>
{
    private List<T> items;
    private readonly bool isMinHeap;
    public Heap(bool _isMinHeap = true)
    {
        items = new List<T>();
        isMinHeap = _isMinHeap;
    }
    public Heap(T[] elements, bool _isMinHeap = true)
    {
        items = new List<T>(elements);
        isMinHeap = _isMinHeap;
        BuildHeap();
    }
    public int Count => items.Count;
    public bool IsEmpty => items.Count == 0;
    public T Peek()
    {
        if (IsEmpty)
            throw new InvalidOperationException("Куча пуста");

        return items[0];
    }
    public T ExtractRoot()
    {
        if (IsEmpty)
            throw new InvalidOperationException("Куча пуста");

        T root = items[0];
        items[0] = items[Count - 1];
        items.RemoveAt(Count - 1);

        if (!IsEmpty)
            Heapify(0);

        return root;
    }
    public void ChangeKey(int index, T newValue)
    {
        if (index < 0 || index >= Count)
            throw new ArgumentOutOfRangeException(nameof(index), "Индекс вне диапазона");

        T oldValue = items[index];
        items[index] = newValue;

        int comparison = newValue.CompareTo(oldValue);

        if (isMinHeap)
        {
            if (comparison < 0)
                SiftUp(index);
            else if (comparison > 0)
                Heapify(index);
        }
        else // max-heap
        {
            if (comparison > 0)
                SiftUp(index);
            else if (comparison < 0)
                Heapify(index);
        }
    }
    public void Insert(T element)
    {
        items.Add(element);
        SiftUp(Count - 1);
    }
    public Heap<T> Merge(Heap<T> otherHeap)
    {
        if (otherHeap == null)
            throw new ArgumentNullException(nameof(otherHeap));

        if (isMinHeap != otherHeap.isMinHeap)
            throw new InvalidOperationException("Нельзя объединять кучи разного типа (min-heap с max-heap)");

        var mergedElements = new List<T>(items);
        mergedElements.AddRange(otherHeap.items);

        return new Heap<T>(mergedElements.ToArray(), isMinHeap);
    }
    private void BuildHeap()
    {
        for (int i = Count / 2 - 1; i >= 0; i--)
        {
            Heapify(i);
        }
    }

    private void Heapify(int index)
    {
        int targetIndex = index;
        int leftChild = LeftChild(index);
        int rightChild = RightChild(index);

        if (isMinHeap)
        {
            if (leftChild < Count && items[leftChild].CompareTo(items[targetIndex]) < 0)
                targetIndex = leftChild;

            if (rightChild < Count && items[rightChild].CompareTo(items[targetIndex]) < 0)
                targetIndex = rightChild;
        }
        else // max-heap
        {
            if (leftChild < Count && items[leftChild].CompareTo(items[targetIndex]) > 0)
                targetIndex = leftChild;

            if (rightChild < Count && items[rightChild].CompareTo(items[targetIndex]) > 0)
                targetIndex = rightChild;
        }

        if (targetIndex != index)
        {
            Swap(index, targetIndex);
            Heapify(targetIndex);
        }
    }

    private void SiftUp(int index)
    {
        while (index > 0)
        {
            int parent = Parent(index);

            bool shouldSwap = isMinHeap
                ? items[index].CompareTo(items[parent]) < 0
                : items[index].CompareTo(items[parent]) > 0;

            if (shouldSwap)
            {
                Swap(index, parent);
                index = parent;
            }
            else
            {
                break;
            }
        }
    }

    private static int Parent(int index) => (index - 1) / 2;
    private static int LeftChild(int index) => 2 * index + 1;
    private static int RightChild(int index) => 2 * index + 2;

    private void Swap(int i, int j)
    {
        T temp = items[i];
        items[i] = items[j];
        items[j] = temp;
    }
    public T[] ToArray() => items.ToArray();

    public override string ToString()
    {
        return string.Join(", ", items);
    }
    public void PrintInfo()
    {
        Console.WriteLine($"Тип кучи: {(isMinHeap ? "Min-куча" : "Max-куча")}");
        Console.WriteLine($"Количество элементов: {Count}");
        if (!IsEmpty)
            Console.WriteLine($"Корневой элемент: {Peek()}");
        Console.WriteLine($"Элементы: {this}");
        Console.WriteLine();
    }
}
class Program
{
    static void Main()
    {
        try
        {
            Console.WriteLine("=== РЕАЛИЗАЦИЯ КУЧИ (HEAP) ===");
            Console.WriteLine("Выберите вариант:");
            Console.WriteLine("1) Запустить тестовый вариант");
            Console.WriteLine("2) Создать свой вариант кучи");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    RunTestScenario();
                    break;
                case "2":
                    RunCustomScenario();
                    break;
                default:
                    Console.WriteLine("Неверный выбор");
                    break;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }

    static void RunTestScenario()
    {
        Console.WriteLine("\n=== ТЕСТОВЫЙ ВАРИАНТ ===");

        // 1) Создание кучи из массива
        int[] numbers = { 4, 1, 3, 2, 16, 9, 10, 14, 8, 7 };
        var heap = new Heap<int>(numbers);

        Console.WriteLine("Min-куча создана из массива:");
        heap.PrintInfo();

        // 2) Добавление элемента
        heap.Insert(0);
        Console.WriteLine("После добавления 0:");
        heap.PrintInfo();

        // 3) Удаление минимального элемента
        int min = heap.ExtractRoot();
        Console.WriteLine($"Удален минимальный элемент: {min}");
        heap.PrintInfo();

        // 4) Изменение ключа
        heap.ChangeKey(2, 20);
        Console.WriteLine("После изменения ключа элемента с индексом 2 на 20:");
        heap.PrintInfo();

        // 5) Слияние куч
        var heap2 = new Heap<int>(new int[] { 5, 6, 11 });
        Console.WriteLine("Вторая куча для слияния:");
        heap2.PrintInfo();

        var mergedHeap = heap.Merge(heap2);
        Console.WriteLine("Объединенная куча:");
        mergedHeap.PrintInfo();

        // Демонстрация max-кучи
        var maxHeap = new Heap<int>(numbers, false);
        Console.WriteLine("Max-куча из того же массива:");
        maxHeap.PrintInfo();
    }

    static void RunCustomScenario()
    {
        Console.WriteLine("\n=== СОЗДАНИЕ СВОЕЙ КУЧИ ===");

        Console.WriteLine("Выберите тип кучи:");
        Console.WriteLine("1) Min-куча");
        Console.WriteLine("2) Max-куча");
        string heapTypeChoice = Console.ReadLine();

        bool isMinHeap = heapTypeChoice == "1";
        string heapTypeName = isMinHeap ? "Min-куча" : "Max-куча";

        Heap<int> heap;

        Console.WriteLine("\nСоздание кучи:");
        Console.WriteLine("1) Создать пустую кучу");
        Console.WriteLine("2) Создать кучу из массива");
        string creationChoice = Console.ReadLine();

        if (creationChoice == "1")
        {
            heap = new Heap<int>(isMinHeap);
            Console.WriteLine($"Создана пустая {heapTypeName}");
        }
        else if (creationChoice == "2")
        {
            Console.WriteLine("Введите элементы через пробел:");
            string input = Console.ReadLine();
            int[] elements = input.Split(' ').Select(int.Parse).ToArray();
            heap = new Heap<int>(elements, isMinHeap);
            Console.WriteLine($"Создана {heapTypeName} из массива");
        }
        else
        {
            Console.WriteLine("Неверный выбор, создана пустая min-куча");
            heap = new Heap<int>();
        }

        heap.PrintInfo();

        // Меню операций
        while (true)
        {
            Console.WriteLine("\nВыберите операцию:");
            Console.WriteLine("1) Просмотреть корневой элемент");
            Console.WriteLine("2) Извлечь корневой элемент");
            Console.WriteLine("3) Добавить элемент");
            Console.WriteLine("4) Изменить ключ элемента");
            Console.WriteLine("5) Объединить с другой кучей");
            Console.WriteLine("6) Показать информацию о куче");
            Console.WriteLine("0) Выход");

            string operation = Console.ReadLine();

            try
            {
                switch (operation)
                {
                    case "1":
                        Console.WriteLine($"Корневой элемент: {heap.Peek()}");
                        break;

                    case "2":
                        int extracted = heap.ExtractRoot();
                        Console.WriteLine($"Извлеченный элемент: {extracted}");
                        heap.PrintInfo();
                        break;

                    case "3":
                        Console.WriteLine("Введите элемент для добавления:");
                        int newElement = int.Parse(Console.ReadLine());
                        heap.Insert(newElement);
                        Console.WriteLine($"Элемент {newElement} добавлен");
                        heap.PrintInfo();
                        break;

                    case "4":
                        Console.WriteLine("Введите индекс элемента:");
                        int index = int.Parse(Console.ReadLine());
                        Console.WriteLine("Введите новое значение:");
                        int newValue = int.Parse(Console.ReadLine());
                        heap.ChangeKey(index, newValue);
                        Console.WriteLine($"Ключ элемента с индексом {index} изменен на {newValue}");
                        heap.PrintInfo();
                        break;

                    case "5":
                        Console.WriteLine("Создание второй кучи для слияния:");
                        Console.WriteLine("Введите элементы через пробел:");
                        string mergeInput = Console.ReadLine();
                        int[] mergeElements = mergeInput.Split(' ').Select(int.Parse).ToArray();
                        var secondHeap = new Heap<int>(mergeElements, isMinHeap);

                        Console.WriteLine("Вторая куча:");
                        secondHeap.PrintInfo();

                        var mergedHeap = heap.Merge(secondHeap);
                        Console.WriteLine("Результат слияния:");
                        mergedHeap.PrintInfo();

                        heap = mergedHeap; // Заменяем текущую кучу на объединенную
                        break;

                    case "6":
                        heap.PrintInfo();
                        break;

                    case "0":
                        Console.WriteLine("Выход из программы");
                        return;

                    default:
                        Console.WriteLine("Неверный выбор операции");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при выполнении операции: {ex.Message}");
            }
        }
    }
}