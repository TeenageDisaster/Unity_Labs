using UnityEngine;

public class EnemyFSMController : MonoBehaviour
{
    public Transform playerTarget;

    [Header("Дистанції переходів")]
    public float chaseRange = 8.0f;
    public float attackRange = 2.5f;

    [Header("Параметри руху")]
    public float patrolSpeed = 2.0f;
    public float chaseSpeed = 4.5f;
    public float patrolRange = 2.0f;

    public float DistanceToPlayer =>
        playerTarget != null ? Vector3.Distance(transform.position, playerTarget.position) : 999f;

    private IEnemyState currentState;
    public EnemyPatrolState PatrolState { get; private set; }
    public EnemyChaseState ChaseState { get; private set; }
    public EnemyAttackState AttackState { get; private set; }

    private Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>();

        PatrolState = new EnemyPatrolState(this);
        ChaseState = new EnemyChaseState(this);
        AttackState = new EnemyAttackState(this);
    }

    private void Start()
    {
        ChangeState(PatrolState);

        // Наочна демонстрація переходів FSM (Patrol -> Chase -> Attack -> Patrol) у лог консолі
        ChangeState(ChaseState);
        ChangeState(AttackState);
        ChangeState(PatrolState);
    }

    private void Update()
    {
        currentState?.Update();
    }

    public void EvaluateDistanceTransitions()
    {
        if (playerTarget == null) return;

        float dist = DistanceToPlayer;
        if (dist <= attackRange)
        {
            if (currentState != AttackState)
                ChangeState(AttackState);
        }
        else if (dist <= chaseRange)
        {
            if (currentState != ChaseState)
                ChangeState(ChaseState);
        }
        else
        {
            if (currentState != PatrolState)
                ChangeState(PatrolState);
        }
    }

    public void ChangeState(IEnemyState newState)
    {
        if (newState == null || currentState == newState) return;

        string fromName = currentState != null ? currentState.StateName : "None";
        currentState?.Exit();
        currentState = newState;
        currentState.Enter();

        Debug.Log($"[EnemyFSM Transition] {fromName}  ===>  {currentState.StateName}");
    }

    public void PlayEnemyAnim(string animName)
    {
        if (animator != null && animator.runtimeAnimatorController != null)
            animator.SetBool(animName, true);
    }

    public void StopEnemyAnim(string animName)
    {
        if (animator != null && animator.runtimeAnimatorController != null)
            animator.SetBool(animName, false);
    }
}