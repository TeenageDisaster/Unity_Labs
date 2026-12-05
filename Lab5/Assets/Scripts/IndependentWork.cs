using UnityEngine;

public class Lab5_IndependentWork : MonoBehaviour
{
    [Header("Параметри для самостійної роботи")]
    public int numberToCheckPrime = 29;
    public int[] numbersArray = { 14, 67, 23, 91, 45, 8 };
    public string sampleText = "Unity Game Development";
    public int tableNumber = 7;

    void Start()
    {
        // 1. Перевірка, чи є число простим
        bool prime = IsPrime(numberToCheckPrime);
        Debug.Log("[Task 1] Is " + numberToCheckPrime + " a prime number? -> " + prime);

        // 2. Пошук найбільшого елемента масиву
        int maxElement = GetMaxElement(numbersArray);
        Debug.Log("[Task 2] Array: [" + string.Join(", ", numbersArray) + "] -> Max element = " + maxElement);

        // 3. Підрахунок кількості голосних букв у рядку
        int vowelsCount = CountVowels(sampleText);
        Debug.Log("[Task 3] Text: \"" + sampleText + "\" -> Vowels count = " + vowelsCount);

        // 4. Виведення таблиці множення для заданого числа
        PrintMultiplicationTable(tableNumber);
    }

    // 1. Метод перевірки простого числа
    bool IsPrime(int number)
    {
        if (number <= 1) return false;
        if (number == 2) return true;
        if (number % 2 == 0) return false;

        for (int i = 3; i * i <= number; i += 2)
        {
            if (number % i == 0)
            {
                return false;
            }
        }
        return true;
    }

    // 2. Метод пошуку найбільшого елемента масиву
    int GetMaxElement(int[] array)
    {
        int max = array[0];
        for (int i = 1; i < array.Length; i++)
        {
            if (array[i] > max)
            {
                max = array[i];
            }
        }
        return max;
    }

    // 3. Метод підрахунку голосних букв у рядку
    int CountVowels(string text)
    {
        int count = 0;
        string vowels = "aeiouyAEIOUYаеєиіїоуюяАЕЄИІЇОУЮЯ";

        foreach (char c in text)
        {
            if (vowels.IndexOf(c) >= 0)
            {
                count++;
            }
        }
        return count;
    }

    // 4. Метод виведення таблиці множення для заданого числа
    void PrintMultiplicationTable(int number)
    {
        Debug.Log("[Task 4] Multiplication table for " + number + ":");
        for (int i = 1; i <= 10; i++)
        {
            Debug.Log(number + " x " + i + " = " + (number * i));
        }
    }
}