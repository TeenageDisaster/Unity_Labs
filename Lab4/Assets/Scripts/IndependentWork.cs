using System.Collections.Generic;
using UnityEngine;

public class Lab4_IndependentWork : MonoBehaviour
{
    [Header("1 & 3. Масив для пошуку мінімуму та суми парних чисел")]
    public int[] sampleArray = { 34, 12, 89, 5, 22, 41, 16 };

    [Header("4. Два списки для об'єднання в один")]
    public List<string> firstList = new List<string> { "Sword", "Shield", "Potion" };
    public List<string> secondList = new List<string> { "Bow", "Arrow", "Helmet" };

    void Start()
    {
        // 1. Пошук найменшого значення у масиві
        int minVal = sampleArray[0];
        for (int i = 1; i < sampleArray.Length; i++)
        {
            if (sampleArray[i] < minVal)
            {
                minVal = sampleArray[i];
            }
        }
        Debug.Log("[Task 1] Array: [" + string.Join(", ", sampleArray) + "] -> Min value = " + minVal);

        // 2. Список із 10 випадкових чисел та сортування методом Sort()
        List<int> randomNumbers = new List<int>();
        for (int i = 0; i < 10; i++)
        {
            randomNumbers.Add(Random.Range(1, 100));
        }
        Debug.Log("[Task 2] Random list (before Sort): [" + string.Join(", ", randomNumbers) + "]");

        randomNumbers.Sort();
        Debug.Log("[Task 2] Random list (after Sort):  [" + string.Join(", ", randomNumbers) + "]");

        // 3. Сума парних чисел у масиві
        int evenSum = 0;
        for (int i = 0; i < sampleArray.Length; i++)
        {
            if (sampleArray[i] % 2 == 0)
            {
                evenSum += sampleArray[i];
            }
        }
        Debug.Log("[Task 3] Sum of even numbers in array = " + evenSum);

        // 4. Об'єднання двох списків у один
        List<string> combinedList = new List<string>();
        combinedList.AddRange(firstList);
        combinedList.AddRange(secondList);

        Debug.Log("[Task 4] First list:  [" + string.Join(", ", firstList) + "]");
        Debug.Log("[Task 4] Second list: [" + string.Join(", ", secondList) + "]");
        Debug.Log("[Task 4] Combined list (" + combinedList.Count + " items): [" + string.Join(", ", combinedList) + "]");
    }
}