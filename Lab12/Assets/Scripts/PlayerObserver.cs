using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerObserver : MonoBehaviour
{
    public static event Action<int> OnHealthChanged;
    public static event Action<string> OnItemCollected;

    [SerializeField] private int health = 100;
    [SerializeField] private int damageAmount = 15;
    private int itemCounter;

    private readonly string[] sampleItems = { "Health Potion", "Ancient Coin", "Iron Key", "Mana Crystal" };

    private void Update()
    {
        if (Keyboard.current == null) return;

        // Зменшення здоров'я при натисканні Space або H
        if (Keyboard.current.spaceKey.wasPressedThisFrame || Keyboard.current.hKey.wasPressedThisFrame)
        {
            TakeDamage(damageAmount);
        }

        // Підбір предмета при натисканні E або I (самостійна робота)
        if (Keyboard.current.eKey.wasPressedThisFrame || Keyboard.current.iKey.wasPressedThisFrame)
        {
            string itemName = sampleItems[itemCounter % sampleItems.Length];
            itemCounter++;
            CollectItem(itemName);
        }
    }

    public void TakeDamage(int amount)
    {
        health = Mathf.Max(0, health - amount);
        Debug.Log($"[Player] Отримано шкоду -{amount}. Поточне HP: {health}");
        OnHealthChanged?.Invoke(health);
    }

    public void CollectItem(string itemName)
    {
        Debug.Log($"[Player] Підібрано предмет: {itemName}");
        OnItemCollected?.Invoke(itemName);
    }
}