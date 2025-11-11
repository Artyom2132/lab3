using System;
using System.IO;

namespace lab3
{
    internal class FileBincs
    {
        public static void FillBincsFile(string filename, int number)
        {
            var rand = new Random();
            using (var writer = new BinaryWriter(File.Open(filename, FileMode.Create)))
            {
                for (int i = 0; i < number; i++)
                {
                    int randomInt = rand.Next(0, 101);
                    Console.Write($"{randomInt}  ");
                    writer.Write(randomInt);
                }
            }
        }

        public static int MaxFromFile(string filename)
        {
            if (!File.Exists(filename))
            {
                throw new FileNotFoundException($"Файл не найден: {filename}");
            }

            int max = 0;
            int index = 1;
            using (var reader = new BinaryReader(File.Open(filename, FileMode.Open)))
            {
                while (reader.BaseStream.Position < reader.BaseStream.Length)
                {
                    int number = reader.ReadInt32();
                    if (index % 2 != 0)
                    {
                        int absNumber = Math.Abs(number);
                        if (absNumber > max)
                        {
                            max = absNumber;
                        }
                    }

                    index++;
                }
            }

            return max;
        }

        public static void FillTextFile(string filename, int number)
        {
            var rand = new Random();
            using (var writer = new StreamWriter(File.Open(filename, FileMode.Create)))
            {
                for (int i = 0; i < number; i++)
                {
                    int randomInt = rand.Next(0, 101);
                    Console.Write($"{randomInt}  ");
                    writer.WriteLine(randomInt);
                }
            }
        }

        public static double AverageFromTextFile(string filename)
        {
            if (!File.Exists(filename))
            {
                throw new FileNotFoundException($"Файл не найден: {filename}");
            }

            int sum = 0;
            int count = 0;
            using (var reader = new StreamReader(File.Open(filename, FileMode.Open)))
            {
                string? line;
                while ((line = reader.ReadLine()) != null)
                {
                    if (int.TryParse(line, out int number))
                    {
                        sum += number;
                        count++;
                    }
                }
            }

            if (count == 0)
            {
                throw new InvalidOperationException("Файл не содержит чисел.");
            }

            return (double)sum / count;
        }

        public static long CalculateProductOfOddElements(string fileName)
        {
            if (!File.Exists(fileName))
            {
                throw new FileNotFoundException($"Файл не найден: {fileName}");
            }

            long product = 1;
            bool foundOddNumber = false;

            // Разделитель — только пробел
            char separator = ' ';

            using (var reader = new StreamReader(File.Open(fileName, FileMode.Open)))
            {
                string? line;
                while ((line = reader.ReadLine()) != null)
                {
                    if (string.IsNullOrWhiteSpace(line))
                    {
                        continue;
                    }

                    // Разбиваем по пробелу и игнорируем пустые элементы
                    string[] tokens = line.Split(separator);
                    foreach (var raw in tokens)
                    {
                        string token = raw.Trim();
                        if (int.TryParse(token, out int number))
                        {
                            if (number % 2 != 0)
                            {
                                product *= number;
                                foundOddNumber = true;
                            }
                        }
                    }
                }
            }

            if (!foundOddNumber)
            {
                throw new InvalidOperationException("В файле не найдено нечётных чисел.");
            }

            return product;
        }

        // Задача 8
        public static void CopyLinesWithoutLetters(string sourceFile, string destFile)
        {
            if (!File.Exists(sourceFile))
            {
                throw new FileNotFoundException($"Исходный файл не найден: {sourceFile}");
            }

            string? destDir = Path.GetDirectoryName(destFile);
            if (!string.IsNullOrEmpty(destDir))
            {
                Directory.CreateDirectory(destDir);
            }

            using (var reader = new StreamReader(File.Open(sourceFile, FileMode.Open)))
            using (var writer = new StreamWriter(File.Open(destFile, FileMode.Create)))
            {
                string? line;
                while ((line = reader.ReadLine()) != null)
                {
                    bool hasLetters = false;
                    foreach (char c in line)
                    {
                        if (char.IsLetter(c))
                        {
                            hasLetters = true;
                            break;
                        }
                    }

                    if (!hasLetters)
                    {
                        writer.WriteLine(line);
                    }
                }
            }
        }
    }
}