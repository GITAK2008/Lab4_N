using System;
using System.Linq;

namespace Lab4
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Работа с обобщенным классом STUDENT ===\n");

            // Массив из 10 объектов STUDENT с номером группы типа int
            Student<int>[] students = new Student<int>[10];

            // Ввод данных с клавиатуры
            Console.WriteLine("Введите данные для 10 студентов:");
            for (int i = 0; i < students.Length; i++)
            {
                Console.WriteLine($"\n--- Студент {i + 1} ---");

                Console.Write("Фамилия и инициалы: ");
                string fullName = Console.ReadLine() ?? "Неизвестно";

                Console.Write("Номер группы: ");
                int groupNumber = int.Parse(Console.ReadLine()!);

                int[] grades = new int[5];
                Console.WriteLine("Введите 5 оценок:");
                for (int j = 0; j < 5; j++)
                {
                    Console.Write($"  Оценка {j + 1}: ");
                    grades[j] = int.Parse(Console.ReadLine()!);
                }

                students[i] = new Student<int>(fullName, groupNumber, grades);
            }

            // Сортировка по возрастанию среднего балла (IComparable)
            Array.Sort(students);

            Console.WriteLine("\n============================================");
            Console.WriteLine("Список студентов (отсортирован по среднему баллу):");
            Console.WriteLine("============================================");
            foreach (var student in students)
            {
                Console.WriteLine(student);
            }

            // Вывод студентов, имеющих только оценки 4 и 5
            Console.WriteLine("\n============================================");
            Console.WriteLine("Студенты, имеющие оценки только 4 и 5:");
            Console.WriteLine("============================================");
            bool found = false;
            foreach (var student in students)
            {
                if (student.HasOnlyGoodGrades())
                {
                    Console.WriteLine($"  {student.FullName}, группа: {student.GroupNumber}");
                    found = true;
                }
            }
            if (!found)
            {
                Console.WriteLine("  Таких студентов нет.");
            }

            // Демонстрация клонирования (ICloneable)
            Console.WriteLine("\n============================================");
            Console.WriteLine("Демонстрация клонирования (ICloneable):");
            Console.WriteLine("============================================");
            if (students.Length > 0)
            {
                Student<int> original = students[0];
                Student<int> clone = (Student<int>)original.Clone();

                Console.WriteLine("Оригинал: " + original);
                Console.WriteLine("Клон:     " + clone);

                // Изменяем клон, чтобы показать глубокое копирование
                clone.FullName = "Клонированный Студент";
                clone.Grades[0] = 2;

                Console.WriteLine("\nПосле изменения клона:");
                Console.WriteLine("Оригинал: " + original);
                Console.WriteLine("Клон:     " + clone);
            }

            // Демонстрация сортировки по номеру группы (IComparer)
            Console.WriteLine("\n============================================");
            Console.WriteLine("Сортировка по номеру группы (IComparer):");
            Console.WriteLine("============================================");
            Array.Sort(students, new StudentGroupComparer<int>());
            foreach (var student in students)
            {
                Console.WriteLine(student);
            }

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }

    /// <summary>
    /// Обобщенный класс STUDENT
    /// </summary>
    public class Student<T> : ICloneable, IComparable
        where T : IComparable
    {
        // Фамилия и инициалы
        public string FullName { get; set; }

        // Номер группы (обобщенное поле)
        public T GroupNumber { get; set; }

        // Успеваемость (массив из пяти элементов)
        public int[] Grades { get; set; }

        // Средний балл (вычисляемое свойство)
        public double AverageScore => Grades.Average();

        public Student(string fullName, T groupNumber, int[] grades)
        {
            if (grades == null || grades.Length != 5)
                throw new ArgumentException("Массив оценок должен содержать ровно 5 элементов.");

            FullName = fullName;
            GroupNumber = groupNumber;
            Grades = grades;
        }

        // Проверка: имеет ли студент только оценки 4 и 5
        public bool HasOnlyGoodGrades()
        {
            foreach (var grade in Grades)
            {
                if (grade != 4 && grade != 5)
                    return false;
            }
            return true;
        }

        // Реализация ICloneable — глубокое копирование
        public object Clone()
        {
            int[] gradesCopy = new int[Grades.Length];
            Array.Copy(Grades, gradesCopy, Grades.Length);
            return new Student<T>(FullName, GroupNumber, gradesCopy);
        }

        // Реализация IComparable — сортировка по возрастанию среднего балла
        public int CompareTo(object? obj)
        {
            if (obj is Student<T> other)
            {
                return this.AverageScore.CompareTo(other.AverageScore);
            }
            throw new ArgumentException("Объект не является экземпляром класса Student<T>");
        }

        public override string ToString()
        {
            string gradesStr = string.Join(", ", Grades);
            return $"{FullName} | Группа: {GroupNumber} | Оценки: [{gradesStr}] | Средний балл: {AverageScore:F2}";
        }
    }

    /// <summary>
    /// Класс для сортировки STUDENT по полю Номер группы (IComparer)
    /// </summary>
    public class StudentGroupComparer<T> : IComparer<Student<T>>
        where T : IComparable
    {
        public int Compare(Student<T>? x, Student<T>? y)
        {
            if (x == null || y == null)
                throw new ArgumentException("Некорректные значения для сравнения");

            return x.GroupNumber.CompareTo(y.GroupNumber);
        }
    }
}
