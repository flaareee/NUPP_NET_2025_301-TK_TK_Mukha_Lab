using System;

namespace Lab1_Net
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Лабораторна робота №1 | Виконав: Муха Роман");

            // Завдання 1: Обчислення виразу
            Console.Write("Введіть число x: ");
            double x = Convert.ToDouble(Console.ReadLine());
            double result = Math.Pow(x, 2) + Math.Sin(x);
            Console.WriteLine($"Результат виразу x^2 + sin(x) = {result:F2}");

            // Завдання 2: Робота з масивом
            int[] numbers = { 5, 12, 8, 20, 3 };
            int max = numbers[0];
            foreach (int n in numbers)
            {
                if (n > max) max = n;
            }
            Console.WriteLine($"Максимальний елемент масиву: {max}");

            Console.WriteLine("Натисніть будь-яку клавішу для виходу...");
            Console.ReadKey();
        }
    }
}