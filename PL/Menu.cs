using System;

public class Menu
{
    private readonly StudentService _service;

    public Menu()
    {
        _service = new StudentService("students.json");
    }

    public void MainMenu()
    {
        while (true)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("\n1. Додати студента");
            Console.WriteLine("2. Показати всіх студентів");
            Console.WriteLine("3. Знайти студентів 4-го курсу, народжених навесні");
            Console.WriteLine("0. Вихід");
            Console.Write("Оберіть опцію: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddStudentUI();
                    break;
                case "2":
                    ShowAllUI();
                    break;
                case "3":
                    ShowTaskUI();
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Невірний вибір.");
                    break;
            }
        }
    }

    private void AddStudentUI()
    {
        try
        {
            Console.Write("Прізвище: ");
            string lastName = Console.ReadLine();
            
            Console.Write("Ім'я: ");
            string firstName = Console.ReadLine();
            
            Console.Write("Курс: ");
            int course = int.Parse(Console.ReadLine());
            
            Console.Write("Студентський квиток: ");
            string ticket = Console.ReadLine();
            
            Console.Write("Дата народження (дд.мм.рррр): ");
            DateTime birthDate = DateTime.ParseExact(Console.ReadLine(), "dd.MM.yyyy", null);

            _service.AddStudent(new Student(lastName, firstName, course, ticket, birthDate));
            Console.WriteLine("Студента додано.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Помилка: {ex.Message}");
        }
    }

    private void ShowAllUI()
    {
        var students = _service.GetAll();
        foreach (var s in students)
        {
            Console.WriteLine(s);
        }
    }

    private void ShowTaskUI()
    {
        var result = _service.FindSpring4thYearStudents();
        Console.WriteLine($"Знайдено студентів: {result.Count}");
        foreach (var s in result)
        {
            Console.WriteLine(s);
        }
    }
}