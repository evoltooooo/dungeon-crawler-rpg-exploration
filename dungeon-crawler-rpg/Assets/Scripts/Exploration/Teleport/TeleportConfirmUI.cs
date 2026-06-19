using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class TeleportConfirmUI : MonoBehaviour
{
    public static TeleportConfirmUI Instance;

    [Header("UI")]
    [SerializeField] private GameObject panel;
    [SerializeField] private Button yesButton;
    [SerializeField] private Button noButton;

    private string targetScene;
    private string spawnPoint;

    private void Awake()
    {
        Instance = this;

        panel.SetActive(false);
    }

    private void OnEnable()
    {
        if (InputManager.Instance != null)
        {
            InputManager.Instance.OnCancel += HandleCancel;
        }
    }

    private void OnDisable()
    {
        if (InputManager.Instance != null)
        {
            InputManager.Instance.OnCancel -= HandleCancel;
        }
    }


  public void Show(
    string sceneName,
    string spawnName = "")
{
    Debug.Log("SHOW UI");

    targetScene = sceneName;
    spawnPoint = spawnName;

    GameManager.Instance.SetState(
        GameState.PauseMenu);

    InputManager.Instance.SetMode(
        InputMode.UI);

    panel.SetActive(true);

    EventSystem.current.SetSelectedGameObject(
        null);

    StartCoroutine(SelectYesButton());
}

public void Yes()
{
    panel.SetActive(false);

    EventSystem.current.SetSelectedGameObject(null);

    GameManager.Instance.SetState(
        GameState.Exploration);

    InputManager.Instance.SetMode(
        InputMode.Gameplay);

    StartCoroutine(
        SceneLoader.Instance.LoadScene(
            targetScene,
            spawnPoint));
}

public void No()
{
    Debug.Log("NO CLICKED");

    panel.SetActive(false);

    if (EventSystem.current != null)
        EventSystem.current.SetSelectedGameObject(null);

    GameManager.Instance.SetState(
        GameState.Exploration);

    InputManager.Instance.SetMode(
        InputMode.Gameplay);
}
 
    private IEnumerator SelectYesButton()
{
    yield return new WaitForEndOfFrame();
    yield return null;

    if (EventSystem.current == null || yesButton == null)
        yield break;

    EventSystem.current.SetSelectedGameObject(null);

    // paksa UI rebuild dulu
    LayoutRebuilder.ForceRebuildLayoutImmediate(panel.GetComponent<RectTransform>());

    yield return null;

    EventSystem.current.SetSelectedGameObject(yesButton.gameObject);
}

    private void HandleCancel()
    {
        if (!panel.activeSelf)
            return;

        No();
    }
}