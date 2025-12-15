using System;
using System.Collections.Generic;
using System.Linq;

namespace StudentsLinqApp
{
    class Student
    {
        public string Name { get; set; } = string.Empty;
        public int Age { get; set; }
        public string Group { get; set; } = string.Empty;
        public double GPA { get; set; }

        public override string ToString()
        {
            return $"{Name}, Возраст: {Age}, Группа: {Group}, Средний балл: {GPA:F2}";
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            var students = new List<Student>
            {
                new Student { Name = "Анна",     Age = 20, Group = "ПИ-11", GPA = 4.8 },
                new Student { Name = "Борис",    Age = 19, Group = "ПИ-11", GPA = 3.5 },
                new Student { Name = "Виктор",  Age = 21, Group = "ПИ-12", GPA = 4.2 },
                new Student { Name = "Галина",  Age = 20, Group = "ПИ-12", GPA = 5.0 },
                new Student { Name = "Дмитрий", Age = 18, Group = "ПИ-11", GPA = 3.8 }
            };

            // 1. Все студенты, отсортированные по имени по алфавиту
            Console.WriteLine("1. Все студенты (по алфавиту):");
            students.OrderBy(s => s.Name)
                    .ToList()
                    .ForEach(s => Console.WriteLine(s));
            Console.WriteLine();

            // 2. Студенты группы "ПИ-11"
            Console.WriteLine("2. Студенты группы ПИ-11:");
            students.Where(s => s.Group == "ПИ-11")
                    .OrderBy(s => s.Name)
                    .ToList()
                    .ForEach(s => Console.WriteLine(s));
            Console.WriteLine();

            // 3. Студенты старше 19 лет
            Console.WriteLine("3. Студенты старше 19 лет:");
            students.Where(s => s.Age > 19)
                    .OrderBy(s => s.Age)
                    .ToList()
                    .ForEach(s => Console.WriteLine(s));
            Console.WriteLine();

            // 4. Студенты с средним баллом выше 4.0
            Console.WriteLine("4. Студенты с GPA > 4.0:");
            students.Where(s => s.GPA > 4.0)
                    .OrderByDescending(s => s.GPA)
                    .ToList()
                    .ForEach(s => Console.WriteLine(s));
            Console.WriteLine();

            // 5. Лучший студент (максимальный GPA)
            Console.WriteLine("5. Лучший студент по среднему баллу:");
            students.OrderByDescending(s => s.GPA)
                    .Take(1)
                    .ToList()
                    .ForEach(s => Console.WriteLine(s));
            Console.WriteLine();

            // 6. Средний балл по всем студентам
            Console.WriteLine("6. Средний балл по всем студентам:");
            double averageGpa = students.Average(s => s.GPA);
            Console.WriteLine($"{averageGpa:F2}");
            Console.WriteLine();

            // 7. Количество студентов в каждой группе
            Console.WriteLine("7. Количество студентов в каждой группе:");
            students.GroupBy(s => s.Group)
                    .Select(g => new { Group = g.Key, Count = g.Count() })
                    .OrderBy(g => g.Group)
                    .ToList()
                    .ForEach(g => Console.WriteLine($"{g.Group}: {g.Count} студентов"));
            Console.WriteLine();

            // 8. Имена студентов, отсортированные по убыванию среднего балла
            Console.WriteLine("8. Имена студентов (по убыванию GPA):");
            students.OrderByDescending(s => s.GPA)
                    .Select(s => s.Name)
                    .ToList()
                    .ForEach(name => Console.WriteLine(name));
            Console.WriteLine();

            // 9. Студенты младше 20 лет из группы ПИ-12
            Console.WriteLine("9. Студенты младше 20 лет из группы ПИ-12:");
            students.Where(s => s.Group == "ПИ-12" && s.Age < 20)
                    .ToList()
                    .ForEach(s => Console.WriteLine(s));
            Console.WriteLine();

            // 10. Топ-3 студента по среднему баллу
            Console.WriteLine("10. Топ-3 студента по среднему баллу:");
            students.OrderByDescending(s => s.GPA)
                    .Take(3)
                    .ToList()
                    .ForEach(s => Console.WriteLine(s));
            Console.WriteLine();

            Console.WriteLine("Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}