using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerStateContext : MonoBehaviour
{
    private IState currentState;

    public IState IdleState { get; private set; }
    public IState RunState { get; private set; }
    public IState JumpState { get; private set; }

    public string CurrentStateName => currentState != null ? currentState.StateName : "None";
    public float BaseY { get; private set; }

    private Animator animator;

    private void Awake()
    {
        BaseY = transform.position.y;
        animator = GetComponent<Animator>();

        IdleState = new IdleState(this);
        RunState = new RunState(this);
        JumpState = new JumpState(this);

        SetState(IdleState);
    }

    private void Update()
    {
        if (Keyboard.current != null)
        {
            if (Keyboard.current.digit1Key.wasPressedThisFrame)
                SetState(IdleState);
            else if (Keyboard.current.digit2Key.wasPressedThisFrame)
                SetState(RunState);
            else if (Keyboard.current.digit3Key.wasPressedThisFrame)
                SetState(JumpState);
        }

        currentState?.Update();
    }

    public void SetState(IState newState)
    {
        if (newState == null || currentState == newState) return;

        string prevName = currentState != null ? currentState.StateName : "None";
        currentState?.Exit();
        currentState = newState;
        currentState.Enter();

        Debug.Log($"[UI / StateMonitor] Поточний стан гравця: {currentState.StateName} (попередній: {prevName})");
    }

    public void SetAnimationState(string stateFlag)
    {
        if (animator != null && animator.runtimeAnimatorController != null)
            animator.SetBool(stateFlag, true);
    }

    public void StopAnimationState(string stateFlag)
    {
        if (animator != null && animator.runtimeAnimatorController != null)
            animator.SetBool(stateFlag, false);
    }
}