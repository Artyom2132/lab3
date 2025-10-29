# Лабораторная работа №3 Вар 12

### Задание 1.
1. Создан класс `MatrixOperations` с полем `matrix` (двумерный массив)
2. Реализованы конструкторы:
   - `MatrixOperations(int n, int m)` - заполнение по столбцам от первых элементов столбца к последним (ввод с клавиатуры)
   - `MatrixOperations(int n)` - заполнение массива размером `n x n` случайными числами, где в каждой строке элементы образуют возрастающую последовательность
3. В методе `Main` созданы и выведены на экран два массива:
   - Первый массив 3x4 (ввод с клавиатуры)
   - <img width="1646" height="739" alt="image" src="https://github.com/user-attachments/assets/122e30c9-d73d-4eb5-a280-ea5c313b8275" />
   
   - Второй массив 4x4 (заполнение случайными числами)
   - <img width="658" height="204" alt="image" src="https://github.com/user-attachments/assets/1ca41b0e-7eb8-4a19-a4c2-78cb98a255ba" />


### Задание 2.
1.Реализован статический метод CanSortRows(int[,] array), который проверяет, можно ли переставить элементы каждой строки так, чтобы они расположились в строго возрастающем порядке
2.Метод проверяет каждую строку: после сортировки элементы должны строго возрастать
3.В методе Main протестирован метод на примере массива
<img width="278" height="132" alt="image" src="https://github.com/user-attachments/assets/bab0817d-e0e4-4b2a-bfb9-f9423cb6aa32" />
<img width="677" height="86" alt="image" src="https://github.com/user-attachments/assets/7c4972fe-a12e-4cce-8556-d1890c84e374" />


### Задание 3. 
1.Перегружены операторы: +, -, * ,* для умножения на скаляр, Transpose() - транспонирование матрицы
2.Реализован метод CalculateExpression(A, B, C), вычисляющий выражение: B' * A - 4 * C + B
<img width="735" height="160" alt="image" src="https://github.com/user-attachments/assets/3a0e0221-f9c0-4310-ba4c-52c9213b2617" />
<img width="504" height="258" alt="image" src="https://github.com/user-attachments/assets/49f9536d-0dfb-4f7b-871f-3defa5cb39fd" />


### Задание 4.
1.Реализован метод FillBincsFile(filename, number) - заполнение бинарного файла случайными числами от 0 до 100
2.Реализован метод MaxFromFile(filename) - поиск наибольшего модуля среди элементов с нечётными номерами (нумерация с 1)
3.В методе Main создан файл numbers.bin, заполнен 10 числами, и найден максимальный модуль
<img width="1600" height="95" alt="image" src="https://github.com/user-attachments/assets/01baf93d-999f-4dc9-819c-bd1a460cd57f" />


### Задание 6.
1.Реализован метод FillTextFile(filename, number) - заполнение текстового файла случайными числами 
2.Реализован метод AverageFromTextFile(filename) - вычисление среднего арифметического всех элементов файла
3.В методе Main создан файл numbers1.txt, заполнен 10 числами, и вычислено среднее арифметическое
<img width="783" height="144" alt="image" src="https://github.com/user-attachments/assets/b5e74efd-98e7-40e9-92f4-4ede81d813b8" />


### Задание 8.
1.Реализован метод CopyLinesWithoutLetters(sourceFile, destFile) - копирование в новый файл строк, в которых нет букв
2.В методе Main создан файл input.txt, содержащий строки с числами и текстом, и сформирован файл output.txt только со строками без букв
<img width="761" height="416" alt="image" src="https://github.com/user-attachments/assets/726d618c-396f-443e-ab06-4f1794af98d8" />
<img width="779" height="311" alt="image" src="https://github.com/user-attachments/assets/8ec16dbe-338f-404e-afff-a0b8144f844c" />

