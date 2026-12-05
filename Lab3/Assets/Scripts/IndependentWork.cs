using UnityEngine;

public class Lab3_IndependentWork : MonoBehaviour
{
    [Header("Параметри для самостійної роботи")]
    public int checkNumber = 17;
    public int nValue = 10;
    public int monthNumber = 12;

    void Start()
    {
        // 1. Визначення парності числа
        if (checkNumber % 2 == 0)
        {
            Debug.Log("[Task 1] Number " + checkNumber + " is EVEN (парне).");
        }
        else
        {
            Debug.Log("[Task 1] Number " + checkNumber + " is ODD (непарне).");
        }

        // 2. Сума чисел від 1 до N
        int sumToN = 0;
        for (int i = 1; i <= nValue; i++)
        {
            sumToN += i;
        }
        Debug.Log("[Task 2] Sum of numbers from 1 to " + nValue + " = " + sumToN);

        // 3. Визначення пори року за номером місяця (switch)
        switch (monthNumber)
        {
            case 12:
            case 1:
            case 2:
                Debug.Log("[Task 3] Month " + monthNumber + " -> Winter (Зима)");
                break;
            case 3:
            case 4:
            case 5:
                Debug.Log("[Task 3] Month " + monthNumber + " -> Spring (Весна)");
                break;
            case 6:
            case 7:
            case 8:
                Debug.Log("[Task 3] Month " + monthNumber + " -> Summer (Літо)");
                break;
            case 9:
            case 10:
            case 11:
                Debug.Log("[Task 3] Month " + monthNumber + " -> Autumn (Осінь)");
                break;
            default:
                Debug.Log("[Task 3] Invalid month number: " + monthNumber);
                break;
        }

        // 4. Таблиця множення на 5
        Debug.Log("[Task 4] Multiplication table for 5:");
        for (int i = 1; i <= 10; i++)
        {
            Debug.Log("5 x " + i + " = " + (5 * i));
        }
    }
}