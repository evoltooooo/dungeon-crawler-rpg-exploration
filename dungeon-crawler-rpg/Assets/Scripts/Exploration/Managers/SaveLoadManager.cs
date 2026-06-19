using System;
using System.Collections;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.Cinemachine;
using LostMemories.Combat;

public class SaveLoadManager : MonoBehaviour
{
    public static SaveLoadManager Instance { get; private set; }

    public const int MaxSlots = 3;

    public bool IsProcessing { get; private set; }

    private string SaveFolderPath
    {
        get
        {
            string gameFolderPath =
                Path.GetFullPath(
                    Path.Combine(Application.dataPath, "..")
                );

            return Path.Combine(gameFolderPath, "Saves");
        }
    }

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

    private string GetSavePath(int slotNumber)
    {
        if (!Directory.Exists(SaveFolderPath))
        {
            Directory.CreateDirectory(SaveFolderPath);
        }

        return Path.Combine(
            SaveFolderPath,
            $"save_slot_{slotNumber}.json"
        );
    }

    // =========================
    // SAVE
    // =========================

    public async void SaveGame(int slotNumber)
    {
        await SaveGameAsync(slotNumber);
    }

    public void SaveGame()
    {
        SaveGame(1);
    }

    public async Task<bool> SaveGameAsync(int slotNumber)
    {
        if (IsProcessing)
        {
            Debug.LogWarning("Save gagal: proses save/load lain masih berjalan.");
            return false;
        }

        if (!IsValidSlot(slotNumber))
        {
            Debug.LogError("Save gagal: slot tidak valid.");
            return false;
        }

        PlayerMovement playerMovement = GetPlayerMovement();
        PlayerRuntime playerRuntime = PlayerRuntime.Instance;

        if (playerMovement == null)
        {
            Debug.LogError("Save gagal: PlayerMovement tidak ditemukan.");
            return false;
        }

        if (playerRuntime == null)
        {
            Debug.LogError("Save gagal: PlayerRuntime tidak ditemukan.");
            return false;
        }

        // Ambil data Unity di MAIN THREAD
        SaveData data = new SaveData();

        data.sceneName =
            SceneManager.GetActiveScene().name;

        data.playerCellX =
            playerMovement.CurrentCell.x;

        data.playerCellY =
            playerMovement.CurrentCell.y;

        data.facingX =
            playerMovement.FacingDirection.x;

        data.facingY =
            playerMovement.FacingDirection.y;

        data.currentHp =
            playerRuntime.CurrentHp;

        data.currentTp =
            playerRuntime.CurrentTp;

        data.saveTime =
            DateTime.Now.ToString("dd/MM/yyyy HH:mm");

        // JsonUtility tetap dijalankan di MAIN THREAD
        string json =
            JsonUtility.ToJson(data, true);

        string path =
            GetSavePath(slotNumber);

        IsProcessing = true;

        try
        {
            // Proses tulis file dipindah ke BACKGROUND THREAD
            await Task.Run(() =>
            {
                File.WriteAllText(path, json);
            });

            Debug.Log($"Game berhasil disimpan di File {slotNumber}.");
            Debug.Log("Lokasi file save: " + path);
            Debug.Log(json);

            return true;
        }
        catch (Exception exception)
        {
            Debug.LogError("Save gagal: " + exception.Message);
            return false;
        }
        finally
        {
            IsProcessing = false;
        }
    }

    // =========================
    // LOAD
    // =========================

    public async void LoadGame(int slotNumber)
    {
        if (IsProcessing)
        {
            Debug.LogWarning("Load gagal: proses save/load lain masih berjalan.");
            return;
        }

        if (!IsValidSlot(slotNumber))
        {
            Debug.LogError("Load gagal: slot tidak valid.");
            return;
        }

        if (!HasSaveFile(slotNumber))
        {
            Debug.LogWarning($"Load gagal: File {slotNumber} kosong.");
            return;
        }

        string path =
            GetSavePath(slotNumber);

        IsProcessing = true;

        string json = "";

        try
        {
            // Proses baca file dipindah ke BACKGROUND THREAD
            json = await Task.Run(() =>
            {
                return File.ReadAllText(path);
            });
        }
        catch (Exception exception)
        {
            Debug.LogError("Load gagal membaca file: " + exception.Message);
            IsProcessing = false;
            return;
        }

        SaveData data =
            JsonUtility.FromJson<SaveData>(json);

        if (data == null)
        {
            Debug.LogError("Load gagal: data save rusak atau kosong.");
            IsProcessing = false;
            return;
        }

        Debug.Log($"Load File {slotNumber}:");
        Debug.Log(json);

        StartCoroutine(
            LoadGameRoutine(data, slotNumber)
        );
    }

    public void LoadGame()
    {
        LoadGame(1);
    }

