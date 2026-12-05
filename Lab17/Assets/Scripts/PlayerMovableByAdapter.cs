using UnityEngine;

public class PlayerMovableByAdapter : MonoBehaviour
{
    public float moveSpeed = 5.0f;
    private IInputController inputController;
    private float logTimer;

    public void SetInputController(IInputController controller)
    {
        inputController = controller;
        Debug.Log($"[Player] Підключено джерело вводу: {inputController.SourceName}");
    }

    private void Update()
    {
        if (inputController == null) return;

        Vector2 move = inputController.ReadMoveVector();
        if (move.sqrMagnitude > 0.001f)
        {
            transform.position += new Vector3(move.x, 0f, move.y) * (moveSpeed * Time.deltaTime);
            logTimer += Time.deltaTime;
            if (logTimer >= 0.75f)
            {
                logTimer = 0f;
                Debug.Log($"[Player Move | {inputController.SourceName}] Рух ({move.x:F1}, {move.y:F1}) -> pos={transform.position:F2}");
            }
        }
    }
}