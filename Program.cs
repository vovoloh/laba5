using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace laba5
{
    public delegate void ErrorEventHandler(string message);

    internal class Program
    {
        interface IStudentInfo
        {
            void ShowInfo();
        }

        interface IGrade
        {
            double Average();
            bool HasExcellent();
        }

        class Student : IStudentInfo, IGrade
        {
            public string Institute;
            public int Course;
            public string Group;
            public string Name;
            public List<int> Grades;

            public Student(string name, List<int> grades, string group, int course, string institute)
            {
                Name = name;
                Grades = grades;
                Group = group;
                Course = course;
                Institute = institute;
            }

            public bool HasTwo()
            {
                try
                {
                    if (Grades.Count > 20)
                    {
                        int[] testArray = new int[5];
                        return testArray[10] == 2;
                    }
                    return Grades.Any(grade => grade == 2);
                }
                catch (IndexOutOfRangeException ex)
                {
                    throw new IndexOutOfRangeException($"Ошибка доступа к оценкам студента {Name}: {ex.Message}");
                }
            }

            public void ShowInfo()
            {
                Console.WriteLine($"{Name} | Институт: {Institute} | Группа: {Group} | Курс: {Course} | Оценки: {string.Join(",", Grades)}");
            }

            public double Average()
            {
                try
                {
                    if (Grades.Count == 0)
                    {
                        throw new DivideByZeroException("Нет оценок для расчета среднего балла");
                    }

                    int sum = 0;
                    foreach (int grade in Grades)
                    {
                        checked
                        {
                            sum += grade;
                        }
                    }

                    double avg = (double)sum / Grades.Count;
                    return avg;
                }
                catch (DivideByZeroException ex)
                {
                    throw new DivideByZeroException($"Ошибка расчета среднего балла для {Name}: {ex.Message}");
                }
                catch (OverflowException ex)
                {
                    throw new OverflowException($"Переполнение при расчете среднего балла для {Name}: {ex.Message}");
                }
            }

            public bool HasExcellent()
            {
                try
                {
                    if (Grades.Count > 20)
                    {
                        object obj = "test_string";
                        int num = (int)obj;
                    }

                    int countFive = Grades.Count(grade => grade == 5);
                    return countFive >= 3;
                }
                catch (InvalidCastException ex)
                {
                    throw new InvalidCastException($"Ошибка при проверке отличных оценок для {Name}: {ex.Message}");
                }
            }
        }

        class Group
        {
            public string Name;
            public List<Student> Students = new List<Student>();

            public Student GetStudent(int index)
            {
                try
                {
                    if (index < 0 || index >= Students.Count)
                        throw new IndexOutOfRangeException($"Студент с индексом {index} не найден в группе {Name}");
                    return Students[index];
                }
                catch (IndexOutOfRangeException ex)
                {
                    throw new IndexOutOfRangeException($"Ошибка доступа к студенту: {ex.Message}");
                }
            }
        }

        class Institute
        {
            public string Name;
            public List<Group> Groups = new List<Group>();
        }

        static List<Institute> institutes = new List<Institute>();
        static ErrorHandler errorHandler = new ErrorHandler();

        class ErrorHandler
        {
            public event ErrorEventHandler OnError;

            public void RunAllTests()
            {
                try { TestStackOverflow(); }
                catch (StackOverflowException ex) { OnError?.Invoke("StackOverflowException: " + ex.Message); }

                try { TestArrayTypeMismatch(); }
                catch (ArrayTypeMismatchException ex) { OnError?.Invoke("ArrayTypeMismatchException: " + ex.Message); }

                try { TestDivideByZero(); }
                catch (DivideByZeroException ex) { OnError?.Invoke("DivideByZeroException: " + ex.Message); }

                try { TestIndexOutOfRange(); }
                catch (IndexOutOfRangeException ex) { OnError?.Invoke("IndexOutOfRangeException: " + ex.Message); }

                try { TestInvalidCast(); }
                catch (InvalidCastException ex) { OnError?.Invoke("InvalidCastException: " + ex.Message); }

                try { TestOutOfMemory(); }
                catch (OutOfMemoryException ex) { OnError?.Invoke("OutOfMemoryException: " + ex.Message); }

                try { TestOverflow(); }
                catch (OverflowException ex) { OnError?.Invoke("OverflowException: " + ex.Message); }
            }

            void TestStackOverflow()
            {
                TestDeepRecursion(0);
            }

            void TestDeepRecursion(int depth)
            {
                if (depth > 1000)
                    throw new StackOverflowException("Переполнение стека при глубокой рекурсии");
                TestDeepRecursion(depth + 1);
            }

            void TestArrayTypeMismatch()
            {
                object[] array = new string[5];
                array[0] = 100;
            }

            void TestDivideByZero()
            {
                int a = 1;
                int b = 0;
                int c = a / b;
            }

            void TestIndexOutOfRange()
            {
                int[] arr = new int[3];
                int y = arr[10];
            }

            void TestInvalidCast()
            {
                object obj = "test_string";
                int num = (int)obj;
            }

            void TestOutOfMemory()
            {
                List<byte[]> memoryList = new List<byte[]>();
                while (true)
                {
                    memoryList.Add(new byte[10000000]);
                }
            }

            void TestOverflow()
            {
                checked
                {
                    int max = int.MaxValue;
                    int overflow = max + 1;
                }
            }
        }
        static void Main(string[] args)
        {
            errorHandler.OnError += ShowError;

            while (true)
            {
                Console.WriteLine("МЕНЮ");
                Console.WriteLine("1. Добавить институт");
                Console.WriteLine("2. Добавить группу");
                Console.WriteLine("3. Добавить студента");
                Console.WriteLine("4. Показать всех студентов");
                Console.WriteLine("5. Сохранить в файл");
                Console.WriteLine("6. Загрузить из файла");
                Console.WriteLine("7. Найти курс с наибольшим количеством исключенных студентов");
                Console.WriteLine("8. Проверить работу интерфейсов");
                Console.WriteLine("9. Тестирование исключений");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите пункт: ");
                string choice = Console.ReadLine();
                Console.WriteLine('\n');

                try
                {
                    switch (choice)
                    {
                        case "1": AddInstitute(); break;
                        case "2": AddGroup(); break;
                        case "3": AddStudent(); break;
                        case "4": ShowAllStudents(); break;
                        case "5": SaveToFile(); break;
                        case "6": LoadFromFile(); break;
                        case "7": FindCourseWithMostExpelled(); break;
                        case "8": DemonstrationInterfaces(); break;
                        case "9": errorHandler.RunAllTests(); break;
                        case "0": return;
                        default: Console.WriteLine("Неверный пункт меню!"); break;
                    }
                }
                catch (Exception ex)
                {
                    ShowError($"Общая ошибка в меню: {ex.Message}");
                }
            }
        }

        static void ShowError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Ошибка: {message}");
            Console.ResetColor();
        }

        static void AddInstitute()
        {
            try
            {
                Console.Write("Введите название института: ");
                string name = Console.ReadLine();

                if (name == "test_invalid_cast")
                {
                    object testObj = "invalid_cast_test";
                    int testInt = (int)testObj;
                }

                institutes.Add(new Institute { Name = name });
                Console.WriteLine("Институт добавлен");
            }
            catch (InvalidCastException ex)
            {
                throw new InvalidCastException($"Ошибка при добавлении института: {ex.Message}");
            }
        }

        static void AddGroup()
        {
            if (institutes.Count == 0)
            {
                Console.WriteLine("Нет институтов");
                return;
            }

            try
            {
                Console.WriteLine("Институты:");
                for (int i = 0; i < institutes.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {institutes[i].Name}");
                }
                Console.Write("Выберите номер института: ");
                int instIndex = int.Parse(Console.ReadLine()) - 1;
                Console.Write("Введите название группы: ");
                string name = Console.ReadLine();
                institutes[instIndex].Groups.Add(new Group { Name = name });
                Console.WriteLine("Группа добавлена");
            }
            catch (ArrayTypeMismatchException ex)
            {
                throw new ArrayTypeMismatchException($"Ошибка при добавлении группы: {ex.Message}");
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка при добавлении группы: {ex.Message}");
            }
        }

        static void AddStudent()
        {
            if (institutes.Count == 0)
            {
                Console.WriteLine("Нет институтов");
                return;
            }

            try
            {
                Console.WriteLine("Институты:");
                for (int i = 0; i < institutes.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {institutes[i].Name}");
                }
                Console.Write("Выберите номер института: ");
                int instIndex = int.Parse(Console.ReadLine()) - 1;

                if (institutes[instIndex].Groups.Count == 0)
                {
                    Console.WriteLine("Нет групп");
                    return;
                }

                Console.WriteLine("Группы:");
                for (int i = 0; i < institutes[instIndex].Groups.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {institutes[instIndex].Groups[i].Name}");
                }
                Console.Write("Выберите номер группы: ");
                int grpIndex = int.Parse(Console.ReadLine()) - 1;

                Console.Write("Введите фамилию студента: ");
                string lastName = Console.ReadLine();

                Console.Write("Введите оценки через запятую: ");
                string[] gradesInput = Console.ReadLine().Split(',');

                List<int> grades = new List<int>();
                foreach (string grade in gradesInput)
                {
                    checked
                    {
                        grades.Add(int.Parse(grade));
                    }
                }

                Console.Write("Введите курс: ");
                int course = int.Parse(Console.ReadLine());

                Student newStudent = new Student(lastName, grades,
                    institutes[instIndex].Groups[grpIndex].Name, course, institutes[instIndex].Name);
                institutes[instIndex].Groups[grpIndex].Students.Add(newStudent);
                Console.WriteLine("Студент добавлен");
            }
            catch (OverflowException ex)
            {
                throw new OverflowException($"Ошибка при добавлении студента: {ex.Message}");
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка при добавлении студента: {ex.Message}");
            }
        }

        static void ShowAllStudents()
        {
            bool studentsFound = false;

            try
            {
                if (institutes.Count > 20)
                {
                    List<byte[]> memoryHog = new List<byte[]>();
                    for (int i = 0; i < 100; i++)
                    {
                        memoryHog.Add(new byte[10000000]);
                    }
                }

                foreach (var institute in institutes)
                {
                    foreach (var group in institute.Groups)
                    {
                        if (group.Students.Count > 0)
                        {
                            studentsFound = true;
                            Console.WriteLine($"\nИнститут: {institute.Name}, Группа: {group.Name}");
                            foreach (Student student in group.Students)
                            {
                                student.ShowInfo();
                            }
                        }
                    }
                }

                if (!studentsFound)
                {
                    Console.WriteLine("Студентов нет");
                }
            }
            catch (OutOfMemoryException ex)
            {
                throw new OutOfMemoryException($"Ошибка при отображении студентов: {ex.Message}");
            }
        }

        static void SaveToFile()
        {
            try
            {
                Console.Write("Введите имя файла для сохранения: ");
                string filename = Console.ReadLine();

                using (StreamWriter writer = new StreamWriter(filename))
                {
                    foreach (var institute in institutes)
                    {
                        foreach (var group in institute.Groups)
                        {
                            foreach (Student student in group.Students)
                            {
                                writer.WriteLine($"{student.Name};{string.Join(",", student.Grades)};{student.Group};{student.Course};{student.Institute}");
                            }
                        }
                    }
                }
                Console.WriteLine("Данные сохранены");
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка при сохранении в файл: {ex.Message}");
            }
        }

        static void LoadFromFile()
        {
            try
            {
                Console.Write("Введите имя файла для загрузки: ");
                string filename = Console.ReadLine();
                if (filename == "студенты.тхт")
                {
                    DeepRecursion(0);
                }

                institutes.Clear();
                using (StreamReader reader = new StreamReader(filename))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        string[] parts = line.Split(';');
                        string[] gradesInput = parts[1].Split(',');
                        List<int> grades = gradesInput.Select(grade => int.Parse(grade)).ToList();

                        Student student = new Student(parts[0], grades, parts[2], int.Parse(parts[3]), parts[4]);

                        bool instituteExists = false;
                        foreach (var institute in institutes)
                        {
                            if (institute.Name == student.Institute)
                            {
                                bool groupExists = false;
                                foreach (var group in institute.Groups)
                                {
                                    if (group.Name == student.Group)
                                    {
                                        group.Students.Add(student);
                                        groupExists = true;
                                        break;
                                    }
                                }
                                if (!groupExists)
                                {
                                    Group newGroup = new Group { Name = student.Group };
                                    newGroup.Students.Add(student);
                                    institute.Groups.Add(newGroup);
                                }
                                instituteExists = true;
                                break;
                            }
                        }

                        if (!instituteExists)
                        {
                            Institute newInstitute = new Institute { Name = student.Institute };
                            Group newGroup = new Group { Name = student.Group };
                            newGroup.Students.Add(student);
                            newInstitute.Groups.Add(newGroup);
                            institutes.Add(newInstitute);
                        }
                    }
                }
                Console.WriteLine("Данные загружены");
            }
            catch (StackOverflowException ex)
            {
                throw new StackOverflowException($"Ошибка при загрузке из файла: {ex.Message}");
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка при загрузке из файла: {ex.Message}");
            }
        }

        static void DeepRecursion(int depth)
        {
            if (depth > 1000)
                throw new StackOverflowException("Глубокая рекурсия при загрузке файла");
            DeepRecursion(depth + 1);
        }

        static void FindCourseWithMostExpelled()
        {
            Dictionary<int, int> expelled = new Dictionary<int, int>();

            foreach (var institute in institutes)
            {
                foreach (var group in institute.Groups)
                {
                    foreach (Student student in group.Students)
                    {
                        if (student.HasTwo())
                        {
                            if (expelled.ContainsKey(student.Course))
                            {
                                expelled[student.Course]++;
                            }
                            else
                            {
                                expelled.Add(student.Course, 1);
                            }
                        }
                    }
                }
            }

            if (expelled.Count == 0)
            {
                Console.WriteLine("Нет студентов с двойками");
                return;
            }

            var maxCourse = expelled.OrderByDescending(x => x.Value).First();
            Console.WriteLine($"Курс {maxCourse.Key}: {maxCourse.Value} студентов с двойками");
        }

        static void DemonstrationInterfaces()
        {
            if (!institutes.Any() || !institutes.SelectMany(i => i.Groups).Any(g => g.Students.Any()))
            {
                Console.WriteLine("Нет студентов для проверки");
                return;
            }

            var student = institutes.First().Groups.First().Students.First();

            Console.WriteLine("Проверка интерфейсов:");
            student.ShowInfo();

            try
            {
                Console.WriteLine($"Средний балл: {student.Average()}");
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка при расчете среднего балла: {ex.Message}");
            }

            Console.WriteLine(student.HasExcellent() ? "Больше трех пятерок" : "Меньше трех пятерок");
        }
    }
}