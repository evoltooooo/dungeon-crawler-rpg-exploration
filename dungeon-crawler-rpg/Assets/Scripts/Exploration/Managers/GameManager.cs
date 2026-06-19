using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [SerializeField] private GameState currentState = GameState.Exploration;
    private bool isFlowPaused;

    public GameState CurrentState => currentState;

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

    public void SetState(GameState newState)
    {
        
        currentState = newState;

        Debug.Log("Game State Changed To: " + currentState);
    }

    public bool IsDialoguePlaying()
    {
        return currentState == GameState.Dialogue;
    }

    public bool IsPauseMenuOpen()
    {
        return currentState == GameState.PauseMenu;
    }

    public bool IsInCutscene()
    {
        return currentState == GameState.Cutscene;
    }
}