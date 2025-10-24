using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Globalization;
namespace ConsoleApp1
{
    internal class Program
    {
        private static List<Student> students = new List<Student>();
        private static string dataFile = "students.json";
        static void Main(string[] args)
        {
            LoadStudents();
            Console.WriteLine("=== СИСТЕМА УПРАВЛЕНИЯ СТУДЕНТАМИ ===");
            while (true)
            {
                ShowMenu();
                var choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        AddStudent();
                        break;
                    case "2":
                        ShowAllStudents();
                        break;
                    case "3":
                        EditStudent();
                        break;
                    case "4":
                        DeleteStudent();
                        break;
                    case "5":
                        SearchStudents();
                        break;
                    case "6":
                        SortStudents();
                        break;
                    case "7":
                        SaveStudents();
                        break;
                    case "8":
                        LoadStudentsFromFile();
                        break;
                    case "0":
                        Console.WriteLine("Выход из программы...");
                        return;
                    default:
                        Console.WriteLine("Неверный выбор! Попробуйте снова.");
                        break;
                }
                Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                Console.ReadKey();
                Console.Clear();
            }
        }
        static void ShowMenu()
        {
            Console.WriteLine("\n=== ГЛАВНОЕ МЕНЮ ===");
            Console.WriteLine("1. Добавить студента");
            Console.WriteLine("2. Показать всех студентов");
            Console.WriteLine("3. Редактировать студента");
            Console.WriteLine("4. Удалить студента");
            Console.WriteLine("5. Поиск студентов");
            Console.WriteLine("6. Сортировка студентов");
            Console.WriteLine("7. Сохранить в файл");
            Console.WriteLine("8. Загрузить из файла");
            Console.WriteLine("0. Выход");
            Console.Write("Выберите действие: ");
        }
        static void AddStudent()
        {
            Console.WriteLine("\n=== ДОБАВЛЕНИЕ СТУДЕНТА ===");

            try
            {
                Console.Write("Фамилия: ");
                string lastName = Console.ReadLine();
                Console.Write("Имя: ");
                string firstName = Console.ReadLine();
                Console.Write("Отчество: ");
                string middleName = Console.ReadLine();
                Console.Write("Возраст: ");
                if (!int.TryParse(Console.ReadLine(), out int age) || age < 16 || age > 100)
                {
                    Console.WriteLine("Ошибка: Возраст должен быть числом от 16 до 100!");
                    return;
                }
                Console.Write("Группа: ");
                string group = Console.ReadLine();
                Console.Write("Специальность: ");
                string specialty = Console.ReadLine();
                Console.Write("Средний балл: ");
                if (!double.TryParse(Console.ReadLine(), NumberStyles.Any, CultureInfo.InvariantCulture, out double averageGrade) || averageGrade < 0 || averageGrade > 5)
                {
                    Console.WriteLine("Ошибка: Средний балл должен быть числом от 0 до 5!");
                    return;
                }
                Console.Write("Дата поступления (дд.мм.гггг): ");
                if (!DateTime.TryParseExact(Console.ReadLine(), "dd.MM.yyyy", null, DateTimeStyles.None, out DateTime admissionDate))
                {
                    Console.WriteLine("Ошибка: Неверный формат даты!");
                    return;
                }
                int newId = students.Count > 0 ? students.Max(s => s.Id) + 1 : 1;
                Student newStudent = new Student(newId, lastName, firstName, middleName, age, group, specialty, averageGrade, admissionDate);
                students.Add(newStudent);
                Console.WriteLine($"\nСтудент успешно добавлен! ID: {newId}");
                SaveStudents();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при добавлении студента: {ex.Message}");
            }
        }
        static void ShowAllStudents()
        {
            Console.WriteLine("\n=== СПИСОК ВСЕХ СТУДЕНТОВ ===");

            if (students.Count == 0)
            {
                Console.WriteLine("Список студентов пуст.");
                return;
            }
            PrintStudentsTable(students);
        }
        static void EditStudent()
        {
            Console.WriteLine("\n=== РЕДАКТИРОВАНИЕ СТУДЕНТА ===");

            if (students.Count == 0)
            {
                Console.WriteLine("Список студентов пуст.");
                return;
            }
            ShowAllStudents();
            Console.Write("\nВведите ID студента для редактирования: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Ошибка: Неверный формат ID!");
                return;
            }
            var student = students.FirstOrDefault(s => s.Id == id);
            if (student == null)
            {
                Console.WriteLine("Студент с указанным ID не найден!");
                return;
            }
            try
            {
                Console.WriteLine($"\nРедактирование студента: {student.FullName}");
                Console.WriteLine("Оставьте поле пустым, чтобы не изменять значение.");
                Console.Write($"Фамилия [{student.LastName}]: ");
                string lastName = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(lastName)) student.LastName = lastName;
                Console.Write($"Имя [{student.FirstName}]: ");
                string firstName = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(firstName)) student.FirstName = firstName;
                Console.Write($"Отчество [{student.MiddleName}]: ");
                string middleName = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(middleName)) student.MiddleName = middleName;
                Console.Write($"Возраст [{student.Age}]: ");
                string ageInput = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(ageInput) && int.TryParse(ageInput, out int age) && age >= 16 && age <= 100)
                    student.Age = age;
                Console.Write($"Группа [{student.Group}]: ");
                string group = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(group)) student.Group = group;
                Console.Write($"Специальность [{student.Specialty}]: ");
                string specialty = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(specialty)) student.Specialty = specialty;
                Console.Write($"Средний балл [{student.AverageGrade}]: ");
                string gradeInput = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(gradeInput) && double.TryParse(gradeInput, NumberStyles.Any, CultureInfo.InvariantCulture, out double averageGrade) && averageGrade >= 0 && averageGrade <= 5)
                    student.AverageGrade = averageGrade;
                SaveStudents();
                Console.WriteLine("\nДанные студента успешно обновлены!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при редактировании студента: {ex.Message}");
            }
        }
        static void DeleteStudent()
        {
            Console.WriteLine("\n=== УДАЛЕНИЕ СТУДЕНТА ===");
            if (students.Count == 0)
            {
                Console.WriteLine("Список студентов пуст.");
                return;
            }
            ShowAllStudents();
            Console.Write("\nВведите ID студента для удаления: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Ошибка: Неверный формат ID!");
                return;
            }
            var student = students.FirstOrDefault(s => s.Id == id);
            if (student == null)
            {
                Console.WriteLine("Студент с указанным ID не найден!");
                return;
            }
            Console.Write($"Вы уверены, что хотите удалить студента {student.FullName}? (y/n): ");
            string confirmation = Console.ReadLine();
            if (confirmation.ToLower() == "y")
            {
                students.Remove(student);
                SaveStudents();
                Console.WriteLine("Студент успешно удален!");
            }
            else
            {
                Console.WriteLine("Удаление отменено.");
            }
        }
        static void SearchStudents()
        {
            Console.WriteLine("\n=== ПОИСК СТУДЕНТОВ ===");
            Console.WriteLine("1. По фамилии");
            Console.WriteLine("2. По группе");
            Console.WriteLine("3. По специальности");
            Console.WriteLine("4. По среднему баллу (выше указанного)");
            Console.Write("Выберите критерий поиска: ");
            string choice = Console.ReadLine();
            List<Student> searchResults = new List<Student>();
            switch (choice)
            {
                case "1":
                    Console.Write("Введите фамилию: ");
                    string lastName = Console.ReadLine();
                    searchResults = students.Where(s => s.LastName.Contains(lastName, StringComparison.OrdinalIgnoreCase)).ToList();
                    break;
                case "2":
                    Console.Write("Введите группу: ");
                    string group = Console.ReadLine();
                    searchResults = students.Where(s => s.Group.Contains(group, StringComparison.OrdinalIgnoreCase)).ToList();
                    break;
                case "3":
                    Console.Write("Введите специальность: ");
                    string specialty = Console.ReadLine();
                    searchResults = students.Where(s => s.Specialty.Contains(specialty, StringComparison.OrdinalIgnoreCase)).ToList();
                    break;
                case "4":
                    Console.Write("Введите минимальный средний балл: ");
                    if (double.TryParse(Console.ReadLine(), NumberStyles.Any, CultureInfo.InvariantCulture, out double minGrade))
                        searchResults = students.Where(s => s.AverageGrade >= minGrade).ToList();
                    else
                        Console.WriteLine("Ошибка: Неверный формат балла!");
                    break;
                default:
                    Console.WriteLine("Неверный выбор!");
                    return;
            }
            if (searchResults.Count == 0)
            {
                Console.WriteLine("Студенты по заданным критериям не найдены.");
            }
            else
            {
                Console.WriteLine($"\nНайдено студентов: {searchResults.Count}");
                PrintStudentsTable(searchResults);
            }
        }
        static void SortStudents()
        {
            Console.WriteLine("\n=== СОРТИРОВКА СТУДЕНТОВ ===");
            Console.WriteLine("1. По фамилии (А-Я)");
            Console.WriteLine("2. По фамилии (Я-А)");
            Console.WriteLine("3. По возрасту (по возрастанию)");
            Console.WriteLine("4. По возрасту (по убыванию)");
            Console.WriteLine("5. По среднему баллу (по убыванию)");
            Console.WriteLine("6. По среднему баллу (по возрастанию)");
            Console.WriteLine("7. По дате поступления (сначала новые)");
            Console.WriteLine("8. По дате поступления (сначала старые)");
            Console.Write("Выберите критерий сортировки: ");
            string choice = Console.ReadLine();
            List<Student> sortedStudents = new List<Student>(students);
            switch (choice)
            {
                case "1":
                    sortedStudents = students.OrderBy(s => s.LastName).ToList();
                    break;
                case "2":
                    sortedStudents = students.OrderByDescending(s => s.LastName).ToList();
                    break;
                case "3":
                    sortedStudents = students.OrderBy(s => s.Age).ToList();
                    break;
                case "4":
                    sortedStudents = students.OrderByDescending(s => s.Age).ToList();
                    break;
                case "5":
                    sortedStudents = students.OrderByDescending(s => s.AverageGrade).ToList();
                    break;
                case "6":
                    sortedStudents = students.OrderBy(s => s.AverageGrade).ToList();
                    break;
                case "7":
                    sortedStudents = students.OrderByDescending(s => s.AdmissionDate).ToList();
                    break;
                case "8":
                    sortedStudents = students.OrderBy(s => s.AdmissionDate).ToList();
                    break;
                default:
                    Console.WriteLine("Неверный выбор!");
                    return;
            }
            Console.WriteLine("\nОтсортированный список студентов:");
            PrintStudentsTable(sortedStudents);
        }
        static void PrintStudentsTable(List<Student> studentList)
        {
            Console.WriteLine("\n┌─────┬───────────────────┬─────┬──────────┬─────────────┬──────────────┬────────────┬──────────────┐");
            Console.WriteLine("│ ID  │ ФИО               │Возр.│ Группа   │Специальность│ Средний балл │   Дата     │  Статус      │");
            Console.WriteLine("├─────┼───────────────────┼─────┼──────────┼─────────────┼──────────────┼────────────┼──────────────┤");
            foreach (var student in studentList)
            {
                string status = student.AverageGrade >= 4.5 ? "Отличник" :
                               student.AverageGrade >= 4.0 ? "Хорошист" :
                               student.AverageGrade >= 3.0 ? "Удовлетв." : "Неуспевающий";

                Console.WriteLine($"│ {student.Id,-3} │ {student.FullName,-17} │ {student.Age,-3} │ {student.Group,-8} │ {student.Specialty,-11} │ {student.AverageGrade,-12:F2} │ {student.AdmissionDate:dd.MM.yyyy} │ {status,-12} │");
            }
            Console.WriteLine("└─────┴───────────────────┴─────┴──────────┴─────────────┴──────────────┴────────────┴──────────────┘");
            if (studentList.Count > 0)
            {
                double avgGrade = studentList.Average(s => s.AverageGrade);
                Console.WriteLine($"\nСредний балл по списку: {avgGrade:F2}");
            }
        }
        static void SaveStudents()
        {
            try
            {
                string json = JsonSerializer.Serialize(students, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(dataFile, json, Encoding.UTF8);
                Console.WriteLine($"\nДанные успешно сохранены в файл: {dataFile}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при сохранении: {ex.Message}");
            }
        }
        static void LoadStudents()
        {
            try
            {
                if (File.Exists(dataFile))
                {
                    string json = File.ReadAllText(dataFile, Encoding.UTF8);
                    students = JsonSerializer.Deserialize<List<Student>>(json) ?? new List<Student>();
                    Console.WriteLine($"\nЗагружено студентов: {students.Count}");
                }
                else
                {
                    Console.WriteLine("Файл данных не найден. Будет создан новый список.");
                    students = new List<Student>();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при загрузке: {ex.Message}");
                students = new List<Student>();
            }
        }
        static void LoadStudentsFromFile()
        {
            Console.Write("\nВведите имя файла для загрузки (students.json): ");
            string filename = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(filename)) filename = "students.json";
            try
            {
                if (File.Exists(filename))
                {
                    string json = File.ReadAllText(filename, Encoding.UTF8);
                    students = JsonSerializer.Deserialize<List<Student>>(json) ?? new List<Student>();
                    dataFile = filename;
                    Console.WriteLine($"\nЗагружено студентов: {students.Count} из файла {filename}");
                    SaveStudents(); // Сохраняем в основной файл
                }
                else
                {
                    Console.WriteLine($"Файл {filename} не найден!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при загрузке из файла: {ex.Message}");
            }
        }
    }
    public class Student
    {
        public int Id { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public int Age { get; set; }
        public string Group { get; set; }
        public string Specialty { get; set; }
        public double AverageGrade { get; set; }
        public DateTime AdmissionDate { get; set; }
        public string FullName => $"{LastName} {FirstName} {MiddleName}";

        public Student() { }

        public Student(int id, string lastName, string firstName, string middleName, int age, string group, string specialty, double averageGrade, DateTime admissionDate)
        {
            Id = id;
            LastName = lastName;
            FirstName = firstName;
            MiddleName = middleName;
            Age = age;
            Group = group;
            Specialty = specialty;
            AverageGrade = averageGrade;
            AdmissionDate = admissionDate;
        }
    }
}