using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class PauseScreen : MonoBehaviour
{
    private VisualElement overlay;
    private Button resumeButton;
    private GameInputActions inputActions;

    private void Awake() => inputActions = new GameInputActions();

    private void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;
        root.pickingMode = PickingMode.Ignore;

        overlay = root.Q<VisualElement>("PauseOverlay");
        resumeButton = root.Q<Button>("ResumeButton");

        GameManager.Instance.OnPauseChanged += HandlePauseChanged;
        resumeButton.clicked += Resume;

        HandlePauseChanged(GameManager.Instance.IsPaused);

        inputActions.Menu.TogglePause.performed += TogglePause;
        inputActions.Menu.Enable();
    }

    private void OnDisable()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnPauseChanged -= HandlePauseChanged;

        resumeButton.clicked -= Resume;

        inputActions.Menu.TogglePause.performed -= TogglePause;
        inputActions.Menu.Disable();
    }

    private void HandlePauseChanged(bool paused) => overlay.EnableInClassList("shown", paused);

    private void TogglePause(InputAction.CallbackContext _) => GameManager.Instance.TogglePause();

    private void Resume() => GameManager.Instance.SetPaused(false);

    private void OnDestroy() => inputActions?.Dispose();
}