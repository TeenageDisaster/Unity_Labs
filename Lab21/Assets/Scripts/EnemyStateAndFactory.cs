using UnityEngine;

public interface IEnemyState
{
    string StateName { get; }
    void Enter(Enemy enemy);
    void Tick(Enemy enemy);
}

public class PatrolState : IEnemyState
{
    public string StateName => "Patrol";

    public void Enter(Enemy enemy)
        => Debug.Log($"   [State:Patrol] '{enemy.EnemyName}' патрулює периметр.");

    public void Tick(Enemy enemy)
    {
        Vector3 offset = new Vector3(Mathf.Sin(Time.time * 2f) * 0.02f, 0f, 0f);
        enemy.transform.position += offset;
    }
}

public class AttackState : IEnemyState
{
    public string StateName => "Attack";

    public void Enter(Enemy enemy)
        => Debug.Log($"   [State:Attack] '{enemy.EnemyName}' переходить у режим атаки!");

    public void Tick(Enemy enemy)
    {
        float pulse = 1f + Mathf.Sin(Time.time * 6f) * 0.05f;
        enemy.transform.localScale = enemy.BaseScale * pulse;
    }
}

public class Enemy : MonoBehaviour
{
    public string EnemyName = "Unit";
    public Vector3 BaseScale = Vector3.one;
    private IEnemyState currentState;

    public string CurrentStateName => currentState != null ? currentState.StateName : "None";

    private void Awake()
    {
        BaseScale = transform.localScale;
        SetState(new PatrolState());
    }

    private void Update()
    {
        currentState?.Tick(this);
    }

    public void SetState(IEnemyState nextState)
    {
        currentState = nextState;
        currentState.Enter(this);
    }

    public void ToggleState()
    {
        if (currentState is AttackState)
            SetState(new PatrolState());
        else
            SetState(new AttackState());
    }
}

public class EnemyFactory
{
    private int count;

    public Enemy CreateEnemy(GameObject prototypePrefab, string role, Vector3 position, Color tint)
    {
        GameObject obj = prototypePrefab != null
            ? Object.Instantiate(prototypePrefab, position, Quaternion.identity)
            : GameObject.CreatePrimitive(PrimitiveType.Capsule);

        obj.transform.position = position;
        obj.name = $"{role}_#{++count}";

        var rendererComp = obj.GetComponent<Renderer>();
        if (rendererComp != null)
            rendererComp.material.color = tint;

        var enemy = obj.GetComponent<Enemy>();
        if (enemy == null)
            enemy = obj.AddComponent<Enemy>();

        enemy.EnemyName = obj.name;
        enemy.BaseScale = obj.transform.localScale;
        return enemy;
    }
}