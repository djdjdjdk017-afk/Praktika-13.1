using System;
using System.Collections;

namespace ArrayListTask
{
    class Program
    {
        static void Main(string[] args)
        {
            ArrayList list = new ArrayList();
            list.Add(4.5);
            list.Add(18);
            list.AddRange(new string[] { "студент", "петров" });

            Console.WriteLine("Исходный список");
            PrintList(list);

            ArrayList newCollection = new ArrayList();
            newCollection.Add(100);
            newCollection.Add(200.5);
            newCollection.Add("новый элемент");
            newCollection.Add(true);
            newCollection.Add(999);

            Console.WriteLine("\nНовая коллекция для добавления");
            PrintList(newCollection);

            Console.Write("\nВведите индекс n1 для вставки новой коллекции (от 0 до {0}): ", list.Count);
            int n1;
            while (!int.TryParse(Console.ReadLine(), out n1) || n1 < 0 || n1 > list.Count)
            {
                Console.Write("Ошибка! Введите корректный индекс (0-{0}): ", list.Count);
            }

            list.InsertRange(n1, newCollection);

            Console.WriteLine($"\n=== Список после вставки новой коллекции (индекс {n1}) ===");
            PrintList(list);

            int n = n1 / 2;
            Console.Write($"\nВведите количество элементов для удаления (начиная с индекса {n}): ");
            int k;
            while (!int.TryParse(Console.ReadLine(), out k) || k < 0 || n + k > list.Count)
            {
                Console.Write($"Ошибка! Введите корректное количество (0-{list.Count - n}): ");
            }

            if (k > 0)
            {
                list.RemoveRange(n, k);
            }
            Console.WriteLine($"\nИтоговый список (удалено {k} элементов с индекса {n})");
            PrintList(list);
            Console.ReadLine();
        }

        static void PrintList(ArrayList list)
        {
            if (list.Count == 0)
            {
                Console.WriteLine("Список пуст");
                return;
            }

            Console.WriteLine($"Количество элементов: {list.Count}");
            for (int i = 0; i < list.Count; i++)
            {
                Console.WriteLine($"  [{i}] = {list[i]} (тип: {list[i].GetType().Name})");
            }
        }
    }
}