using System.Collections.Generic;
using UnityEngine;

public class GameFacade
{
    private readonly EnemyFactory factory = new EnemyFactory();
    private readonly CommandInvoker invoker = new CommandInvoker();
    private readonly List<Enemy> activeEnemies = new List<Enemy>();
    private readonly GameObject enemyPrototype;
    private readonly Transform playerAvatar;
    private int stepIndex;

    public GameFacade(GameObject enemyPrototype, Transform playerAvatar)
    {
        this.enemyPrototype = enemyPrototype;
        this.playerAvatar = playerAvatar;
    }

    public void StartGame()
    {
        Debug.Log("=== [GameFacade] Старт гри через об'єднаний фасад ===");
        GameManager.Instance?.StartGame();
        SpawnEnemy("Scout", new Vector3(-2f, 0f, 0f), new Color(0.25f, 0.85f, 0.45f));
        SpawnEnemy("Brute", new Vector3(2f, 0f, 0f), new Color(0.9f, 0.3f, 0.25f));
        PerformCommandAction();
    }

    public void SpawnEnemy(string role, Vector3 pos, Color tint)
    {
        Enemy created = factory.CreateEnemy(enemyPrototype, role, pos, tint);
        activeEnemies.Add(created);
        GameManager.Instance?.NotifyEnemySpawned(created.EnemyName, created.transform.position);
    }

    public void PerformCommandAction()
    {
        stepIndex++;
        if (stepIndex % 2 == 1 && playerAvatar != null)
            invoker.ExecuteCommand(new MoveCommand(playerAvatar, new Vector3(0.5f, 0f, 0f)));
        else
            invoker.ExecuteCommand(new AttackCommand("Hero", 25));
    }

    public void SwitchEnemyState()
    {
        if (activeEnemies.Count == 0) return;
        foreach (var e in activeEnemies)
            e.ToggleState();
        GameManager.Instance?.NotifyAction($"Перемкнено стан ворогів -> {activeEnemies[activeEnemies.Count - 1].CurrentStateName}");
    }

    public void UndoLastAction()
    {
        invoker.UndoLast();
    }
}