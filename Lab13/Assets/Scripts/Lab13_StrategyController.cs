using UnityEngine;
using UnityEngine.InputSystem;

public class Lab13_StrategyController : MonoBehaviour
{
    public GameObject playerObject;
    public EnemyStrategyMover enemyMover;

    private IAttackStrategy currentAttackStrategy;

    private void Start()
    {
        if (playerObject == null)
            playerObject = gameObject;

        // Початкова демонстрація перемикання стратегій атаки та руху
        SetMeleeStrategy();
        PerformAttack();

        SetRangedStrategy();
        PerformAttack();

        SetMagicStrategy();
        PerformAttack();

        SetLightningStrategy();
        PerformAttack();

        SetMeleeStrategy();
    }

    private void Update()
    {
        if (Keyboard.current == null) return;

        // Перемикання стратегій атаки гравця: 1, 2, 3, 4
        if (Keyboard.current.digit1Key.wasPressedThisFrame)
        {
            SetMeleeStrategy();
            PerformAttack();
        }
        else if (Keyboard.current.digit2Key.wasPressedThisFrame)
        {
            SetRangedStrategy();
            PerformAttack();
        }
        else if (Keyboard.current.digit3Key.wasPressedThisFrame)
        {
            SetMagicStrategy();
            PerformAttack();
        }
        else if (Keyboard.current.digit4Key.wasPressedThisFrame)
        {
            SetLightningStrategy();
            PerformAttack();
        }

        // Виконання поточної атаки по Space або F
        if (Keyboard.current.spaceKey.wasPressedThisFrame || Keyboard.current.fKey.wasPressedThisFrame)
        {
            PerformAttack();
        }

        // Зміна стратегії руху ворога під час гри: Q / W / E
        if (enemyMover != null)
        {
            if (Keyboard.current.qKey.wasPressedThisFrame)
                enemyMover.SetMovementStrategy(new SlowMovementStrategy());
            else if (Keyboard.current.wKey.wasPressedThisFrame)
                enemyMover.SetMovementStrategy(new FastMovementStrategy());
            else if (Keyboard.current.eKey.wasPressedThisFrame)
                enemyMover.SetMovementStrategy(new DashMovementStrategy());
        }
    }

    public void SetAttackStrategy(IAttackStrategy strategy)
    {
        currentAttackStrategy = strategy;
        Debug.Log($"[Player] Активна стратегія атаки змінена на: {currentAttackStrategy.StrategyName}");
    }

    public void PerformAttack()
    {
        currentAttackStrategy?.Attack(playerObject);
    }

    public void SetMeleeStrategy() => SetAttackStrategy(new MeleeAttackStrategy());
    public void SetRangedStrategy() => SetAttackStrategy(new RangedAttackStrategy());
    public void SetMagicStrategy() => SetAttackStrategy(new MagicAttackStrategy());
    public void SetLightningStrategy() => SetAttackStrategy(new LightningStrikeStrategy());

    public void SetEnemySlow() => enemyMover?.SetMovementStrategy(new SlowMovementStrategy());
    public void SetEnemyFast() => enemyMover?.SetMovementStrategy(new FastMovementStrategy());
    public void SetEnemyDash() => enemyMover?.SetMovementStrategy(new DashMovementStrategy());
}