using UnityEngine;
using UnityEngine.InputSystem;

public interface IInputController
{
    string SourceName { get; }
    Vector2 ReadMoveVector();
}

// "Старий" / несумісний клас вводу
public class OldInputSystem
{
    private float fallbackHorizontal;
    private float fallbackVertical;

    public float GetLegacyHorizontal()
    {
        try
        {
            return Input.GetAxisRaw("Horizontal");
        }
        catch (System.InvalidOperationException)
        {
            return fallbackHorizontal;
        }
    }

    public float GetLegacyVertical()
    {
        try
        {
            return Input.GetAxisRaw("Vertical");
        }
        catch (System.InvalidOperationException)
        {
            return fallbackVertical;
        }
    }

    public bool PollLegacyKey(KeyCode key)
    {
        try
        {
            return Input.GetKey(key);
        }
        catch (System.InvalidOperationException)
        {
            return false;
        }
    }

    public void SetFallbackAxis(float x, float y)
    {
        fallbackHorizontal = x;
        fallbackVertical = y;
    }
}

// Адаптер: перетворює старий інтерфейс OldInputSystem у цільовий IInputController
public class OldInputAdapter : IInputController
{
    private readonly OldInputSystem legacyInput;

    public string SourceName => "Adapter -> OldInputSystem (Input.GetKey / Legacy)";

    public OldInputAdapter(OldInputSystem legacyInput)
    {
        this.legacyInput = legacyInput;
    }

    public Vector2 ReadMoveVector()
    {
        float x = legacyInput.GetLegacyHorizontal();
        float y = legacyInput.GetLegacyVertical();

        if (legacyInput.PollLegacyKey(KeyCode.A) || legacyInput.PollLegacyKey(KeyCode.LeftArrow)) x = -1f;
        if (legacyInput.PollLegacyKey(KeyCode.D) || legacyInput.PollLegacyKey(KeyCode.RightArrow)) x = 1f;
        if (legacyInput.PollLegacyKey(KeyCode.S) || legacyInput.PollLegacyKey(KeyCode.DownArrow)) y = -1f;
        if (legacyInput.PollLegacyKey(KeyCode.W) || legacyInput.PollLegacyKey(KeyCode.UpArrow)) y = 1f;

        if (Mathf.Approximately(x, 0f) && Mathf.Approximately(y, 0f) && Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) x -= 1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) x += 1f;
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) y -= 1f;
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) y += 1f;
        }

        return Vector2.ClampMagnitude(new Vector2(x, y), 1f);
    }
}

// Новий контролер вводу на базі Unity Input System
public class NewInputController : IInputController
{
    public string SourceName => "New Input System (UnityEngine.InputSystem)";

    public Vector2 ReadMoveVector()
    {
        if (Keyboard.current == null) return Vector2.zero;

        float x = 0f;
        float y = 0f;

        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) x -= 1f;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) x += 1f;
        if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) y -= 1f;
        if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) y += 1f;

        return Vector2.ClampMagnitude(new Vector2(x, y), 1f);
    }
}