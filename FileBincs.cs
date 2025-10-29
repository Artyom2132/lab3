using System;
using System.IO;

namespace lab3
{
    internal class FileBincs
    {
        public static void FillBincsFile(string filename, int number)
        {
            Random rand = new Random();
            using (BinaryWriter writer = new BinaryWriter(File.Open(filename, FileMode.Create)))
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
            int max = 0;
            int index = 1;
            using (BinaryReader reader = new BinaryReader(File.Open(filename, FileMode.Open)))
            {
                while (reader.BaseStream.Position < reader.BaseStream.Length)
                {
                    int number = reader.ReadInt32();
                    if (index % 2 != 0) // нечетный индекс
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
            Random rand = new Random();
            using (StreamWriter writer = new StreamWriter(File.Open(filename, FileMode.Create)))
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
            int sum = 0;
            int count = 0;
            using (StreamReader reader = new StreamReader(File.Open(filename, FileMode.Open)))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    int number = int.Parse(line);
                    sum += number;
                    count++;
                }
            }

            return (double)sum / count;
        }

        // Задача 8
        public static void CopyLinesWithoutLetters(string sourceFile, string destFile)
        {
            using (StreamReader reader = new StreamReader(File.Open(sourceFile, FileMode.Open)))
            using (StreamWriter writer = new StreamWriter(File.Open(destFile, FileMode.Open)))
            {
                string line;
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