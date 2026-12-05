using System.Collections.Generic;
using UnityEngine;

// Клас Student з інкапсуляцією (приватні поля + публічні властивості) та конструктором
public class Student
{
    private string name;
    private int age;
    private double grade;

    public string Name
    {
        get { return name; }
        set { name = value; }
    }

    public int Age
    {
        get { return age; }
        set { age = value; }
    }

    public double Grade
    {
        get { return grade; }
        set { grade = value; }
    }

    // Конструктор за замовчуванням
    public Student()
    {
        name = "Unknown";
        age = 18;
        grade = 0.0;
    }

    // Параметризований конструктор
    public Student(string n, int a, double g)
    {
        name = n;
        age = a;
        grade = g;
    }

    public void ShowInfo()
    {
        Debug.Log("Student: " + name + ", Age: " + age + ", Grade: " + grade);
    }
}

// Клас Rectangle для додаткового завдання
public class Rectangle
{
    public float width;
    public float height;

    public Rectangle(float w, float h)
    {
        width = w;
        height = h;
    }

    public float CalculateArea()
    {
        return width * height;
    }
}

public class Lab6_Classes : MonoBehaviour
{
    void Start()
    {
        // 1. Створення об'єкта та ініціалізація через властивості
        Student s1 = new Student();
        s1.Name = "Oleh";
        s1.Age = 20;
        s1.Grade = 92.5;
        Debug.Log("Name: " + s1.Name + ", Age: " + s1.Age + ", Grade: " + s1.Grade);
        s1.ShowInfo();

        // 2. Створення об'єктів через конструктор та демонстрація списку з 3 студентів
        Student s2 = new Student("Bohdan", 21, 88.0);
        Student s3 = new Student("Anna", 19, 95.5);

        List<Student> students = new List<Student> { s1, s2, s3 };
        Debug.Log("=== Список студентів (" + students.Count + ") ===");
        foreach (Student st in students)
        {
            st.ShowInfo();
        }

        // 3. Додаткове завдання: клас Rectangle та метод CalculateArea()
        Rectangle rect1 = new Rectangle(5f, 8f);
        Rectangle rect2 = new Rectangle(12.5f, 4f);
        Debug.Log("Rectangle 1 (" + rect1.width + " x " + rect1.height + ") Area = " + rect1.CalculateArea());
        Debug.Log("Rectangle 2 (" + rect2.width + " x " + rect2.height + ") Area = " + rect2.CalculateArea());
    }
}