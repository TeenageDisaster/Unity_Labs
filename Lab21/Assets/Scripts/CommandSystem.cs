using System.Collections.Generic;
using UnityEngine;

public interface IGameCommand
{
    string Description { get; }
    void Execute();
    void Undo();
}

public class MoveCommand : IGameCommand
{
    private readonly Transform target;
    private readonly Vector3 delta;
    private Vector3 previousPos;

    public string Description => $"Move {delta:F1}";

    public MoveCommand(Transform target, Vector3 delta)
    {
        this.target = target;
        this.delta = delta;
    }

    public void Execute()
    {
        if (target == null) return;
        previousPos = target.position;
        target.position += delta;
        Debug.Log($"   [Command.Execute] {Description} -> позиція {target.position:F1}");
    }

    public void Undo()
    {
        if (target == null) return;
        target.position = previousPos;
        Debug.Log($"   [Command.Undo] Скасовано {Description} -> повернуто {target.position:F1}");
    }
}

public class AttackCommand : IGameCommand
{
    private readonly string actor;
    private readonly int damage;

    public string Description => $"{actor} Attack ({damage} DMG)";

    public AttackCommand(string actor, int damage)
    {
        this.actor = actor;
        this.damage = damage;
    }

    public void Execute()
        => Debug.Log($"   [Command.Execute] {Description} — завдано {damage} шкоди!");

    public void Undo()
        => Debug.Log($"   [Command.Undo] Відкочено дію '{Description}' (відновлено стабілізацію)");
}

public class CommandInvoker
{
    private readonly Stack<IGameCommand> history = new Stack<IGameCommand>();

    public int HistoryCount => history.Count;

    public void ExecuteCommand(IGameCommand command)
    {
        command.Execute();
        history.Push(command);
        GameManager.Instance?.NotifyAction($"Виконано команду: {command.Description}");
    }

    public void UndoLast()
    {
        if (history.Count == 0)
        {
            Debug.Log("   [CommandInvoker] Історія команд порожня — нічого скасовувати.");
            return;
        }
        IGameCommand last = history.Pop();
        last.Undo();
        GameManager.Instance?.NotifyAction($"Скасовано команду: {last.Description}");
    }
}