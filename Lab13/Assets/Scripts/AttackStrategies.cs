using UnityEngine;

public interface IAttackStrategy
{
    string StrategyName { get; }
    void Attack(GameObject attacker);
}

public class MeleeAttackStrategy : IAttackStrategy
{
    public string StrategyName => "Ближня атака (Меч)";

    public void Attack(GameObject attacker)
    {
        Debug.Log($"[Strategy -> {StrategyName}] {attacker.name} завдає швидкого удару мечем у ближньому бою!");
    }
}

public class RangedAttackStrategy : IAttackStrategy
{
    public string StrategyName => "Дальня атака (Лук)";

    public void Attack(GameObject attacker)
    {
        Debug.Log($"[Strategy -> {StrategyName}] {attacker.name} випускає прицільну стрілу на великій відстані!");
    }
}

public class MagicAttackStrategy : IAttackStrategy
{
    public string StrategyName => "Магічна атака (Вогняна куля)";

    public void Attack(GameObject attacker)
    {
        Debug.Log($"[Strategy -> {StrategyName}] {attacker.name} кастує вогняну кулю з ефектом області ураження!");
    }
}

// Нова стратегія додана окремим класом без модифікації коду гравця
public class LightningStrikeStrategy : IAttackStrategy
{
    public string StrategyName => "Додаткова стратегія (Удар блискавки)";

    public void Attack(GameObject attacker)
    {
        Debug.Log($"[Strategy -> {StrategyName}] {attacker.name} викликає розряд блискавки по цілі!");
    }
}