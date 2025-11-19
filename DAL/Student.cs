using System;

public class Student
{
    public string LastName { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public int Course { get; set; }
    public string StudentTicket { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; }

    public Student() { }

    public Student(string lastName, string firstName, int course, string studentTicket, DateTime birthDate)
    {
        LastName = lastName;
        FirstName = firstName;
        Course = course;
        StudentTicket = studentTicket;
        BirthDate = birthDate;
    }

    public override string ToString()
    {
        return $"{LastName} {FirstName}, Курс: {Course}, Квиток: {StudentTicket}, Д.Н.: {BirthDate:dd.MM.yyyy}";
    }
}