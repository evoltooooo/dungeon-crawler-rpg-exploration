using System;
using System.Collections.Generic;
using UnityEngine;

public class UIStackManager : MonoBehaviour
{
    public static UIStackManager Instance;

    private Stack<UIState> stack = new();
    public event Action<UIState> OnStateChanged;

    public UIState Current =>
        stack.Count > 0 ? stack.Peek() : UIState.None;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);
    }

    // =========================
    // PUSH
    // =========================

    public void Push(UIState state)
    {
        stack.Push(state);

        Debug.Log("PUSH UI: " + state);

        ApplyInputMode();

        OnStateChanged?.Invoke(Current);
    }

    // =========================
    // POP
    // =========================

    public void Pop()
    {
        if (stack.Count > 0)
            stack.Pop();

        ApplyInputMode();

        OnStateChanged?.Invoke(Current); 
    }

    public void PopAll()
    {
        stack.Clear();
        ApplyInputMode();
        OnStateChanged?.Invoke(UIState.None);
    }

    // =========================
    // INPUT MODE
    // =========================

    private void ApplyInputMode()
    {
        Debug.Log("CURRENT UI STATE: " + Current);

        if (Current == UIState.None)
        {
            InputManager.Instance.SetMode(InputMode.Gameplay);
        }
        else
        {
            InputManager.Instance.SetMode(InputMode.UI);
        }
    }
}