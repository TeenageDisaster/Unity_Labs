using UnityEngine;
using UnityEngine.InputSystem;

public class GameController : MonoBehaviour
{
    private readonly GameFacade game = new GameFacade();
    private readonly BattleFacade battle = new BattleFacade();

    private void Start()
    {
        // Клієнт працює лише з простими методами фасадів, не знаючи деталей 8 підсистем
        game.StartGame();
        battle.StartBattle("Кам'яний Голем", 100f);
        battle.PerformPlayerAttack();

        Debug.Log("[Lab19 Controls] Space — атака в бою, E — завершити бій (EndBattle), Escape / Q — вихід з гри (ExitGame).");
    }

    private void Update()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
            battle.PerformPlayerAttack();

        if (Keyboard.current.eKey.wasPressedThisFrame)
            battle.EndBattle();

        if (Keyboard.current.escapeKey.wasPressedThisFrame || Keyboard.current.qKey.wasPressedThisFrame)
            game.ExitGame();
    }
}