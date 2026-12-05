using UnityEngine;

public class DataTypes : MonoBehaviour
{
    public string playerName = "Hero";
    public int health = 100;
    public float speed = 4.5f;
    public bool isAlive = true;

    public int numA = 10;
    public int numB = 4;

    void Start()
    {
        // Вивід змінних різних типів
        Debug.Log("Name: " + playerName);
        Debug.Log("Health: " + health);
        Debug.Log("Speed: " + speed);
        Debug.Log("Is Alive: " + isAlive);

        // Арифметичні операції: сума, різниця, добуток
        int sum = numA + numB;
        int diff = numA - numB;
        int product = numA * numB;

        Debug.Log("Sum (" + numA + " + " + numB + "): " + sum);
        Debug.Log("Difference (" + numA + " - " + numB + "): " + diff);
        Debug.Log("Product (" + numA + " * " + numB + "): " + product);

        // Логічна перевірка: чи здоров'я більше 0
        bool isHealthPositive = health > 0;
        Debug.Log("Health > 0: " + isHealthPositive);

        // Об'єднання рядків через '+'
        string statusMessage = "Player " + playerName + " has " + health + " HP";
        Debug.Log(statusMessage);
    }
}