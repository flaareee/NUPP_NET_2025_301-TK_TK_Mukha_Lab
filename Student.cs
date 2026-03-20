using System;

namespace Lab2_Net
{
    public class Student
    {
        // Приватні поля (Інкапсуляція)
        private string _name;
        private int _age;

        // Властивості
        public string Name 
        { 
            get => _name; 
            set => _name = string.IsNullOrWhiteSpace(value) ? "Невідомо" : value; 
        }

        public int Age 
        { 
            get => _age; 
            set => _age = (value > 0 && value < 100) ? value : 18; 
        }

        // Конструктор
        public Student(string name, int age)
        {
            Name = name;
            Age = age;
        }

        // Метод для виведення інформації
        public void DisplayInfo()
        {
            Console.WriteLine($"Студент: {Name}, Вік: {Age}");
        }
    }
}