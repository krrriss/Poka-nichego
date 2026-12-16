using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите количество элементов массива:");
            var n = int.Parse(Console.ReadLine());

            var array = new double[n];

            var random = new Random();

            for (var i = 0; i < array.Length; i++)
                array[i] = random.NextDouble() * 20 - 10;

            PrintArray(array);

            ChangeEvenNumbers(array);
            PrintArray(array);

            Console.WriteLine($"Корень из суммы квадратов: {GetSquareRoot(array):F3}");

            Console.WriteLine("Введите целое число k:");
            var k = int.Parse(Console.ReadLine());

            var newArray = GetSinArray(array, k);
            PrintArray(newArray);
        }

        static void PrintArray(double[] a)
        {
            foreach (var x in a)
                Console.Write($"{x:F3} ");

            Console.WriteLine();
        }

        static void ChangeEvenNumbers(double[] a)
        {
            for (var i = 0; i < a.Length; i++)
                if (a[i] % 2 == 0)
                    a[i] = Math.Abs(a[i]);
        }

        static double GetSquareRoot(double[] a)
        {
            double sum = 0;

            foreach (var x in a)
                sum += x * x;

            return Math.Sqrt(sum);
        }

        static double[] GetSinArray(double[] a, int k)
        {
            var b = new double[a.Length];

            for (var i = 0; i < a.Length; i++)
                b[i] = Math.Sin(k * a[i]);

            return b;
        }
    }
}
