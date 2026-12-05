using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public event Action OnGameStarted;
    public event Action<string, Vector3> OnEnemySpawned;
    public event Action<string> OnActionLogged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void StartGame()
    {
        Debug.Log("[GameManager/Singleton] Гру запущено. Сповіщаємо підписників (Observer)...");
        OnGameStarted?.Invoke();
    }

    public void NotifyEnemySpawned(string enemyName, Vector3 pos)
    {
        OnEnemySpawned?.Invoke(enemyName, pos);
    }

    public void NotifyAction(string message)
    {
        Debug.Log($"[GameManager/Event] {message}");
        OnActionLogged?.Invoke(message);
    }
}

public class UIManager : MonoBehaviour
{
    private void OnEnable()
    {
        if (GameManager.Instance == null) return;
        GameManager.Instance.OnGameStarted += HandleGameStarted;
        GameManager.Instance.OnEnemySpawned += HandleEnemySpawned;
        GameManager.Instance.OnActionLogged += HandleActionLogged;
    }

    private void OnDisable()
    {
        if (GameManager.Instance == null) return;
        GameManager.Instance.OnGameStarted -= HandleGameStarted;
        GameManager.Instance.OnEnemySpawned -= HandleEnemySpawned;
        GameManager.Instance.OnActionLogged -= HandleActionLogged;
    }

    private void HandleGameStarted()
        => Debug.Log("[UIManager/Observer] HUD оновлено: розпочато ігрову сесію!");

    private void HandleEnemySpawned(string enemyName, Vector3 pos)
        => Debug.Log($"[UIManager/Observer] Індикатор загрози: з'явився '{enemyName}' у {pos:F1}");

    private void HandleActionLogged(string msg)
        => Debug.Log($"[UIManager/Observer] Журнал подій: {msg}");
}