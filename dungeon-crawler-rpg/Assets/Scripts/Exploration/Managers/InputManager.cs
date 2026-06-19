using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class InputManager : MonoBehaviour
{
    public static InputManager Instance;

    private Controls controls;

    public InputMode CurrentMode { get; private set; }

    // =========================
    // VECTOR INPUTS
    // =========================

    public Vector2 Move { get; private set; }
    public Vector2 Navigate { get; private set; }

    // =========================
    // EVENTS
    // =========================

    public event Action OnInteract;
    public event Action OnPause;
    public event Action OnSubmit;
    public event Action OnCancel;
    public event Action OnReturnSafeZone;
    private float submitLock;

    public UIState LastCancelTarget => UIStackManager.Instance.Current;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        controls = new Controls();
    }

    private void Start()
    {
        SetMode(InputMode.Gameplay);
    }

    private void OnEnable()
    {
         if (controls == null)
        return;
        // =========================
        // GAMEPLAY
        // =========================

        controls.Gameplay.Move.performed += OnMovePerformed;
        controls.Gameplay.Move.canceled += OnMoveCanceled;

        controls.Gameplay.Interact.performed += OnInteractPerformed;

        controls.Gameplay.Pause.performed += OnPausePerformed;
        controls.Gameplay.ReturnSafeZone.performed += OnReturnSafeZonePerformed;

        // =========================
        // UI
        // =========================

        controls.UI.Navigate.performed += OnNavigatePerformed;
        controls.UI.Navigate.canceled += OnNavigateCanceled;

        controls.UI.Submit.performed += OnSubmitPerformed;
        controls.UI.Cancel.performed += OnCancelPerformed;

         controls.Enable();
    }

    private void OnDisable()
    {
        if (controls == null)
        return;
        // =========================
        // GAMEPLAY
        // =========================

        controls.Gameplay.Move.performed -= OnMovePerformed;
        controls.Gameplay.Move.canceled -= OnMoveCanceled;

        controls.Gameplay.Interact.performed -= OnInteractPerformed;

        controls.Gameplay.Pause.performed -= OnPausePerformed;
        controls.Gameplay.ReturnSafeZone.performed -= OnReturnSafeZonePerformed;

        // =========================
        // UI
        // =========================

        controls.UI.Navigate.performed -= OnNavigatePerformed;
        controls.UI.Navigate.canceled -= OnNavigateCanceled;

        controls.UI.Submit.performed -= OnSubmitPerformed;

        controls.UI.Cancel.performed -= OnCancelPerformed;

        controls.Disable();
    }

    // =========================
    // INPUT MODE
    // =========================

    public void SetMode(InputMode mode)
    {
        Debug.Log("SET MODE -> " + mode);

        CurrentMode = mode;

        controls.Gameplay.Disable();
        controls.UI.Disable();

        Move = Vector2.zero;
        Navigate = Vector2.zero;

        switch (mode)
        {
            case InputMode.Gameplay:
                controls.Gameplay.Enable();
                break;

            case InputMode.UI:
                controls.UI.Enable();
                break;

            case InputMode.Blocked:
                break;
        }

        Debug.Log("INPUT MODE: " + mode);
    }

    // =========================
    // CALLBACKS
    // =========================

    private void OnMovePerformed(InputAction.CallbackContext ctx)
    {
        Move = ctx.ReadValue<Vector2>();
    }

    private void OnMoveCanceled(InputAction.CallbackContext ctx)
    {
        Move = Vector2.zero;
    }

    private void OnInteractPerformed(InputAction.CallbackContext ctx)
{
    Debug.Log("INTERACT PRESSED");

    if (GameManager.Instance.CurrentState == GameState.Dialogue)
    {
        OnInteract?.Invoke();
        return;
    }

    if (CurrentMode == InputMode.UI)
        return;

    OnInteract?.Invoke();
}

    private void OnNavigatePerformed(InputAction.CallbackContext ctx)
    {
        Navigate = ctx.ReadValue<Vector2>();
    }

    private void OnNavigateCanceled(InputAction.CallbackContext ctx)
    {
        Navigate = Vector2.zero;
    }

   private void OnReturnSafeZonePerformed(InputAction.CallbackContext ctx)
    {
         Debug.Log("X ACTION DETECTED");

   string currentScene =
        SceneManager.GetActiveScene().name;

    if (TeleportConfirmUI.Instance == null)
    {
        Debug.LogError("TeleportConfirmUI NULL");
        return;
    }

    if (currentScene == "Level 1")
    {
        TeleportConfirmUI.Instance.Show(
            "SafeZone",
            "SafeZoneSpawn"
        );
    }
    else if (currentScene == "SafeZone")
    {
        TeleportConfirmUI.Instance.Show(
            "Level 1",
            "Teleport1Spawn"
        );
    }

    }

    private void OnPausePerformed(InputAction.CallbackContext ctx)
    {
        OnPause?.Invoke();
    }

    private void OnSubmitPerformed(InputAction.CallbackContext ctx)
    {
        Debug.Log("SUBMIT PRESSED");
        if (Time.time < submitLock) return;
        submitLock = Time.time + 0.15f;

        if (!DialogueManager.Instance.DialogueIsPlaying)
            return;

        DialogueUI ui = FindFirstObjectByType<DialogueUI>();

        if (ui != null)
        {
            if (ui.IsTyping())
            {
                ui.CompleteLine();
                return;
            }

            if (ui.HasChoicesVisible())
                return;
        }

        DialogueManager.Instance.Continue();
    }

    private void OnCancelPerformed(InputAction.CallbackContext ctx)
    {
        OnCancel?.Invoke();
    }
    
}