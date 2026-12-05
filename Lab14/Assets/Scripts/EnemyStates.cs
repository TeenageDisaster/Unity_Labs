using UnityEngine;

public interface IEnemyState
{
    string StateName { get; }
    void Enter();
    void Update();
    void Exit();
}

public class EnemyPatrolState : IEnemyState
{
    private readonly EnemyFSMController enemy;
    private int dir = 1;
    private float startX;
    private float logTimer;

    public string StateName => "Patrol (Патруль)";

    public EnemyPatrolState(EnemyFSMController enemy)
    {
        this.enemy = enemy;
        startX = enemy.transform.position.x;
    }

    public void Enter()
    {
        logTimer = 0f;
        enemy.PlayEnemyAnim("Patrol");
        Debug.Log($"[EnemyFSM -> Enter] Перехід у стан {StateName}");
    }

    public void Update()
    {
        if (enemy.transform.position.x > startX + enemy.patrolRange) dir = -1;
        else if (enemy.transform.position.x < startX - enemy.patrolRange) dir = 1;

        enemy.transform.position += Vector3.right * (dir * enemy.patrolSpeed * Time.deltaTime);

        logTimer += Time.deltaTime;
        if (logTimer >= 1.5f)
        {
            logTimer = 0f;
            Debug.Log($"[EnemyFSM -> Update] {StateName}: дистанція до гравця = {enemy.DistanceToPlayer:F2} м");
        }

        enemy.EvaluateDistanceTransitions();
    }

    public void Exit()
    {
        enemy.StopEnemyAnim("Patrol");
        Debug.Log($"[EnemyFSM -> Exit] Вихід зі стану {StateName}: анімацію патрулювання зупинено та очищено.");
    }
}

public class EnemyChaseState : IEnemyState
{
    private readonly EnemyFSMController enemy;
    private float logTimer;

    public string StateName => "Chase (Переслідування)";

    public EnemyChaseState(EnemyFSMController enemy)
    {
        this.enemy = enemy;
    }

    public void Enter()
    {
        logTimer = 0f;
        enemy.PlayEnemyAnim("Chase");
        Debug.Log($"[EnemyFSM -> Enter] Перехід у стан {StateName}");
    }

    public void Update()
    {
        if (enemy.playerTarget != null)
        {
            Vector3 toPlayer = (enemy.playerTarget.position - enemy.transform.position);
            toPlayer.y = 0f;
            if (toPlayer.sqrMagnitude > 0.01f)
            {
                enemy.transform.position += toPlayer.normalized * (enemy.chaseSpeed * Time.deltaTime);
            }
        }

        logTimer += Time.deltaTime;
        if (logTimer >= 1.0f)
        {
            logTimer = 0f;
            Debug.Log($"[EnemyFSM -> Update] {StateName}: переслідуємо гравця (дистанція = {enemy.DistanceToPlayer:F2} м)");
        }

        enemy.EvaluateDistanceTransitions();
    }

    public void Exit()
    {
        enemy.StopEnemyAnim("Chase");
        Debug.Log($"[EnemyFSM -> Exit] Вихід зі стану {StateName}: анімацію переслідування зупинено та очищено.");
    }
}

public class EnemyAttackState : IEnemyState
{
    private readonly EnemyFSMController enemy;
    private float attackCooldown;

    public string StateName => "Attack (Атака)";

    public EnemyAttackState(EnemyFSMController enemy)
    {
        this.enemy = enemy;
    }

    public void Enter()
    {
        attackCooldown = 0f;
        enemy.PlayEnemyAnim("Attack");
        Debug.Log($"[EnemyFSM -> Enter] Перехід у стан {StateName}");
    }

    public void Update()
    {
        attackCooldown -= Time.deltaTime;
        if (attackCooldown <= 0f)
        {
            attackCooldown = 1.0f;
            Debug.Log($"[EnemyFSM -> Update] {StateName}: ворог атакує гравця! (дистанція = {enemy.DistanceToPlayer:F2} м)");
        }

        enemy.EvaluateDistanceTransitions();
    }

    public void Exit()
    {
        enemy.StopEnemyAnim("Attack");
        Debug.Log($"[EnemyFSM -> Exit] Вихід зі стану {StateName}: анімацію атаки зупинено та очищено.");
    }
}