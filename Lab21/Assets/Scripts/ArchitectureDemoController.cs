using UnityEngine;
using UnityEngine.InputSystem;

public class ArchitectureDemoController : MonoBehaviour
{
    [Header("Об'єкти сцени (опціонально)")]
    public GameObject enemyPrototype;
    public Transform playerAvatar;

    private GameFacade facade;
    private int extraSpawnCounter;

    private void Awake()
    {
        if (FindFirstObjectByType<GameManager>() == null)
            gameObject.AddComponent<GameManager>();
        if (FindFirstObjectByType<UIManager>() == null)
            gameObject.AddComponent<UIManager>();

        if (playerAvatar == null)
        {
            var playerObj = GameObject.CreatePrimitive(PrimitiveType.Cube);
            playerObj.name = "PlayerAvatar";
            playerObj.transform.position = new Vector3(0f, 0f, -1.5f);
            playerAvatar = playerObj.transform;
        }

        facade = new GameFacade(enemyPrototype, playerAvatar);
    }

    private void Start()
    {
        facade.StartGame();
        Debug.Log("[Lab21 Controls] F — спавн ворога (Factory), S — зміна стану Patrol/Attack (State), C — дія (Command), Z — Undo.");
    }

    private void Update()
    {
        if (Keyboard.current == null || facade == null) return;

        if (Keyboard.current.fKey.wasPressedThisFrame)
        {
            extraSpawnCounter++;
            Vector3 p = new Vector3(Random.Range(-3f, 3f), 0f, Random.Range(-1f, 1.5f));
            Color c = new Color(Random.Range(0.2f, 1f), Random.Range(0.2f, 1f), Random.Range(0.2f, 1f));
            facade.SpawnEnemy($"Raider_{extraSpawnCounter}", p, c);
        }

        if (Keyboard.current.sKey.wasPressedThisFrame)
            facade.SwitchEnemyState();

        if (Keyboard.current.cKey.wasPressedThisFrame)
            facade.PerformCommandAction();

        if (Keyboard.current.zKey.wasPressedThisFrame)
            facade.UndoLastAction();
    }
}