using UnityEngine;

// Базовий клас Vehicle
public class Vehicle
{
    public string Brand { get; set; }
    public int MaxSpeed { get; set; }

    public Vehicle(string brand, int maxSpeed)
    {
        Brand = brand;
        MaxSpeed = maxSpeed;
    }

    public virtual void Move()
    {
        Debug.Log($"[Vehicle] {Brand} starts moving (max speed: {MaxSpeed} km/h).");
    }
}

// Похідний клас Car із властивістю EnginePower
public class Car : Vehicle
{
    public int EnginePower { get; set; } // к.с.

    public Car(string brand, int maxSpeed, int enginePower) : base(brand, maxSpeed)
    {
        EnginePower = enginePower;
    }

    public override void Move()
    {
        base.Move();
        Debug.Log($"   -> [Car] Engine ({EnginePower} HP) roars as {Brand} accelerates on the highway!");
    }
}

// Похідний клас Bicycle із властивістю NumberOfGears
public class Bicycle : Vehicle
{
    public int NumberOfGears { get; set; }

    public Bicycle(string brand, int maxSpeed, int numberOfGears) : base(brand, maxSpeed)
    {
        NumberOfGears = numberOfGears;
    }

    public override void Move()
    {
        base.Move();
        Debug.Log($"   -> [Bicycle] Rider pedals {Brand} using {NumberOfGears} gears along the bike lane!");
    }
}

public class Lab7_IndependentWork : MonoBehaviour
{
    void Start()
    {
        // Створення об'єктів похідних класів та збереження у масиві базового типу Vehicle[]
        Vehicle[] vehicles = new Vehicle[]
        {
            new Car("BMW M3", 250, 480),
            new Bicycle("Trek Marlin 7", 42, 18),
            new Car("Audi A4", 235, 204),
            new Bicycle("Giant Escape 3", 38, 21)
        };

        Debug.Log("=== Поліморфний рух транспорту (масив Vehicle[]) ===");
        foreach (Vehicle v in vehicles)
        {
            v.Move();
        }
    }
}