using System;

namespace Lab2_Net
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Лабораторна робота №2 | Муха Роман\n");

            // Створення об'єкта класу Student
            Student student1 = new Student("Роман Муха", 20);
            student1.DisplayInfo();

            // Створення об'єкта з некоректними даними для перевірки валідації
            Student student2 = new Student("", -5);
            Console.WriteLine("Об'єкт з некоректними даними:");
            student2.DisplayInfo();

            Console.WriteLine("\nНатисніть будь-яку клавішу для завершення...");
            Console.ReadKey();
        }
    }
}