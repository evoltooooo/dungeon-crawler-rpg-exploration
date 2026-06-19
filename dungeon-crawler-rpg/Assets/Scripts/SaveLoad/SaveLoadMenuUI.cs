using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public enum SaveLoadMenuMode
{
    Save,
    Load
}

public class SaveLoadMenuUI : MonoBehaviour
{
    public static SaveLoadMenuUI Instance;

    [Header("Panel")]
    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text titleText;

    [Header("Slot Buttons")]
    [SerializeField] private Button[] slotButtons;
    [SerializeField] private TMP_Text[] slotNameTexts;
    [SerializeField] private TMP_Text[] slotInfoTexts;

    private SaveLoadMenuMode currentMode;
    private int selectedIndex;

    private float inputUnlockTime;

    public bool IsOpen
    {
        get
        {
            return panel != null && panel.activeSelf;
        }
    }

    private void Awake()
    {
        Instance = this;

        if (panel != null)
            panel.SetActive(false);
    }

    private void Update()
    {
        if (panel == null || !panel.activeSelf)
            return;

        if (Keyboard.current == null)
            return;

        if (Time.unscaledTime < inputUnlockTime)
            return;

        if (SaveLoadManager.Instance != null &&
            SaveLoadManager.Instance.IsProcessing)
            return;

        if (Keyboard.current.wKey.wasPressedThisFrame ||
            Keyboard.current.upArrowKey.wasPressedThisFrame)
        {
            MoveSelection(-1);
        }

        if (Keyboard.current.sKey.wasPressedThisFrame ||
            Keyboard.current.downArrowKey.wasPressedThisFrame)
        {
            MoveSelection(1);
        }

        if (Keyboard.current.spaceKey.wasPressedThisFrame ||
            Keyboard.current.enterKey.wasPressedThisFrame ||
            Keyboard.current.numpadEnterKey.wasPressedThisFrame)
        {
            ChooseSelectedSlot();
        }

        if (Keyboard.current.escapeKey.wasPressedThisFrame ||
            Keyboard.current.backspaceKey.wasPressedThisFrame)
        {
            Close();
        }
    }

    public void OpenSaveMenu()
    {
        Open(SaveLoadMenuMode.Save);
    }

    public void OpenLoadMenu()
    {
        Open(SaveLoadMenuMode.Load);
    }

    private void Open(SaveLoadMenuMode mode)
    {
        currentMode = mode;

        if (panel == null)
        {
            Debug.LogError("SaveLoadMenuUI: Panel belum di-assign.");
            return;
        }

        panel.SetActive(true);

        inputUnlockTime =
            Time.unscaledTime + 0.2f;

        if (titleText != null)
        {
            titleText.text =
                currentMode == SaveLoadMenuMode.Save
                    ? "Save which file?"
                    : "Load which file?";
        }

        RefreshSlots();

        selectedIndex = 0;
        SelectSlot(selectedIndex);

        SetButtonsInteractable(true);

        if (GameManager.Instance != null)
        {
            GameManager.Instance.SetState(GameState.PauseMenu);
        }

        if (InputManager.Instance != null)
        {
            InputManager.Instance.SetMode(InputMode.UI);
        }
    }

    private void RefreshSlots()
    {
        if (SaveLoadManager.Instance == null)
        {
            Debug.LogError("SaveLoadMenuUI: SaveLoadManager tidak ditemukan.");
            return;
        }

        for (int i = 0; i < slotButtons.Length; i++)
        {
            int slotNumber = i + 1;

            SaveData data =
                SaveLoadManager.Instance.GetSaveData(slotNumber);

            if (slotNameTexts != null && i < slotNameTexts.Length)
            {
                slotNameTexts[i].text = $"File {slotNumber}";
            }

            if (slotInfoTexts != null && i < slotInfoTexts.Length)
            {
                if (data == null)
                {
                    slotInfoTexts[i].text = "Empty";
                }
                else
                {
                    slotInfoTexts[i].text =
                        $"{data.sceneName} • {data.saveTime}";
                }
            }

            if (slotButtons != null && i < slotButtons.Length)
            {
                int capturedSlotNumber = slotNumber;

                slotButtons[i].onClick.RemoveAllListeners();
                slotButtons[i].onClick.AddListener(
                    () => ChooseSlot(capturedSlotNumber)
                );
            }
        }
    }

    private void MoveSelection(int direction)
    {
        if (slotButtons == null || slotButtons.Length == 0)
            return;

        selectedIndex += direction;

        if (selectedIndex < 0)
            selectedIndex = slotButtons.Length - 1;

        if (selectedIndex >= slotButtons.Length)
            selectedIndex = 0;

        SelectSlot(selectedIndex);
    }

    private void SelectSlot(int index)
    {
        if (slotButtons == null || slotButtons.Length == 0)
            return;

        if (index < 0 || index >= slotButtons.Length)
            return;

        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(
                slotButtons[index].gameObject
            );
        }

        slotButtons[index].Select();
    }

    private void ChooseSelectedSlot()
    {
        int slotNumber =
            selectedIndex + 1;

        ChooseSlot(slotNumber);
    }

    private async void ChooseSlot(int slotNumber)
    {
        if (SaveLoadManager.Instance == null)
        {
            Debug.LogError("SaveLoadManager tidak ditemukan.");
            return;
        }

        if (SaveLoadManager.Instance.IsProcessing)
        {
            Debug.LogWarning("Masih ada proses save/load berjalan.");
            return;
        }

        if (currentMode == SaveLoadMenuMode.Save)
        {
            SetButtonsInteractable(false);

            if (titleText != null)
            {
                titleText.text = "Saving...";
            }

            bool success =
                await SaveLoadManager.Instance.SaveGameAsync(slotNumber);

            SetButtonsInteractable(true);

            RefreshSlots();

            if (success)
            {
                Debug.Log($"Save selesai di File {slotNumber}");

                Close();

                return;
            }

            if (titleText != null)
            {
                titleText.text = "Save failed";
            }

            return;
        }

        if (currentMode == SaveLoadMenuMode.Load)
        {
            if (!SaveLoadManager.Instance.HasSaveFile(slotNumber))
            {
                Debug.LogWarning($"File {slotNumber} masih kosong.");
                return;
            }

            SetButtonsInteractable(false);

            if (titleText != null)
            {
                titleText.text = "Loading...";
            }

            panel.SetActive(false);

            SaveLoadManager.Instance.LoadGame(slotNumber);
        }
    }

    private void SetButtonsInteractable(bool value)
    {
        if (slotButtons == null)
            return;

        for (int i = 0; i < slotButtons.Length; i++)
        {
            if (slotButtons[i] != null)
            {
                slotButtons[i].interactable = value;
            }
        }
    }

    public void Close()
    {
        if (SaveLoadManager.Instance != null &&
            SaveLoadManager.Instance.IsProcessing)
            return;

        if (panel != null)
            panel.SetActive(false);

        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(null);

        string currentScene =
            SceneManager.GetActiveScene().name;

        if (currentScene != "MainMenu")
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.SetState(GameState.Exploration);
            }

            if (InputManager.Instance != null)
            {
                InputManager.Instance.SetMode(InputMode.Gameplay);
            }
        }
    }
}