    private IEnumerator LoadGameRoutine(SaveData data, int slotNumber)
    {
        if (InputManager.Instance != null)
        {
            InputManager.Instance.SetMode(InputMode.Blocked);
        }

        if (UIStackManager.Instance != null)
        {
            UIStackManager.Instance.PopAll();
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.SetState(GameState.Exploration);
        }

        Time.timeScale = 1f;

        SpawnData.PendingSpawnPoint = null;

        AsyncOperation loadOperation =
            SceneManager.LoadSceneAsync(data.sceneName);

        while (!loadOperation.isDone)
        {
            yield return null;
        }

        yield return null;
        yield return null;

        PlayerMovement playerMovement = GetPlayerMovement();

        int safety = 0;

        while (playerMovement == null && safety < 30)
        {
            yield return null;

            playerMovement = GetPlayerMovement();

            safety++;
        }

        if (playerMovement == null)
        {
            Debug.LogError("Load gagal: PlayerMovement tidak ditemukan setelah scene dibuka.");

            FinishLoadProcess(false);

            yield break;
        }

        Vector2Int savedCell =
            new Vector2Int(
                data.playerCellX,
                data.playerCellY
            );

        playerMovement.SetCellPosition(savedCell);

        Vector2 savedFacing =
            new Vector2(
                data.facingX,
                data.facingY
            );

        if (savedFacing == Vector2.zero)
        {
            savedFacing = Vector2.down;
        }

        playerMovement.FaceDirection(savedFacing);
        playerMovement.SetControlLock(false);

        RestoreCameraAfterLoad(playerMovement);

        yield return null;

        RestoreCameraAfterLoad(playerMovement);

        PlayerRuntime playerRuntime =
            PlayerRuntime.Instance;

        if (playerRuntime != null)
        {
            playerRuntime.LoadStatsFromSave(
                data.currentHp,
                data.currentTp
            );
        }
        else
        {
            Debug.LogWarning("PlayerRuntime tidak ditemukan saat load HP/TP.");
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.SetState(GameState.Exploration);
        }

        if (InputManager.Instance != null)
        {
            InputManager.Instance.SetMode(InputMode.Gameplay);
        }

        Debug.Log($"Load File {slotNumber} selesai.");

        FinishLoadProcess(true);
    }

    private void FinishLoadProcess(bool success)
    {
        IsProcessing = false;

        if (!success)
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.SetState(GameState.Exploration);
            }

            if (InputManager.Instance != null)
            {
                InputManager.Instance.SetMode(InputMode.Gameplay);
            }

            Time.timeScale = 1f;
        }
    }

    // =========================
    // CHECK SAVE FILE
    // =========================

    public bool HasSaveFile(int slotNumber)
    {
        if (!IsValidSlot(slotNumber))
            return false;

        return File.Exists(GetSavePath(slotNumber));
    }

    public bool HasSaveFile()
    {
        return HasSaveFile(1);
    }

    public bool HasAnySaveFile()
    {
        for (int i = 1; i <= MaxSlots; i++)
        {
            if (HasSaveFile(i))
                return true;
        }

        return false;
    }

    public SaveData GetSaveData(int slotNumber)
    {
        if (!HasSaveFile(slotNumber))
            return null;

        try
        {
            string json =
                File.ReadAllText(GetSavePath(slotNumber));

            return JsonUtility.FromJson<SaveData>(json);
        }
        catch (Exception exception)
        {
            Debug.LogWarning(
                $"Gagal membaca data slot {slotNumber}: {exception.Message}"
            );

            return null;
        }
    }

    public SaveData GetSaveData()
    {
        return GetSaveData(1);
    }

    // =========================
    // HELPER
    // =========================

    private bool IsValidSlot(int slotNumber)
    {
        return slotNumber >= 1 && slotNumber <= MaxSlots;
    }

    private PlayerMovement GetPlayerMovement()
    {
        PlayerMovement playerMovement = null;

        if (PlayerManager.Instance != null)
        {
            playerMovement = PlayerManager.Instance.Player;
        }

        if (playerMovement == null)
        {
            playerMovement =
                FindFirstObjectByType<PlayerMovement>();
        }

        return playerMovement;
    }

    private void RestoreCameraAfterLoad(PlayerMovement playerMovement)
    {
        if (playerMovement == null)
            return;

        Transform playerTransform =
            playerMovement.transform;

        CinemachineCamera virtualCamera =
            FindFirstObjectByType<CinemachineCamera>();

        if (virtualCamera != null)
        {
            virtualCamera.Follow = playerTransform;
            virtualCamera.LookAt = playerTransform;
            virtualCamera.PreviousStateIsValid = false;
        }

        CinemachineConfiner2D confiner =
            FindFirstObjectByType<CinemachineConfiner2D>();

        if (confiner != null)
        {
            CameraBoundArea[] areas =
                FindObjectsByType<CameraBoundArea>(
                    FindObjectsSortMode.None);

            foreach (CameraBoundArea area in areas)
            {
                if (area == null)
                    continue;

                if (area.Contains(playerTransform.position))
                {
                    confiner.BoundingShape2D = area.Bound;
                    confiner.InvalidateBoundingShapeCache();

                    Debug.Log("LOAD CAMERA BOUND: " + area.name);

                    break;
                }
            }
        }

        Camera mainCamera =
            Camera.main;

        if (mainCamera != null)
        {
            Vector3 cameraPosition =
                mainCamera.transform.position;

            mainCamera.transform.position =
                new Vector3(
                    playerTransform.position.x,
                    playerTransform.position.y,
                    cameraPosition.z
                );
        }
    }
}