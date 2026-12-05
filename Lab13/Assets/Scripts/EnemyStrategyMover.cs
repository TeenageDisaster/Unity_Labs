using UnityEngine;

public class EnemyStrategyMover : MonoBehaviour
{
    private IMovementStrategy currentMovement;
    private Vector3 startPosition;

    private void Awake()
    {
        startPosition = transform.position;
        SetMovementStrategy(new SlowMovementStrategy());
    }

    public void SetMovementStrategy(IMovementStrategy strategy)
    {
        currentMovement = strategy;
        Debug.Log($"[EnemyMovement] Обрано стратегію руху: {currentMovement.MovementName} (швидкість: {currentMovement.Speed})");
    }

    public void ResetPosition()
    {
        transform.position = startPosition;
    }

    private void Update()
    {
        currentMovement?.Move(transform, Time.deltaTime);
    }
}