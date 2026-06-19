using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class MainMenuController : MonoBehaviour
{
    [Header("Scene Names")]
    [SerializeField] private string newGameSceneName = "Level 1";

    [Header("Buttons")]
    [SerializeField] private Button continueButton;
    [SerializeField] private Button[] menuButtons;
    [SerializeField] private Button backButton;

    [Header("Panels")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject firstSelectedButton;

    [Header("Selected Effect")]
    [SerializeField] private RectTransform selectedLine;
    [SerializeField] private Vector2 selectedLineOffset = new Vector2(0f, -12f);

    private int selectedIndex = 0;

    private void Start()
    {
        Time.timeScale = 1f;

        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        CheckContinueButton();

        if (selectedLine != null)
            selectedLine.gameObject.SetActive(false);

        StartCoroutine(SetFirstSelectedButtonNextFrame());
    }

    private IEnumerator SetFirstSelectedButtonNextFrame()
    {
        yield return null;

        Canvas.ForceUpdateCanvases();

        SetFirstSelectedButton();
    }

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        if (SaveLoadMenuUI.Instance != null &&
            SaveLoadMenuUI.Instance.IsOpen)
        {
            return;
        }

        if (settingsPanel != null && settingsPanel.activeSelf)
        {
            HandleSettingsInput();
            return;
        }

        if (Keyboard.current.wKey.wasPressedThisFrame)
        {
            MoveSelection(-1);
        }

        if (Keyboard.current.sKey.wasPressedThisFrame)
        {
            MoveSelection(1);
        }

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            ChooseSelectedButton();
        }
    }

    private void HandleSettingsInput()
    {
        if (Keyboard.current.enterKey.wasPressedThisFrame ||
            Keyboard.current.numpadEnterKey.wasPressedThisFrame ||
            Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            CloseSettings();
        }
    }

    private void CheckContinueButton()
    {
        if (continueButton == null)
            return;

        if (SaveLoadManager.Instance == null)
        {
            continueButton.interactable = false;
            return;
        }

        continueButton.interactable =
            SaveLoadManager.Instance.HasAnySaveFile();
    }

    private void SetFirstSelectedButton()
    {
        if (menuButtons == null || menuButtons.Length == 0)
            return;

        selectedIndex = 0;

        if (firstSelectedButton != null)
        {
            for (int i = 0; i < menuButtons.Length; i++)
            {
                if (menuButtons[i].gameObject == firstSelectedButton)
                {
                    selectedIndex = i;
                    break;
                }
            }
        }

        SelectButton(selectedIndex);
    }

    private void MoveSelection(int direction)
    {
        if (menuButtons == null || menuButtons.Length == 0)
            return;

        selectedIndex += direction;

        if (selectedIndex < 0)
            selectedIndex = menuButtons.Length - 1;

        if (selectedIndex >= menuButtons.Length)
            selectedIndex = 0;

        SelectButton(selectedIndex);
    }

    private void SelectButton(int index)
    {
        if (menuButtons == null || menuButtons.Length == 0)
            return;

        EventSystem.current.SetSelectedGameObject(menuButtons[index].gameObject);
        menuButtons[index].Select();

        MoveSelectedLine(index);
    }

    private void MoveSelectedLine(int index)
    {
        if (selectedLine == null)
            return;

        if (menuButtons == null || menuButtons.Length == 0)
            return;

        RectTransform buttonRect =
            menuButtons[index].GetComponent<RectTransform>();

        selectedLine.gameObject.SetActive(true);

        selectedLine.position =
            buttonRect.position + new Vector3(
                selectedLineOffset.x,
                selectedLineOffset.y,
                0f
            );
    }

    private void ChooseSelectedButton()
    {
        if (menuButtons == null || menuButtons.Length == 0)
            return;

        menuButtons[selectedIndex].onClick.Invoke();
    }

    public void NewGame()
    {
        SceneManager.LoadScene(newGameSceneName);
    }

    public void ContinueGame()
    {
        if (SaveLoadManager.Instance == null)
        {
            Debug.LogError("Continue gagal: SaveLoadManager tidak ditemukan.");
            return;
        }

        if (!SaveLoadManager.Instance.HasAnySaveFile())
        {
            Debug.LogWarning("Continue gagal: belum ada file save.");
            return;
        }

        if (SaveLoadMenuUI.Instance == null)
        {
            Debug.LogError("Continue gagal: SaveLoadMenuUI tidak ditemukan di MainMenu.");
            return;
        }

        SaveLoadMenuUI.Instance.OpenLoadMenu();
    }

    public void OpenSettings()
    {
        if (selectedLine != null)
            selectedLine.gameObject.SetActive(false);

        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(false);

        if (settingsPanel != null)
            settingsPanel.SetActive(true);

        if (backButton != null)
        {
            EventSystem.current.SetSelectedGameObject(backButton.gameObject);
            backButton.Select();
        }
    }

    public void CloseSettings()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(true);

        SelectButton(selectedIndex);
    }

    public void QuitGame()
    {
        Debug.Log("Quit Game");

        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
