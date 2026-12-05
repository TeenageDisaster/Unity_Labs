using UnityEngine;
using UnityEngine.InputSystem;

public class Lab17_AdapterController : MonoBehaviour
{
    public PlayerMovableByAdapter player;

    private OldInputAdapter oldAdapter;
    private NewInputController newInput;

    private IAudioService unityAudioAdapter;
    private IAudioService fmodAudioAdapter;
    private IAudioService activeAudio;

    private bool usingOldAdapter = true;
    private float demoTimer;

    private void Start()
    {
        var legacySystem = new OldInputSystem();
        legacySystem.SetFallbackAxis(1f, 0f);

        oldAdapter = new OldInputAdapter(legacySystem);
        newInput = new NewInputController();

        unityAudioAdapter = new UnityAudioAdapter();
        fmodAudioAdapter = new FmodAudioAdapter();
        activeAudio = unityAudioAdapter;

        if (player == null)
            player = FindFirstObjectByType<PlayerMovableByAdapter>();

        // Початкова демонстрація роботи адаптерів у консолі
        player?.SetInputController(oldAdapter);
        activeAudio.PlayEffect("footstep_metal", 0.8f);

        activeAudio = fmodAudioAdapter;
        activeAudio.PlayEffect("footstep_metal", 0.8f);

        player?.SetInputController(newInput);
    }

    private void Update()
    {
        demoTimer += Time.deltaTime;
        if (demoTimer >= 2.0f)
        {
            demoTimer = 0f;
            if (player != null)
            {
                Vector2 sample = player.GetComponent<PlayerMovableByAdapter>() != null
                    ? (usingOldAdapter ? oldAdapter.ReadMoveVector() : newInput.ReadMoveVector())
                    : Vector2.zero;
                Debug.Log($"[Adapter Status] Активний ввід: {(usingOldAdapter ? oldAdapter.SourceName : newInput.SourceName)} | Вектор: {sample} | Аудіо: {activeAudio.ApiName}");
            }
        }

        if (Keyboard.current == null) return;

        // Клавіша Tab — перемикання між старим адаптером і новою Input System
        if (Keyboard.current.tabKey.wasPressedThisFrame)
        {
            usingOldAdapter = !usingOldAdapter;
            player?.SetInputController(usingOldAdapter ? (IInputController)oldAdapter : newInput);
            activeAudio.PlayEffect("ui_switch", 0.75f);
        }

        // Клавіша M — перемикання аудіо-адаптера (UnityAudio <-> FMOD)
        if (Keyboard.current.mKey.wasPressedThisFrame)
        {
            activeAudio = activeAudio == unityAudioAdapter ? fmodAudioAdapter : unityAudioAdapter;
            Debug.Log($"[Audio Switch] Поточний аудіо-адаптер: {activeAudio.ApiName}");
            activeAudio.PlayEffect("laser_shot", 0.9f);
        }
    }
}