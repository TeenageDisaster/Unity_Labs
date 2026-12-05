using System.Collections.Generic;
using UnityEngine;

// Клас Car із властивостями (марка, рік, пробіг), конструктором та методом Drive()
public class Car
{
    public string Brand { get; set; }
    public int Year { get; set; }
    public double Mileage { get; set; }

    public Car(string brand, int year, double mileage)
    {
        Brand = brand;
        Year = year;
        Mileage = mileage;
    }

    public void Drive(double distance)
    {
        if (distance > 0)
        {
            Mileage += distance;
            Debug.Log($"[Car] {Brand} ({Year}) drove {distance} km. New mileage: {Mileage} km");
        }
    }

    public void ShowCarInfo()
    {
        Debug.Log($"[Car Info] Brand: {Brand}, Year: {Year}, Mileage: {Mileage} km");
    }
}

// Клас Book із властивостями Title, Author, Year та методом DisplayInfo()
public class Book
{
    public string Title { get; set; }
    public string Author { get; set; }
    public int Year { get; set; }

    public Book(string title, string author, int year)
    {
        Title = title;
        Author = author;
        Year = year;
    }

    public void DisplayInfo()
    {
        Debug.Log($"[Book] \"{Title}\" — {Author} ({Year})");
    }
}

public class Lab6_IndependentWork : MonoBehaviour
{
    void Start()
    {
        // 1 & 3. Створення об'єктів Car через конструктор і виклик Drive()
        Car car1 = new Car("Toyota Corolla", 2019, 64500);
        Car car2 = new Car("Mazda CX-5", 2022, 28300);

        car1.ShowCarInfo();
        car1.Drive(120.5);

        car2.ShowCarInfo();
        car2.Drive(350);

        // 2 & 4. Створення кількох об'єктів Book і вивід інформації через цикл
        List<Book> books = new List<Book>
        {
            new Book("The C# Player's Guide", "RB Whitaker", 2022),
            new Book("Clean Code", "Robert C. Martin", 2008),
            new Book("Game Programming Patterns", "Robert Nystrom", 2014)
        };

        Debug.Log("=== Список книг ===");
        foreach (Book b in books)
        {
            b.DisplayInfo();
        }
    }
}