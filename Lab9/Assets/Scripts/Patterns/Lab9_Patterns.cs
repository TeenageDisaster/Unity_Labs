using System.Collections.Generic;
using UnityEngine;

// 1. Породжувальний патерн Singleton: GameManager
public class GameManager
{
    private static GameManager instance;
    public static GameManager Instance
    {
        get
        {
            if (instance == null)
            {
                instance = new GameManager();
            }
            return instance;
        }
    }

    public int score;
    public void AddScore(int value) => score += value;
}

// 2. Поведінковий патерн Observer: ISubscriber та EventManager
public interface ISubscriber
{
    void UpdateUI(string message);
}

public class EventManager
{
    private readonly List<ISubscriber> subscribers = new List<ISubscriber>();

    public void Subscribe(ISubscriber subscriber)
    {
        if (!subscribers.Contains(subscriber))
        {
            subscribers.Add(subscriber);
        }
    }

    public void Unsubscribe(ISubscriber subscriber)
    {
        subscribers.Remove(subscriber);
    }

    public void Notify(string message)
    {
        foreach (ISubscriber sub in subscribers)
        {
            sub.UpdateUI(message);
        }
    }
}

// Підписники на події (UI та Консоль) — додаткове завдання
public class UISubscriber : ISubscriber
{
    public void UpdateUI(string message)
    {
        Debug.Log($"[UI Panel] Оновлено інтерфейс: {message}");
    }
}

public class ConsoleLogSubscriber : ISubscriber
{
    public void UpdateUI(string message)
    {
        Debug.Log($"[Console Log] Подія зафіксована: {message}");
    }
}

// 3. Приклад без патерну (жорстка зв'язність між об'єктами)
public class TightlyCoupledPlayer
{
    public void PickUpItemWithoutPattern(string itemName, UISubscriber ui, ConsoleLogSubscriber log)
    {
        // Гравець змушений знати про конкретні класи UI та логера
        ui.UpdateUI($"Підібрано предмет: {itemName}");
        log.UpdateUI($"Гравець підібрав {itemName}");
    }
}

// 4. Самостійна робота: Singleton для налаштувань/аудіо та Observer для AchievementSystem
public class GameSettingsManager
{
    private static GameSettingsManager instance;
    public static GameSettingsManager Instance => instance ??= new GameSettingsManager();

    public float MusicVolume { get; set; } = 0.8f;
    public bool SubtitlesEnabled { get; set; } = true;

    public void ApplySettings(float volume, bool subtitles)
    {
        MusicVolume = volume;
        SubtitlesEnabled = subtitles;
        Debug.Log($"[Settings Singleton] MusicVolume = {MusicVolume:F2}, Subtitles = {SubtitlesEnabled}");
    }
}

public interface IAchievementObserver
{
    void OnEventRecorded(string eventType, int amount);
}

public class AchievementSystem : IAchievementObserver
{
    private int collectedItems;
    private bool firstCollectorUnlocked;

    public void OnEventRecorded(string eventType, int amount)
    {
        if (eventType == "ITEM_PICKED")
        {
            collectedItems += amount;
            Debug.Log($"[AchievementSystem] Прогрес збирача: {collectedItems} предметів.");
            if (!firstCollectorUnlocked && collectedItems >= 2)
            {
                firstCollectorUnlocked = true;
                Debug.Log("[AchievementSystem] Розблоковано досягнення: \"Досвідчений шукач\"!");
            }
        }
    }
}

public class Lab9_Patterns : MonoBehaviour
{
    void Start()
    {
        // 1. Демонстрація Singleton GameManager з різних місць
        GameManager.Instance.AddScore(100);
        GameManager.Instance.AddScore(50);
        Debug.Log($"[Singleton GameManager] Поточний рахунок: {GameManager.Instance.score} (Same instance: {ReferenceEquals(GameManager.Instance, new GameManager()) == false})");

        // 2. Порівняння з неструктурованим кодом (пряма залежність)
        var ui = new UISubscriber();
        var consoleLog = new ConsoleLogSubscriber();
        var legacyPlayer = new TightlyCoupledPlayer();
        Debug.Log("=== Порівняння: пряма взаємодія без патерну ===");
        legacyPlayer.PickUpItemWithoutPattern("Health Potion", ui, consoleLog);

        // 3. Патерн Observer + додаткове завдання (підбір предмета -> UI і консоль) + AchievementSystem
        EventManager events = new EventManager();
        AchievementSystem achievements = new AchievementSystem();

        events.Subscribe(ui);
        events.Subscribe(consoleLog);

        Debug.Log("=== Observer: гравець підбирає предмети ===");
        events.Notify("Гравець підібрав предмет: Ancient Key");
        achievements.OnEventRecorded("ITEM_PICKED", 1);

        events.Notify("Гравець підібрав предмет: Silver Coin");
        achievements.OnEventRecorded("ITEM_PICKED", 1);

        // 4. Самостійна робота: Singleton налаштувань
        Debug.Log("=== Самостійна робота: GameSettingsManager (Singleton) ===");
        GameSettingsManager.Instance.ApplySettings(0.65f, true);
    }
}