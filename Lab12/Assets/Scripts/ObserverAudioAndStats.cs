using UnityEngine;

public class ObserverAudioAndStats : MonoBehaviour
{
    private int totalItemsCollected;

    private void OnEnable()
    {
        PlayerObserver.OnHealthChanged += HandleHealthSound;
        PlayerObserver.OnItemCollected += HandleItemUI;
        PlayerObserver.OnItemCollected += HandleItemSound;
        PlayerObserver.OnItemCollected += HandleItemStats;
    }

    private void OnDisable()
    {
        PlayerObserver.OnHealthChanged -= HandleHealthSound;
        PlayerObserver.OnItemCollected -= HandleItemUI;
        PlayerObserver.OnItemCollected -= HandleItemSound;
        PlayerObserver.OnItemCollected -= HandleItemStats;
    }

    private void HandleHealthSound(int currentHealth)
    {
        Debug.Log($"[AudioManager] Програно звук отримання шкоди (HP залишилось: {currentHealth})");
    }

    private void HandleItemUI(string itemName)
    {
        Debug.Log($"[ItemUI] Показано сповіщення на екрані: \"+{itemName}\"");
    }

    private void HandleItemSound(string itemName)
    {
        Debug.Log($"[AudioManager] Програно звук підбору предмета \"{itemName}\"");
    }

    private void HandleItemStats(string itemName)
    {
        totalItemsCollected++;
        Debug.Log($"[StatsSystem] Статистика оновлена: підібрано \"{itemName}\" (всього предметів: {totalItemsCollected})");
    }
}