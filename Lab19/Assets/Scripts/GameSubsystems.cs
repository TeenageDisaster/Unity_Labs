using UnityEngine;

public class AudioSystem
{
    public void PlayMusic(string trackName = "MainTheme")
        => Debug.Log($"[AudioSystem] Увімкнено фонову музику: '{trackName}'");

    public void StopMusic()
        => Debug.Log("[AudioSystem] Зупинено фонову музику");
}

public class SaveSystem
{
    public void LoadGame()
        => Debug.Log("[SaveSystem] Завантажено збереження гравця з профілю");

    public void SaveGame()
        => Debug.Log("[SaveSystem] Прогрес гри успішно збережено!");
}

public class UISystem
{
    public void ShowMainMenu()
        => Debug.Log("[UISystem] Відображено головне меню та HUD гравця");

    public void ShowExitBanner()
        => Debug.Log("[UISystem] Відображено екран завершення сесії");
}

// Додаткова підсистема (ускладнення): підключається до фасаду без зміни коду клієнта
public class AnalyticsSystem
{
    public void TrackEvent(string eventName)
        => Debug.Log($"[AnalyticsSystem] Відправлено телеметрію події: '{eventName}'");
}