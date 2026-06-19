using UnityEngine;
using UnityEngine.SceneManagement;

public class TeleportInput : MonoBehaviour
{
    private void Start()
    {
        InputManager.Instance.OnReturnSafeZone += OpenTeleport;
    }

    private void OpenTeleport()
    {
        if (TeleportConfirmUI.Instance == null)
            return;

        string currentScene =
            SceneManager.GetActiveScene().name;

        if (currentScene == "Level 1")
        {
            TeleportConfirmUI.Instance.Show(
                "SafeZone",
                "SafeZoneSpawn");
        }
        else if (currentScene == "SafeZone")
        {
            TeleportConfirmUI.Instance.Show(
                "Level 1",
                "Teleport1Spawn");
        }
    }

    private void OnDestroy()
    {
        if (InputManager.Instance != null)
        {
            InputManager.Instance.OnReturnSafeZone -= OpenTeleport;
        }
    }
}