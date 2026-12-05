using UnityEngine;

public class Lab3_ControlFlow : MonoBehaviour
{
    [Header("Умовні оператори")]
    public int score = 15;
    public int level = 2;

    [Header("Симуляція введення для do...while (зупинка на 0)")]
    public int[] userInputs = { 7, -3, 42, 0, 99 };

    void Start()
    {
        // 1. Проста умова if (score > 10)
        if (score > 10)
        {
            Debug.Log("[if] Score (" + score + ") exceeds 10!");
        }

        // 2. Альтернативна гілка if...else
        if (score > 10)
        {
            Debug.Log("[if...else] Great result! Score = " + score);
        }
        else
        {
            Debug.Log("[if...else] Score is 10 or less (" + score + "). Try again!");
        }

        // 3. Оператор switch-case для рівня складності
        switch (level)
        {
            case 1:
                Debug.Log("[switch] Level 1: Easy");
                break;
            case 2:
                Debug.Log("[switch] Level 2: Medium");
                break;
            case 3:
                Debug.Log("[switch] Level 3: Hard");
                break;
            default:
                Debug.Log("[switch] Invalid level (" + level + ")");
                break;
        }

        // 4. Цикл for: числа від 1 до 5
        string ascending = "";
        for (int i = 1; i <= 5; i++)
        {
            ascending += i + (i < 5 ? ", " : "");
        }
        Debug.Log("[for 1..5] " + ascending);

        // 5. Цикл while: ті самі числа у зворотному порядку (5..1)
        string descending = "";
        int countdown = 5;
        while (countdown >= 1)
        {
            descending += countdown + (countdown > 1 ? ", " : "");
            countdown--;
        }
        Debug.Log("[while 5..1] " + descending);

        // 6. Цикл do...while: читаємо значення, поки не зустрінемо 0
        int index = 0;
        int currentInput = 0;
        do
        {
            if (index < userInputs.Length)
            {
                currentInput = userInputs[index];
                Debug.Log("[do...while] Entered number: " + currentInput);
                index++;
            }
            else
            {
                currentInput = 0;
                Debug.Log("[do...while] End of input list, stopping with 0.");
            }
        } while (currentInput != 0);

        // 7. Додаткове завдання: сума парних чисел від 1 до 50
        int evenSum = 0;
        for (int n = 1; n <= 50; n++)
        {
            if (n % 2 == 0)
            {
                evenSum += n;
            }
        }
        Debug.Log("[Bonus for + if] Sum of even numbers from 1 to 50 = " + evenSum);
    }
}