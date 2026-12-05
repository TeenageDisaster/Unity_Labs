using UnityEngine;

public class SettingsManager : MonoBehaviour
{
    public static SettingsManager Instance { get; private set; }

    private const string SoundVolumeKey = "Settings_SoundVolume";
    private const string GraphicsQualityKey = "Settings_GraphicsQuality";

    public float SoundVolume { get; private set; } = 0.8f;
    public int GraphicsQuality { get; private set; } = 2; // 0 - Low, 1 - Medium, 2 - High

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("[SettingsManager] Виявлено дублікат — знищуємо зайвий об'єкт.");
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        Load();
    }

    public void SetSoundVolume(float volume)
    {
        SoundVolume = Mathf.Clamp01(volume);
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetVolume(SoundVolume);
        }
    }

    public void SetGraphicsQuality(int qualityLevel)
    {
        int maxLevel = Mathf.Max(0, QualitySettings.names.Length - 1);
        GraphicsQuality = Mathf.Clamp(qualityLevel, 0, maxLevel);
        QualitySettings.SetQualityLevel(GraphicsQuality, true);
    }

    public void Save()
    {
        PlayerPrefs.SetFloat(SoundVolumeKey, SoundVolume);
        PlayerPrefs.SetInt(GraphicsQualityKey, GraphicsQuality);
        PlayerPrefs.Save();

        Debug.Log($"[SettingsManager] Збережено у PlayerPrefs: Volume = {SoundVolume:F2}, QualityLevel = {GraphicsQuality} ({QualitySettings.names[GraphicsQuality]})");
    }

    public void Load()
    {
        SoundVolume = PlayerPrefs.GetFloat(SoundVolumeKey, 0.8f);
        int defaultQuality = Mathf.Clamp(QualitySettings.GetQualityLevel(), 0, Mathf.Max(0, QualitySettings.names.Length - 1));
        GraphicsQuality = PlayerPrefs.GetInt(GraphicsQualityKey, defaultQuality);

        QualitySettings.SetQualityLevel(GraphicsQuality, true);
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetVolume(SoundVolume);
        }

        Debug.Log($"[SettingsManager] Завантажено з PlayerPrefs: Volume = {SoundVolume:F2}, QualityLevel = {GraphicsQuality} ({QualitySettings.names[GraphicsQuality]})");
    }
}