using UnityEngine;
using System.Collections;
using UnityEngine.EventSystems;

public class PauseMenuController : MonoBehaviour
{
    public static PauseMenuController Instance;

    [Header("Root")]
    [SerializeField] private GameObject pauseMenuRoot;

    [Header("Tabs")]
    [SerializeField] private GameObject firstTabButton;

    [SerializeField] private GameObject partyTabButton;
    [SerializeField] private GameObject inventoryTabButton;
    [SerializeField] private GameObject saveTabButton;
    [SerializeField] private GameObject loadTabButton;
    [SerializeField] private GameObject optionsTabButton;
    [SerializeField] private GameObject quitTabButton;

    [Header("Pages")]
    [SerializeField] private GameObject partyPage;
    [SerializeField] private GameObject inventoryPage;
    [SerializeField] private GameObject savePage;
    [SerializeField] private GameObject loadPage;
    [SerializeField] private GameObject optionsPage;
    [SerializeField] private GameObject quitPage;

    [Header("First Selected")]
    [SerializeField] private GameObject partyFirstSelected;
    [SerializeField] private GameObject inventoryFirstSelected;
    [SerializeField] private GameObject saveFirstSelected;
    [SerializeField] private GameObject loadFirstSelected;
    [SerializeField] private GameObject optionsFirstSelected;
    [SerializeField] private GameObject quitFirstSelected;

    private bool isOpen;

    private PauseMenuState currentState;

    private GameObject lastSelectedTab;
    private bool canReceiveInput;

    public bool MenuIsOpen => isOpen;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private IEnumerator Start()
    {
        CloseMenuImmediate();

        yield return null;

        canReceiveInput = true;
    }

    private void OnEnable()
    {
        if (InputManager.Instance != null)
        {
            InputManager.Instance.OnPause += HandlePauseInput;
            InputManager.Instance.OnCancel += HandleCancelInput;
        }
    }

    private void OnDisable()
    {
        if (InputManager.Instance != null)
        {
            InputManager.Instance.OnPause -= HandlePauseInput;
            InputManager.Instance.OnCancel -= HandleCancelInput;
        }
    }

    // =====================================================
    // INPUT
    // =====================================================

    private void HandlePauseInput()
    {
        if (!canReceiveInput)
            return;

        if (GameManager.Instance.CurrentState == GameState.Shop)
            return;

        Debug.Log("PAUSE INPUT");

        if (GameManager.Instance.CurrentState == GameState.Dialogue)
        {
            Debug.Log("BLOCKED BY DIALOGUE");
            return;
        }

        if (!isOpen)
        {
            OpenMenu();
            return;
        }

        if (currentState == PauseMenuState.PageNavigation)
        {
            HideAllPages();

            currentState = PauseMenuState.TabSelection;

            EventSystem.current.SetSelectedGameObject(null);

            if (lastSelectedTab != null)
            {
                EventSystem.current.SetSelectedGameObject(lastSelectedTab);
            }
            else
            {
                EventSystem.current.SetSelectedGameObject(firstTabButton);
            }

            return;
        }

        if (currentState == PauseMenuState.TabSelection)
        {
            CloseMenu();
        }
    }

    private void HandleCancelInput()
    {
        if (!isOpen)
            return;

        // =========================
        // INVENTORY PAGE HANDLING
        // =========================

        if (UIStackManager.Instance.Current == UIState.Inventory)
        {
            InventoryUIController inventory =
                FindFirstObjectByType<InventoryUIController>();

            if (inventory != null)
            {
                inventory.ReturnToFilter();

                UIStackManager.Instance.Pop();

                currentState = PauseMenuState.TabSelection;

                HideAllPages();

                EventSystem.current.SetSelectedGameObject(null);

                if (lastSelectedTab != null)
                {
                    EventSystem.current.SetSelectedGameObject(lastSelectedTab);
                }
                else
                {
                    EventSystem.current.SetSelectedGameObject(firstTabButton);
                }

                return;
            }
        }

        // =========================
        // NORMAL PAUSE MENU
        // =========================

        if (UIStackManager.Instance.Current != UIState.Pause)
            return;

        // PAGE -> TAB
        if (currentState == PauseMenuState.PageNavigation)
        {
            HideAllPages();

            currentState = PauseMenuState.TabSelection;

            EventSystem.current.SetSelectedGameObject(null);

            if (lastSelectedTab != null)
            {
                EventSystem.current.SetSelectedGameObject(lastSelectedTab);
            }
            else
            {
                EventSystem.current.SetSelectedGameObject(firstTabButton);
            }

            return;
        }

        // TAB -> CLOSE
        if (currentState == PauseMenuState.TabSelection)
        {
            CloseMenu();
        }
    }

