using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    private AudioSource musicSource;
    public bool IsMusicPlaying => musicSource != null && musicSource.isPlaying;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("[AudioManager] Виявлено дублікат — знищуємо зайвий об'єкт.");
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        musicSource = GetComponent<AudioSource>();
        musicSource.loop = true;
        musicSource.playOnAwake = false;

        if (musicSource.clip != null && !musicSource.isPlaying)
        {
            musicSource.Play();
            Debug.Log($"[AudioManager] Фонова музика запущена: {musicSource.clip.name}");
        }
        else
        {
            Debug.Log("[AudioManager] Готовий до відтворення фонової музики (AudioSource налаштовано).");
        }
    }

    public void SetVolume(float volume)
    {
        if (musicSource != null)
        {
            musicSource.volume = Mathf.Clamp01(volume);
            Debug.Log($"[AudioManager] Гучність музики встановлено на {musicSource.volume:F2}");
        }
    }
}