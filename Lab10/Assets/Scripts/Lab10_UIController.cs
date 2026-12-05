using UnityEngine;

public class Lab10_UIController : MonoBehaviour
{
    public void OnAddScoreClicked()
    {
        GameManager.Instance.AddScore(10);
    }

    public void OnSaveSettingsClicked()
    {
        SettingsManager.Instance.SetSoundVolume(0.65f);
        SettingsManager.Instance.SetGraphicsQuality(1);
        SettingsManager.Instance.Save();
        SettingsManager.Instance.Load();
    }

    public void OnReloadSceneClicked()
    {
        GameManager.Instance.ReloadCurrentScene();
    }
}