using System;

namespace lab3
{
    internal class MatrixOperations
    {
        private int[,] matrix;

        public int Rows => matrix.GetLength(0);
        public int Cols => matrix.GetLength(1);

        //1
        public MatrixOperations(int n, int m)
        {
            matrix = new int[n, m];
            FillFirstMatrix(n, m);
        }

        public MatrixOperations(int n)
        {
            matrix = new int[n, n];
            FillSecondMatrix(n);
        }

        public MatrixOperations(int[,] array)
        {
            matrix = (int[,])array.Clone();
        }

        //методы для 1
        private void FillFirstMatrix(int n, int m)
        {
            Console.WriteLine($"Введите {n * m} элементов массива {n}x{m} по столбцам от первых элементов столбца к последним:");

            for (int j = 0; j < m; j++)
            {
                for (int i = 0; i < n; i++)
                {
                    Console.Write($"Элемент [{i},{j}]: ");
                    matrix[i, j] = int.Parse(Console.ReadLine());
                }
            }
        }

        private void FillSecondMatrix(int n)
        {
            Random rand = new Random();

            for (int i = 0; i < n; i++)
            {
                int current = rand.Next(0, 101);
                matrix[i, 0] = current;

                for (int j = 1; j < n; j++)
                {
                    int step = rand.Next(1, 11);
                    current += step;
                    matrix[i, j] = current;
                }
            }
        }

        // Задание 2
        public static bool CanSortRows(int[,] array)
        {
            if (array == null)
                throw new ArgumentNullException(nameof(array));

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

        // Задание 3: Матричные операции
        public int this[int i, int j]
        {
            get => matrix[i, j];
            set => matrix[i, j] = value;
        }

        // Транспонирование
        public MatrixOperations Transpose()
        {
            MatrixOperations result = new MatrixOperations(Cols, Rows);
            for (int i = 0; i < Rows; i++)
            {
                for (int j = 0; j < Cols; j++)
                {
                    result[j, i] = this[i, j];
                }
            }

            return result;
        }

        // Перегрузка операторов
        public static MatrixOperations operator +(MatrixOperations a, MatrixOperations b)
        {
            if (a.Rows != b.Rows || a.Cols != b.Cols)
                throw new ArgumentException("Матрицы должны быть одного размера");

            MatrixOperations result = new MatrixOperations(a.Rows, a.Cols);
            for (int i = 0; i < a.Rows; i++)
            {
                for (int j = 0; j < a.Cols; j++)
                {
                    result[i, j] = a[i, j] + b[i, j];
                }
            }

            return result;
        }

        public static MatrixOperations operator -(MatrixOperations a, MatrixOperations b)
        {
            if (a.Rows != b.Rows || a.Cols != b.Cols)
                throw new ArgumentException("Матрицы должны быть одного размера");

            MatrixOperations result = new MatrixOperations(a.Rows, a.Cols);
            for (int i = 0; i < a.Rows; i++)
            {
                for (int j = 0; j < a.Cols; j++)
                {
                    result[i, j] = a[i, j] - b[i, j];
                }
            }

            return result;
        }

        public static MatrixOperations operator *(MatrixOperations a, MatrixOperations b)
        {
            if (a.Cols != b.Rows)
                throw new ArgumentException("Количество столбцов первой матрицы должно равняться количеству строк второй");

            MatrixOperations result = new MatrixOperations(a.Rows, b.Cols);
            for (int i = 0; i < a.Rows; i++)
            {
                for (int j = 0; j < b.Cols; j++)
                {
                    int sum = 0;
                    for (int k = 0; k < a.Cols; k++)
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
            MatrixOperations result = new MatrixOperations(a.Rows, a.Cols);
            for (int i = 0; i < a.Rows; i++)
            {
                for (int j = 0; j < a.Cols; j++)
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
            string result = "";
            for (int i = 0; i < Rows; i++)
            {
                for (int j = 0; j < Cols; j++)
                {
                    result += matrix[i, j].ToString().PadLeft(8);
                }

                result += "\n";
            }

            return result;
        }
    }
}