    // =====================================================
    // OPEN / CLOSE
    // =====================================================

    public void OpenMenu()
    {
        Debug.Log("OPEN MENU");

        isOpen = true;

        pauseMenuRoot.SetActive(true);

        HideAllPages();

        currentState = PauseMenuState.TabSelection;

        UIStackManager.Instance.Push(UIState.Pause);

        GameManager.Instance.SetState(GameState.PauseMenu);

        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(firstTabButton);

        lastSelectedTab = firstTabButton;

        Time.timeScale = 0f;
    }

    public void CloseMenu()
    {
        Debug.Log("CLOSE MENU");

        currentState = PauseMenuState.TabSelection;
        isOpen = false;

        pauseMenuRoot.SetActive(false);

        HideAllPages();

        EventSystem.current.SetSelectedGameObject(null);

        UIStackManager.Instance.Pop();

        GameManager.Instance.SetState(GameState.Exploration);

        Time.timeScale = 1f;
    }

    private void CloseMenuImmediate()
    {
        isOpen = false;

        pauseMenuRoot.SetActive(false);

        HideAllPages();

        EventSystem.current.SetSelectedGameObject(null);

        Time.timeScale = 1f;
    }

    // =====================================================
    // PARTY
    // =====================================================

    public void OpenPartyPage()
    {
        OpenPage(
            partyPage,
            partyFirstSelected,
            partyTabButton);
    }

    // =====================================================
    // INVENTORY
    // =====================================================

    public void OpenInventoryPage()
    {
        if (UIStackManager.Instance.Current != UIState.Inventory)
        {
            UIStackManager.Instance.Push(UIState.Inventory);
        }

        StartCoroutine(OpenInventoryRoutine());
    }

    private IEnumerator OpenInventoryRoutine()
    {
        yield return null;

        OpenPage(
            inventoryPage,
            inventoryFirstSelected,
            inventoryTabButton);
    }

    // =====================================================
    // SAVE
    // =====================================================

    public void OpenSavePage()
    {
        OpenPage(
            savePage,
            saveFirstSelected,
            saveTabButton);
    }

    // =====================================================
    // LOAD
    // =====================================================

    public void OpenLoadPage()
    {
        OpenPage(
            loadPage,
            loadFirstSelected,
            loadTabButton);
    }

    // =====================================================
    // OPTIONS
    // =====================================================

    public void OpenOptionsPage()
    {
        OpenPage(
            optionsPage,
            optionsFirstSelected,
            optionsTabButton);
    }

    // =====================================================
    // QUIT
    // =====================================================

    public void OpenQuitPage()
    {
        OpenPage(
            quitPage,
            quitFirstSelected,
            quitTabButton);
    }

    // =====================================================
    // GENERIC PAGE OPEN
    // =====================================================

    private void OpenPage(
    GameObject page,
    GameObject firstSelected,
    GameObject tabButton)
    {
        Debug.Log("OPENING PAGE: " + page.name);

        HideAllPages();

        page.SetActive(true);

        InventoryUIController inventory =
            FindFirstObjectByType<InventoryUIController>(FindObjectsInactive.Include);

        Debug.Log("FOUND INVENTORY: " + (inventory != null));

        if (inventory != null)
        {
            Debug.Log("INVENTORY ACTIVE: " + inventory.gameObject.activeInHierarchy);
        }

        currentState = PauseMenuState.PageNavigation;

        lastSelectedTab = tabButton;

        EventSystem.current.SetSelectedGameObject(null);

        if (firstSelected != null)
        {
            EventSystem.current.SetSelectedGameObject(firstSelected);
        }
    }

    // =====================================================
    // HIDE ALL
    // =====================================================

    private void HideAllPages()
    {
        partyPage.SetActive(false);
        inventoryPage.SetActive(false);
        savePage.SetActive(false);
        loadPage.SetActive(false);
        optionsPage.SetActive(false);
        quitPage.SetActive(false);
    }
}