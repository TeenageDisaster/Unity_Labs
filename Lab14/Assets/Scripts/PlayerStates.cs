using UnityEngine;

public interface IState
{
    string StateName { get; }
    void Enter();
    void Update();
    void Exit();
}

public class IdleState : IState
{
    private readonly PlayerStateContext player;
    private float idleTimer;

    public string StateName => "Idle (Стоїть)";

    public IdleState(PlayerStateContext player)
    {
        this.player = player;
    }

    public void Enter()
    {
        idleTimer = 0f;
        player.SetAnimationState("Idle");
        Debug.Log($"[PlayerState -> Enter] Увійшли у стан: {StateName}");
    }

    public void Update()
    {
        idleTimer += Time.deltaTime;
        if (idleTimer >= 2.0f)
        {
            idleTimer = 0f;
            Debug.Log($"[PlayerState -> Update] {StateName}: гравець очікує та оглядається...");
        }
    }

    public void Exit()
    {
        player.StopAnimationState("Idle");
        Debug.Log($"[PlayerState -> Exit] Вихід зі стану: {StateName}");
    }
}

public class RunState : IState
{
    private readonly PlayerStateContext player;
    private float runLogTimer;

    public string StateName => "Run (Біжить)";

    public RunState(PlayerStateContext player)
    {
        this.player = player;
    }

    public void Enter()
    {
        runLogTimer = 0f;
        player.SetAnimationState("Run");
        Debug.Log($"[PlayerState -> Enter] Увійшли у стан: {StateName}");
    }

    public void Update()
    {
        player.transform.position += Vector3.forward * (4.0f * Time.deltaTime);
        runLogTimer += Time.deltaTime;
        if (runLogTimer >= 1.0f)
        {
            runLogTimer = 0f;
            Debug.Log($"[PlayerState -> Update] {StateName}: рух вперед (pos={player.transform.position:F1})");
        }
    }

    public void Exit()
    {
        player.StopAnimationState("Run");
        Debug.Log($"[PlayerState -> Exit] Вихід зі стану: {StateName}");
    }
}

public class JumpState : IState
{
    private readonly PlayerStateContext player;
    private float jumpDuration = 0.6f;
    private float elapsed;

    public string StateName => "Jump (Стрибає)";

    public JumpState(PlayerStateContext player)
    {
        this.player = player;
    }

    public void Enter()
    {
        elapsed = 0f;
        player.SetAnimationState("Jump");
        Debug.Log($"[PlayerState -> Enter] Увійшли у стан: {StateName}");
    }

    public void Update()
    {
        elapsed += Time.deltaTime;
        float heightOffset = Mathf.Sin(Mathf.Clamp01(elapsed / jumpDuration) * Mathf.PI) * 1.5f;
        Vector3 pos = player.transform.position;
        pos.y = player.BaseY + heightOffset;
        player.transform.position = pos;

        if (elapsed >= jumpDuration)
        {
            Debug.Log($"[PlayerState -> Update] {StateName}: приземлення завершено, повертаємось у Idle.");
            player.SetState(player.IdleState);
        }
    }

    public void Exit()
    {
        Vector3 pos = player.transform.position;
        pos.y = player.BaseY;
        player.transform.position = pos;
        player.StopAnimationState("Jump");
        Debug.Log($"[PlayerState -> Exit] Вихід зі стану: {StateName} (очищено анімацію стрибка)");
    }
}