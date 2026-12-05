using UnityEngine;

public class HealthUI : MonoBehaviour
{
    private void OnEnable()
    {
        PlayerObserver.OnHealthChanged += UpdateHealth;
    }

    private void OnDisable()
    {
        PlayerObserver.OnHealthChanged -= UpdateHealth;
    }

    private void UpdateHealth(int currentHealth)
    {
        Debug.Log($"[HealthUI] Інтерфейс оновлено -> Player health: {currentHealth}");
    }
}