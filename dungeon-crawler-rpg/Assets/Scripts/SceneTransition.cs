using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneTransition : MonoBehaviour
{
    public static SceneTransition Instance;

    private void Awake()
    {
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void LoadScene(string sceneName)
    {
        StartCoroutine(LoadRoutine(sceneName));
    }

    private IEnumerator LoadRoutine(string sceneName)
    {
        // disable input temporarily
        InputManager.Instance.SetMode(InputMode.Blocked);

        // reset systems
        UIStackManager.Instance.PopAll();
        GameManager.Instance.SetState(GameState.Exploration);

        Time.timeScale = 1f;

        yield return null; // wait 1 frame

        SceneManager.LoadScene(sceneName);

        yield return null;

        InputManager.Instance.SetMode(InputMode.Gameplay);
    }
}