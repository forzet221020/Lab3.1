using System;
using System.Collections.Generic;
using System.Linq;

public class StudentService
{
    private readonly EntityContext _context;
    private List<Student> _students;

    public StudentService(string filePath)
    {
        _context = new EntityContext(filePath);
        _students = _context.Load();
    }

    public void AddStudent(Student student)
    {
        if (student.Course < 1 || student.Course > 6)
        {
            throw new ArgumentException("Курс має бути від 1 до 6");
        }
        _students.Add(student);
        _context.Save(_students);
    }

    public List<Student> GetAll()
    {
        return _students;
    }

    public List<Student> FindSpring4thYearStudents()
    {
        return _students.Where(s => s.Course == 4 && 
                                   (s.BirthDate.Month == 3 || s.BirthDate.Month == 4 || s.BirthDate.Month == 5))
                        .ToList();
    }
}