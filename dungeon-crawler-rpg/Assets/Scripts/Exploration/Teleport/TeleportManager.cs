using UnityEngine;

public class TeleportManager : MonoBehaviour
{
    public static TeleportManager Instance;

    private const int TELEPORT_COUNT = 3;

    private bool[] unlocked = new bool[TELEPORT_COUNT];

    private string[] targetScenes =
        new string[TELEPORT_COUNT];

    private string[] targetSpawnPoints =
        new string[TELEPORT_COUNT];

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);

        if (string.IsNullOrEmpty(targetScenes[0]))
        {
            unlocked[0] = true;

            targetScenes[0] = "Level 1";
            targetSpawnPoints[0] = "Teleport1Spawn";
        }
    }

    public void UnlockTeleport(
        int teleportId,
        string sceneName,
        string spawnPoint)
    {
        if (teleportId < 0 || teleportId >= TELEPORT_COUNT)
            return;

        unlocked[teleportId] = true;

        targetScenes[teleportId] = sceneName;
        targetSpawnPoints[teleportId] = spawnPoint;

        Debug.Log($"Teleport {teleportId} unlocked");
    }

    public bool IsUnlocked(int teleportId)
    {
        if (teleportId < 0 || teleportId >= TELEPORT_COUNT)
            return false;

        return unlocked[teleportId];
    }

    public string GetScene(int teleportId)
    {
        return targetScenes[teleportId];
    }

    public string GetSpawnPoint(int teleportId)
    {
        return targetSpawnPoints[teleportId];
    }
}