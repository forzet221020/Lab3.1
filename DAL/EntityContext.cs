using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

public class EntityContext
{
    private readonly string _filePath;

    public EntityContext(string filePath)
    {
        _filePath = filePath;
    }

    public void Save(List<Student> students)
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(students, options);
        File.WriteAllText(_filePath, json);
    }

    public List<Student> Load()
    {
        if (!File.Exists(_filePath))
        {
            return new List<Student>();
        }

        string json = File.ReadAllText(_filePath);
        if (string.IsNullOrEmpty(json))
        {
            return new List<Student>();
        }

        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var students = JsonSerializer.Deserialize<List<Student>>(json, options);
        return students ?? new List<Student>();
    }
}