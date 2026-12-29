using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int m, n;

            Console.WriteLine("Введите число строк таблицы (от 5 до 20)");

            if (!int.TryParse(Console.ReadLine(), out m))
            {
                Console.WriteLine("Ошибка ввода");
                return;
            }
            else if (m < 5 || m > 20)
            {
                Console.WriteLine("Неверный диапазон");
                return;
            }

            Console.WriteLine("Введите число столбцов таблицы (от 5 до 20)");

            if (!int.TryParse(Console.ReadLine(), out n))
            {
                Console.WriteLine("Ошибка ввода");
                return;
            }
            else if (n < 5 || n > 20)
            {
                Console.WriteLine("Неверный диапазон");
                return;
            }

            Random rnd = new Random();

            int[,] matrix = new int[m, n];

            for (var i = 0; i < matrix.GetLength(0); i++)
                for (var j = 0; j < matrix.GetLength(1); j++)
                    matrix[i, j] = rnd.Next(100);

            PrintTable(matrix);

            CheckZero(matrix);

            CheckRows(matrix);

        }

        static void PrintTable(int[,] table)
        {
            for (var i = 0; i < table.GetLength(0); i++)
            {
                for (var j = 0; j < table.GetLength(1); j++)
                    Console.Write($"{table[i, j],2} ");

                Console.WriteLine();
            }
        }



        static void CheckZero(int[,] table)
        {
            var flag = false;

            for (var i = 0; i < table.GetLength(0); i++)
            {
                for (var j = 0; j < table.GetLength(1); j++)
                {
                    if (table[i, j] == 0)
                    {
                        Console.WriteLine($"Найден элемент, равный нулю. Индекс строки: {i}, индекс столбца: {j}");
                        flag = true;
                        continue;
                    }
                }
            }

            if (flag == false)
            {
                Console.WriteLine("Элементов, равных нулю нет");
            }
        }

        static void CheckRows(int[,] table)
        {
            for (var i = 0; i < table.GetLength(0); i++)
            {
                int even = 0;
                int odd = 0;
                for (var j = 0; j < table.GetLength(1); j++)
                {
                    if (table[i, j] % 2 == 0)
                    {
                        even += table[i, j];
                    }
                    else
                    {
                        odd += table[i, j];
                    }
                }
                int res = even - odd;
                Console.WriteLine($"Индекс строки:{i}. Разность равна: {res}");
            }
        }
    }
}


