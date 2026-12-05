using UnityEngine;

public interface IMovementStrategy
{
    string MovementName { get; }
    float Speed { get; }
    void Move(Transform enemyTransform, float deltaTime);
}

public class SlowMovementStrategy : IMovementStrategy
{
    public string MovementName => "Повільна хода";
    public float Speed => 2.0f;

    public void Move(Transform enemyTransform, float deltaTime)
    {
        enemyTransform.position += Vector3.right * (Speed * deltaTime);
    }
}

public class FastMovementStrategy : IMovementStrategy
{
    public string MovementName => "Швидкий біг";
    public float Speed => 6.5f;

    public void Move(Transform enemyTransform, float deltaTime)
    {
        enemyTransform.position += Vector3.right * (Speed * deltaTime);
    }
}

public class DashMovementStrategy : IMovementStrategy
{
    public string MovementName => "Рух ривками (Dash)";
    public float Speed => 4.0f;
    private float timer;

    public void Move(Transform enemyTransform, float deltaTime)
    {
        timer += deltaTime;
        float dashMultiplier = (Mathf.FloorToInt(timer * 2f) % 2 == 0) ? 2.8f : 0.4f;
        enemyTransform.position += Vector3.right * (Speed * dashMultiplier * deltaTime);
    }
}