using System.Collections.Generic;
using UnityEngine;

public class Lab4_Arrays : MonoBehaviour
{
    [Header("1. Масив з 5 цілих чисел")]
    public int[] numbers = { 12, 45, 7, 29, 18 };

    [Header("2. Масив рядків (імена)")]
    public string[] names = { "Anna", "Bohdan", "Ira" };

    [Header("3. Список цін для тестування List<T>")]
    public List<int> initialPrices = new List<int> { 10, 20, 35, 8, 25 };
    public int priceToRemove = 8;

    [Header("4. Оцінки студента (5 оцінок, 0..100)")]
    public List<float> grades = new List<float> { 90f, 85f, 88f, 86.5f, 85f }; // середнє = 87.3

    void Start()
    {
        // --- 1. Створення, вивід та статистика масиву int ---
        Debug.Log("=== [1] Array of 5 integers ===");
        int sum = 0;
        int max = numbers[0];

        for (int i = 0; i < numbers.Length; i++)
        {
            Debug.Log("numbers[" + i + "] = " + numbers[i]);
            sum += numbers[i];
            if (numbers[i] > max)
            {
                max = numbers[i];
            }
        }

        float average = (float)sum / numbers.Length;
        Debug.Log("Array Sum = " + sum + " | Average = " + average.ToString("F2") + " | Max = " + max);

        // --- 2. Масив рядків і цикл foreach ---
        Debug.Log("=== [2] Array of names (foreach) ===");
        foreach (string personName in names)
        {
            Debug.Log("Hello, " + personName);
        }

        // --- 3. Робота зі списком List<int> prices ---
        Debug.Log("=== [3] List<int> prices: Add, Count, Remove, Contains, Filter ===");
        List<int> prices = new List<int>();
        foreach (int p in initialPrices)
        {
            prices.Add(p);
        }
        Debug.Log("Initial prices count = " + prices.Count + " | Items: [" + string.Join(", ", prices) + "]");

        // Видалення одного елемента методом Remove()
        bool removed = prices.Remove(priceToRemove);
        Debug.Log("Remove(" + priceToRemove + ") -> " + removed + " | New count = " + prices.Count +
                  " | After Remove: [" + string.Join(", ", prices) + "]");

        // Пошук елемента у списку
        if (prices.Contains(20))
        {
            Debug.Log("Value found (20 is present in prices)");
        }
        else
        {
            Debug.Log("Value 20 not found in prices");
        }

        // Фільтрація елементів > 10 у новий список results
        List<int> results = new List<int>();
        foreach (int p in prices)
        {
            if (p > 10)
            {
                results.Add(p);
            }
        }
        Debug.Log("Filtered results (prices > 10): [" + string.Join(", ", results) + "] (Count = " + results.Count + ")");

        // --- 4. Додаткове завдання: 5 оцінок студента та успішність ---
        Debug.Log("=== [4] Student grades & performance ===");
        if (grades.Count > 0)
        {
            float gradeSum = 0f;
            foreach (float g in grades)
            {
                gradeSum += g;
            }
            float avgGrade = gradeSum / grades.Count;

            string gradeLabel;
            if (avgGrade >= 85f)
            {
                gradeLabel = "Excellent";
            }
            else if (avgGrade >= 70f)
            {
                gradeLabel = "Good";
            }
            else if (avgGrade >= 60f)
            {
                gradeLabel = "Satisfactory";
            }
            else
            {
                gradeLabel = "Needs Improvement";
            }

            Debug.Log("Average = " + avgGrade.ToString("0.0") + " — Grade: " + gradeLabel);
        }
    }
}