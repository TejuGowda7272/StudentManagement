using System;
using System.Collections.Generic;
using System.Linq;

public class StudentManager
{
    private List<Student> students = new List<Student>();

    public void AddStudent()
    {
        Student student = new Student();
        Console.Write("Enter Student ID: ");
        student.Id = int.Parse(Console.ReadLine());

        Console.Write("Enter Name: ");
        student.Name = Console.ReadLine();

        Console.Write("Enter Age: ");
        student.Age = int.Parse(Console.ReadLine());

        Console.Write("Enter Course: ");
        student.Course = Console.ReadLine();

        students.Add(student);
        Console.WriteLine("Student added successfully!\n");
    }

    public void DisplayAll()
    {
        Console.WriteLine("Student List:");
        foreach (var s in students)
        {
            s.Display();
        }
    }

    public void SearchStudent()
    {
        Console.Write("Enter Student ID to search: ");
        int id = int.Parse(Console.ReadLine());
        var student = students.FirstOrDefault(s => s.Id == id);
        if (student != null)
        {
            Console.WriteLine("Student Found:");
            student.Display();
        }
        else
        {
            Console.WriteLine("Student not found.");
        }
    }

    public void DeleteStudent()
    {
        Console.Write("Enter Student ID to delete: ");
        int id = int.Parse(Console.ReadLine());
        var student = students.FirstOrDefault(s => s.Id == id);
        if (student != null)
        {
            students.Remove(student);
            Console.WriteLine("Student deleted successfully.");
        }
        else
        {
            Console.WriteLine("Student not found.");
        }
    }
}
