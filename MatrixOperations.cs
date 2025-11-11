using System;

namespace lab3
{
    internal class MatrixOperations
    {
        // Поле
        private int[,] matrix;
        // Свойство для 3 задания
        public int this[int i, int j]
        {
            get
            {
                return matrix[i, j];
            }
            set
            {
                matrix[i, j] = value;
            }
        }

        public MatrixOperations(int n, int m)
        {
            matrix = new int[n, m];
            FillFirstMatrix(n, m);
        }

        // Конструктор: создание квадратной матрицы n x n с заполнением случайными возрастающими рядами
        public MatrixOperations(int n)
        {
            matrix = new int[n, n];
            FillSecondMatrix(n);
        }

        // Конструктор: создаёт копию переданного массива (без использования Clone)
        public MatrixOperations(int[,] array)
        {
            if (array == null)
            {
                throw new ArgumentNullException(nameof(array));
            }

            int rows = array.GetLength(0);
            int cols = array.GetLength(1);
            matrix = new int[rows, cols];

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    matrix[i, j] = array[i, j];
                }
            }
        }

        // методы для 1
        // Заполнение первой матрицы: по диагоналям, параллельным главной, начиная с левого нижнего угла
        private void FillFirstMatrix(int n, int m)
        {
            if (n <= 0 || m <= 0)
            {
                throw new ArgumentException("Размеры матрицы должны быть положительными.");
            }

            Console.WriteLine($"Введите {n * m} элементов массива {n}x{m} по диагоналям, параллельным главной, начиная с левого нижнего угла.");

            // Сначала диагонали, начинающиеся в первом столбце (снизу вверх)
            for (int startRow = n - 1; startRow >= 0; startRow--)
            {
                int i = startRow;
                int j = 0;
                while (i >= 0 && j < m)
                {
                    Console.Write($"Элемент [{i},{j}]: ");
                    string? input = Console.ReadLine();
                    if (!int.TryParse(input, out int value))
                    {
                        throw new FormatException("Введено не целое число.");
                    }

                    matrix[i, j] = value;
                    i--;
                    j++;
                }
            }

            // Затем диагонали, начинающиеся в верхней строке (слева направо), кроме [0,0] уже учтённого
            for (int startCol = 1; startCol < m; startCol++)
            {
                int i = 0;
                int j = startCol;
                while (i >= 0 && j < m && i < n)
                {
                    Console.Write($"Элемент [{i},{j}]: ");
                    string? input = Console.ReadLine();
                    if (!int.TryParse(input, out int value))
                    {
                        throw new FormatException("Введено не целое число.");
                    }

                    matrix[i, j] = value;
                    i--;
                    j++;
                }
            }
        }

        // Заполнение второй матрицы: в каждой строке — убывающая последовательность (слева направо)
        private void FillSecondMatrix(int n)
        {
            if (n <= 0)
            {
                throw new ArgumentException("Размер матрицы должен быть положительным.");
            }

            var rand = new Random();

            for (int i = 0; i < n; i++)
            {
                // Начальный элемент — случайное число
                int current = rand.Next(0, 101);
                matrix[i, 0] = current;

                // Дальше уменьшаем (шаги положительные), чтобы ряд был убывающим
                for (int j = 1; j < n; j++)
                {
                    int step = rand.Next(1, 11); // положительный шаг
                    current -= step;
                    matrix[i, j] = current;
                }
            }
        }

        // Задание 2
        public static bool CanSortRows(int[,] array)
        {
            if (array == null)
            {
                throw new ArgumentNullException(nameof(array));
            }

            int rows = array.GetLength(0);
            int cols = array.GetLength(1);

            for (int i = 0; i < rows; i++)
            {
                int[] row = new int[cols];
                for (int j = 0; j < cols; j++)
                {
                    row[j] = array[i, j];
                }

                Array.Sort(row);

                for (int j = 1; j < cols; j++)
                {
                    // Проверяем строгое возрастание после сортировки
                    if (row[j] <= row[j - 1])
                    {
                        return false;
                    }
                }
            }

            return true;
        }



        // Транспонирование
        public MatrixOperations Transpose()
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            var result = new MatrixOperations(new int[cols, rows]);
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    result[j, i] = this[i, j];
                }
            }

            return result;
        }

        // Перегрузка операторов
        public static MatrixOperations operator +(MatrixOperations a, MatrixOperations b)
        {
            int aRows = a.matrix.GetLength(0);
            int aCols = a.matrix.GetLength(1);
            int bRows = b.matrix.GetLength(0);
            int bCols = b.matrix.GetLength(1);

            if (aRows != bRows || aCols != bCols)
            {
                throw new ArgumentException("Матрицы должны быть одного размера");
            }

            var result = new MatrixOperations(new int[aRows, aCols]);
            for (int i = 0; i < aRows; i++)
            {
                for (int j = 0; j < aCols; j++)
                {
                    result[i, j] = a[i, j] + b[i, j];
                }
            }

            return result;
        }

        public static MatrixOperations operator -(MatrixOperations a, MatrixOperations b)
        {
            int aRows = a.matrix.GetLength(0);
            int aCols = a.matrix.GetLength(1);
            int bRows = b.matrix.GetLength(0);
            int bCols = b.matrix.GetLength(1);

            if (aRows != bRows || aCols != bCols)
            {
                throw new ArgumentException("Матрицы должны быть одного размера");
            }

            var result = new MatrixOperations(new int[aRows, aCols]);
            for (int i = 0; i < aRows; i++)
            {
                for (int j = 0; j < aCols; j++)
                {
                    result[i, j] = a[i, j] - b[i, j];
                }
            }

            return result;
        }

        public static MatrixOperations operator *(MatrixOperations a, MatrixOperations b)
        {
            int aRows = a.matrix.GetLength(0);
            int aCols = a.matrix.GetLength(1);
            int bRows = b.matrix.GetLength(0);
            int bCols = b.matrix.GetLength(1);

            if (aCols != bRows)
            {
                throw new ArgumentException("Количество столбцов первой матрицы должно равняться количеству строк второй");
            }

            var result = new MatrixOperations(new int[aRows, bCols]);
            for (int i = 0; i < aRows; i++)
            {
                for (int j = 0; j < bCols; j++)
                {
                    int sum = 0;
                    for (int k = 0; k < aCols; k++)
                    {
                        sum += a[i, k] * b[k, j];
                    }

                    result[i, j] = sum;
                }
            }

            return result;
        }

        public static MatrixOperations operator *(int scalar, MatrixOperations a)
        {
            int aRows = a.matrix.GetLength(0);
            int aCols = a.matrix.GetLength(1);

            var result = new MatrixOperations(new int[aRows, aCols]);
            for (int i = 0; i < aRows; i++)
            {
                for (int j = 0; j < aCols; j++)
                {
                    result[i, j] = scalar * a[i, j];
                }
            }

            return result;
        }

        public static MatrixOperations CalculateExpression(MatrixOperations A, MatrixOperations B, MatrixOperations C)
        {
            return B.Transpose() * A - 4 * C + B;
        }

        public override string ToString()
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            string result = string.Empty;
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    result += matrix[i, j].ToString().PadLeft(8);
                }

                result += Environment.NewLine;
            }

            return result;
        }
    }
}