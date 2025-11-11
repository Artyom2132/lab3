using System;
using System.IO;
using lab3;

class Program
{
    static void Main()
    {
        while (true)
        {
            ShowMenu();
            Console.Write("Выберите пункт: ");
            string? choice = Console.ReadLine();

            try
            {
                if (string.IsNullOrWhiteSpace(choice))
                {
                    Console.WriteLine("Некорректный ввод. Попробуйте снова.");
                    continue;
                }

                switch (choice.Trim())
                {
                    case "1":
                        RunTask1();
                        break;
                    case "2":
                        RunTask2();
                        break;
                    case "3":
                        RunTask3();
                        break;
                    case "4":
                        RunTask4();
                        break;
                    case "6":
                        RunTask6();
                        break;
                    case "7":
                        RunTask7();
                        break;
                    case "8":
                        RunTask8();
                        break;
                    case "0":
                    case "q":
                    case "exit":
                        Console.WriteLine("Выход.");
                        return;
                    default:
                        Console.WriteLine("Неподдерживаемый пункт меню.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            Console.WriteLine("\nНажмите Enter чтобы вернуться в меню...");
            Console.ReadLine();
            Console.Clear();
        }
    }

    private static void ShowMenu()
    {
        Console.WriteLine("=== Меню заданий ===");
        Console.WriteLine("1  - Задание 1: Создать и вывести первую или вторую матрицу");
        Console.WriteLine("2  - Задание 2: Проверить, можно ли упорядочить строки массива");
        Console.WriteLine("3  - Задание 3: Вычислить выражение B'*A - 4*C + B (пример)");
        Console.WriteLine("4  - Задание 4: Заполнить бинарный файл и найти макс модуль элементов с нечётными номерами");
        Console.WriteLine("6  - Задание 6: Заполнить текстовый файл и вычислить среднее арифметическое");
        Console.WriteLine("7  - Задание 7: Вычислить произведение элементов с нечётными номерами в текстовом файле");
        Console.WriteLine("8  - Задание 8: Скопировать строки без букв из файла в файл");
        Console.WriteLine("0/q/exit - Выход");
    }

    private static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? s = Console.ReadLine();
            if (int.TryParse(s, out int v))
            {
                return v;
            }

            Console.WriteLine("Введите целое число.");
        }
    }

    private static void RunTask1()
    {
        Console.WriteLine("\n--- Задание 1 ---");
        Console.WriteLine("1 - Первая матрица n x m (ввод пользователем по диагоналям, параллельным главной, начиная с левого нижнего угла)");
        Console.WriteLine("2 - Вторая матрица n x n (случайные убывающие строки)");
        Console.Write("Выберите матрицу (1 или 2): ");
        string? opt = Console.ReadLine();

        if (opt == "1")
        {
            int n = ReadInt("Число строк (n): ");
            int m = ReadInt("Число столбцов (m): ");
            var matrix = new MatrixOperations(n, m);
            Console.WriteLine("\nПервая матрица:");
            Console.WriteLine(matrix);
            return;
        }

        if (opt == "2")
        {
            int n = ReadInt("Размер квадратной матрицы (n): ");
            var matrix = new MatrixOperations(n);
            Console.WriteLine("\nВторая матрица:");
            Console.WriteLine(matrix);
            return;
        }

        Console.WriteLine("Неправильный выбор. Ожидалось '1' или '2'.");
    }

    private static void RunTask2()
    {
        Console.WriteLine("\n--- Задание 2 ---");
        int rows = ReadInt("Количество строк: ");
        int cols = ReadInt("Количество столбцов: ");

        if (rows <= 0 || cols <= 0)
        {
            Console.WriteLine("Размеры должны быть положительными.");
            return;
        }

        int[,] array = new int[rows, cols];
        Console.WriteLine("Введите элементы по строкам (через Enter):");
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                array[i, j] = ReadInt($"Элемент [{i},{j}]: ");
            }
        }

        bool canSort = MatrixOperations.CanSortRows(array);
        Console.WriteLine($"Можно ли упорядочить строки так, чтобы каждая была строго возрастающей после сортировки: {canSort}");
    }

    private static void RunTask3()
    {
        Console.WriteLine("\n--- Задание 3 ---");
        var A = new MatrixOperations(new int[,] { { 1, 2 }, { 3, 4 } });
        var B = new MatrixOperations(new int[,] { { 5, 6 }, { 7, 8 } });
        var C = new MatrixOperations(new int[,] { { 9, 10 }, { 11, 12 } });

        var result = MatrixOperations.CalculateExpression(A, B, C);
        Console.WriteLine("Результат выражения B'*A - 4*C + B:");
        Console.WriteLine(result);
    }

    private static void RunTask4()
    {
        Console.WriteLine("\n--- Задание 4 ---");
        Console.Write("Имя бинарного файла (например numbers.bin): ");
        string? filename = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(filename))
        {
            Console.WriteLine("Имя файла не задано.");
            return;
        }

        int count = ReadInt("Сколько чисел заполним в файл: ");
        FileBincs.FillBincsFile(filename, count);

        try
        {
            int maxAbs = FileBincs.MaxFromFile(filename);
            Console.WriteLine($"\nНаибольший модуль с нечётными номерами: {maxAbs}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Не удалось прочитать файл: {ex.Message}");
        }
    }

    private static void RunTask6()
    {
        Console.WriteLine("\n--- Задание 6 ---");
        Console.Write("Имя текстового файла (например numbers1.txt): ");
        string? filename = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(filename))
        {
            Console.WriteLine("Имя файла не задано.");
            return;
        }

        int count = ReadInt("Сколько чисел заполним в файл: ");
        FileBincs.FillTextFile(filename, count);

        try
        {
            double average = FileBincs.AverageFromTextFile(filename);
            Console.WriteLine($"\nСреднее арифметическое: {average}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при вычислении: {ex.Message}");
        }
    }

    private static void RunTask7()
    {
        Console.WriteLine("\n--- Задание 7 ---");
        Console.Write("Имя текстового файла (например numbers7.txt): ");
        string? filename = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(filename))
        {
            Console.WriteLine("Имя файла не задано.");
            return;
        }
        try
        {
            double compos = FileBincs.CalculateProductOfOddElements(filename);
            Console.WriteLine($"\nПроизведение элементов с нечётными номерами: {compos}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при вычислении: {ex.Message}");
        }
    }

    private static void RunTask8()
    {
        Console.WriteLine("\n--- Задание 8 ---");
        Console.Write("Исходный файл: ");
        string? src = Console.ReadLine();
        Console.Write("Целевой файл: ");
        string? dst = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(src) || string.IsNullOrWhiteSpace(dst))
        {
            Console.WriteLine("Пути файлов не заданы.");
            return;
        }

        try
        {
            FileBincs.CopyLinesWithoutLetters(src, dst);
            Console.WriteLine("Копирование выполнено.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при копировании: {ex.Message}");
        }
    }
}