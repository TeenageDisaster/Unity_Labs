using UnityEngine;

public interface IAudioService
{
    string ApiName { get; }
    void PlayEffect(string clipName, float volume);
}

// Несумісне API №1: внутрішня аудіосистема Unity
public class UnityAudioApi
{
    public void TriggerUnityAudioSource(string soundId, float gain)
    {
        Debug.Log($"[UnityAudio API] Відтворення кліпу '{soundId}' через AudioSource (gain={gain:F2})");
    }
}

// Несумісне API №2: зовнішній аудіорушій FMOD
public class FmodAudioApi
{
    public void PlayFmodEvent(string eventPath, int dbLevel)
    {
        Debug.Log($"[FMOD API] Запуск події '{eventPath}' у FMOD Studio (level={dbLevel} dB)");
    }
}

public class UnityAudioAdapter : IAudioService
{
    private readonly UnityAudioApi unityAudio = new UnityAudioApi();
    public string ApiName => "UnityAudioAdapter";

    public void PlayEffect(string clipName, float volume)
    {
        unityAudio.TriggerUnityAudioSource(clipName, Mathf.Clamp01(volume));
    }
}

public class FmodAudioAdapter : IAudioService
{
    private readonly FmodAudioApi fmodAudio = new FmodAudioApi();
    public string ApiName => "FmodAudioAdapter";

    public void PlayEffect(string clipName, float volume)
    {
        int db = Mathf.RoundToInt(Mathf.Lerp(-24f, 0f, Mathf.Clamp01(volume)));
        fmodAudio.PlayFmodEvent($"event:/SFX/{clipName}", db);
    }
}