using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public int Score { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("[GameManager] Виявлено дублікат — знищуємо зайвий об'єкт.");
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        Debug.Log($"[GameManager] Ініціалізовано (InstanceID: {GetInstanceID()}). Score = {Score}");
    }

    public void AddScore(int value)
    {
        Score += value;
        Debug.Log($"[GameManager] Додано +{value} очок. Поточний Score = {Score}");
    }

    public void ResetScore()
    {
        Score = 0;
        Debug.Log("[GameManager] Score скинуто до 0.");
    }

    public void ReloadCurrentScene()
    {
        Debug.Log("[GameManager] Перезапуск поточної сцени для перевірки Singleton...");
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}