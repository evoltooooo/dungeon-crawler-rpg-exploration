using UnityEngine;
using UnityEngine.SceneManagement;

public class BootstrapLoader : MonoBehaviour
{
    [SerializeField] private string firstScene = "SafeZone";

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
        CreateManagers();
        LoadFirstScene();
    }

    private void CreateManagers()
    {
        Debug.Log("CREATING MANAGERS");

        if (PlayerManager.Instance == null)
        {
            Debug.Log("CREATING PLAYER");
            new GameObject("PlayerManager").AddComponent<PlayerManager>();
        }

        if (InputManager.Instance == null)
        {
            Debug.Log("CREATING INPUT");
            new GameObject("InputManager").AddComponent<InputManager>();
        }

        if (GameManager.Instance == null)
        {
            Debug.Log("CREATING GAME MANAGER");
            new GameObject("GameManager").AddComponent<GameManager>();
        }

        if (UIStackManager.Instance == null)
        {
            Debug.Log("CREATING UI STACK");
            new GameObject("UIStackManager").AddComponent<UIStackManager>();
        }

        if (DialogueManager.Instance == null)
        {
            Debug.Log("CREATING DIALOGUE");
            new GameObject("DialogueManager").AddComponent<DialogueManager>();
        }

        if (InventoryManager.Instance == null)
        {
            Debug.Log("CREATING INVENTORY");
            new GameObject("InventoryManager").AddComponent<InventoryManager>();
        }

        if (CurrencyManager.Instance == null)
        {
            Debug.Log("CREATING CURRENCY");
            new GameObject("CurrencyManager").AddComponent<CurrencyManager>();
        }

        if (CutsceneManager.Instance == null)
        {
            Debug.Log("CREATING CUTSCENE");
            new GameObject("CutsceneManager").AddComponent<CutsceneManager>();
        }

        if (CutsceneTriggerManager.Instance == null)
        {
            Debug.Log("CREATING CUTSCENE TRIGGER");
            new GameObject("CutsceneTriggerManager").AddComponent<CutsceneTriggerManager>();
        }

        if (CutsceneCommandProcessor.Instance == null)
        {
            Debug.Log("CREATING CutsceneProcessor");
            new GameObject("CutsceneCommandProcessor").AddComponent<CutsceneCommandProcessor>();
        }

        if (CameraManager.Instance == null)
        {
            Debug.Log("CREATING CAMERA");
            new GameObject("CameraManager").AddComponent<CameraManager>();
        }

        if (EventFlagManager.Instance == null)
        {
            Debug.Log("CREATING EVENT");
            new GameObject("EventFlagManager").AddComponent<EventFlagManager>();
        }

        if (QuestManager.Instance == null)
        {
            Debug.Log("CREATING QUEST");
            new GameObject("QuestManager").AddComponent<QuestManager>();
        }
    }

    private void LoadFirstScene()
    {
        Debug.Log("LOADING SCENE: " + firstScene);
        SceneManager.LoadScene(firstScene);
    }
}