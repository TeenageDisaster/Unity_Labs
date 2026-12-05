using UnityEngine;

public class Lab5_Methods : MonoBehaviour
{
    [Header("Параметри для тестування методів")]
    public int multA = 6;
    public int multB = 7;
    public int squareInput = 9;
    public int refCounter = 10;
    public int[] sampleNumbers = { 3, 8, 12, 5, 14, 7, 20 };

    [Header("Три числа для додаткового завдання")]
    public float num1 = 14f;
    public float num2 = 27f;
    public float num3 = 19f;

    void Start()
    {
        // 1. Простий метод без параметрів
        Hello();

        // 2. Метод із параметрами
        GreetUser("Oleh");
        GreetUser("Bohdan");
        GreetUser("Anna");

        // 3. Метод, який повертає значення
        int product = Multiply(multA, multB);
        Debug.Log("[Multiply] " + multA + " * " + multB + " = " + product);

        // 4. Використання ключових слів out та ref
        Square(squareInput, out int squaredValue);
        Debug.Log("[out] Square of " + squareInput + " = " + squaredValue);

        int valueBeforeRef = refCounter;
        AddBonus(ref refCounter, 15);
        Debug.Log("[ref] Value changed from " + valueBeforeRef + " to " + refCounter);

        // 5. Метод з умовами і циклами (сума парних чисел масиву)
        int evenSum = SumEven(sampleNumbers);
        Debug.Log("[SumEven] Array: [" + string.Join(", ", sampleNumbers) + "] -> Even sum = " + evenSum);

        // 6. Додаткове завдання: мінімум, максимум і середнє з трьох чисел
        float minVal = MinOfThree(num1, num2, num3);
        float maxVal = MaxOfThree(num1, num2, num3);
        float avgVal = AverageOfThree(num1, num2, num3);
        Debug.Log("[Bonus 3 numbers: " + num1 + ", " + num2 + ", " + num3 + "] -> Min = " +
                  minVal + " | Max = " + maxVal + " | Average = " + avgVal.ToString("F2"));
    }

    // Простий метод без параметрів
    void Hello()
    {
        Debug.Log("[Hello] Hello, World!");
    }

    // Метод із параметром
    void GreetUser(string name)
    {
        Debug.Log("[GreetUser] Hello, " + name + "!");
    }

    // Метод, що повертає добуток двох чисел
    int Multiply(int a, int b)
    {
        return a * b;
    }

    // Метод із вихідним параметром out
    void Square(int value, out int result)
    {
        result = value * value;
    }

    // Метод із параметром за посиланням ref
    void AddBonus(ref int target, int bonus)
    {
        target += bonus;
    }

    // Метод із циклом та умовою для підрахунку суми парних елементів
    int SumEven(int[] numbers)
    {
        int sum = 0;
        foreach (int n in numbers)
        {
            if (n % 2 == 0)
            {
                sum += n;
            }
        }
        return sum;
    }

    // Додаткове завдання: мінімальне з трьох чисел
    float MinOfThree(float a, float b, float c)
    {
        float min = a;
        if (b < min) min = b;
        if (c < min) min = c;
        return min;
    }

    // Додаткове завдання: максимальне з трьох чисел
    float MaxOfThree(float a, float b, float c)
    {
        float max = a;
        if (b > max) max = b;
        if (c > max) max = c;
        return max;
    }

    // Додаткове завдання: середнє арифметичне трьох чисел
    float AverageOfThree(float a, float b, float c)
    {
        return (a + b + c) / 3f;
    }
}