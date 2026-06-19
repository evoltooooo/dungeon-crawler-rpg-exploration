using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class SceneLoader : MonoBehaviour
{
    public static SceneLoader Instance;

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

    private void OnDestroy()
{
    Debug.Log("SCENE LOADER DESTROYED");
}

     public IEnumerator LoadScene(
        string sceneName,
        string spawnPoint)
    {
        Debug.Log("LOAD START");

    if (!string.IsNullOrEmpty(spawnPoint))
    {
        SpawnData.PendingSpawnPoint =
            spawnPoint;
    }

    yield return SceneManager.LoadSceneAsync(
        sceneName);

    Debug.Log("LOAD FINISHED");

    yield return null;

    if (EventSystem.current != null)
        EventSystem.current.SetSelectedGameObject(
            null);

    Debug.Log("SCENE READY");
        
}

}