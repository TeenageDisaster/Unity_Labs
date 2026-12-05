using UnityEngine;

public class GameFacade
{
    private readonly AudioSystem audio = new AudioSystem();
    private readonly SaveSystem save = new SaveSystem();
    private readonly UISystem ui = new UISystem();
    private readonly AnalyticsSystem analytics = new AnalyticsSystem();

    public void StartGame()
    {
        Debug.Log("=== [GameFacade] Запуск гри через єдиний фасад ===");
        analytics.TrackEvent("session_start");
        audio.PlayMusic("Adventure_Theme");
        save.LoadGame();
        ui.ShowMainMenu();
        Debug.Log("[GameFacade] Усі підсистеми ініціалізовано (Game started through Facade)");
    }

    public void ExitGame()
    {
        Debug.Log("=== [GameFacade] Завершення гри через єдиний фасад ===");
        save.SaveGame();
        ui.ShowExitBanner();
        audio.StopMusic();
        analytics.TrackEvent("session_exit");
        Debug.Log("[GameFacade] Сесію коректно завершено (Game exited through Facade)");
    }
}