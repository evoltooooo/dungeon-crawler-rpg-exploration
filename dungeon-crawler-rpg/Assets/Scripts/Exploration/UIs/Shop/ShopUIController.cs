using System.Collections;
using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ShopUIController : MonoBehaviour
{
    [Header("Tabs")]
    [SerializeField] private GameObject tabsRoot;

    [SerializeField] private GameObject buyButton;
    [SerializeField] private GameObject sellButton;

    [Header("Pages")]
    [SerializeField] private GameObject buyPage;
    [SerializeField] private GameObject sellPage;

    [Header("Lists")]
    [SerializeField] private ShopListUI buyListUI;
    [SerializeField] private ShopListUI sellListUI;

    [Header("Buy Flow")]
    [SerializeField] private GameObject amountPanel;
    [SerializeField] private GameObject confirmationPanel;

    [SerializeField] private GameObject quantityButton;

    [SerializeField] private TMPro.TextMeshProUGUI quantityText;
    [SerializeField] private TMPro.TextMeshProUGUI totalCostText;

    [SerializeField] private GameObject yesButton;
    [SerializeField] private GameObject noButton;

    private GameObject lastSelected;

    private ShopTransactionState currentState;
    private bool isSelling;

    private ShopFilter currentFilter = ShopFilter.All;

    private ItemData selectedItem;

    private int currentQuantity;

    public static ShopUIController Instance;
    private int maxQuantity = 99;

    private bool pageOpened;

    private void Awake()
    {
        Instance = this;
    }

    private void Update()
    {
        if (currentState != ShopTransactionState.ItemSelection)
            return;

        GameObject selected =
            EventSystem.current.currentSelectedGameObject;

        if (selected == null)
            return;

        if (selected == lastSelected)
            return;

        lastSelected = selected;

        InventoryDescriptionUI desc =
            FindFirstObjectByType<InventoryDescriptionUI>();

        InventorySlotUI slot =
            selected.GetComponent<InventorySlotUI>();

        if (slot == null)
        {
            desc?.Hide();
            return;
        }

        desc?.Show(
            slot.Slot.Item,
            slot.GetComponent<RectTransform>());
    }

    private void OnEnable()
    {
        if (InputManager.Instance != null)
            InputManager.Instance.OnCancel += HandleCancel;
    }

    private void OnDisable()
    {
        if (InputManager.Instance != null)
            InputManager.Instance.OnCancel -= HandleCancel;
    }

    // =========================
    // INPUT EVENT
    // =========================

    private void HandleCancel()
    {
        if (GameManager.Instance.CurrentState != GameState.Shop)
            return;

        if (currentState == ShopTransactionState.Confirmation)
        {
            confirmationPanel.SetActive(false);

            currentState =
                ShopTransactionState.QuantitySelection;

            StartCoroutine(SelectQuantityButton());

            return;
        }

        if (currentState ==
            ShopTransactionState.QuantitySelection)
        {
            amountPanel.SetActive(false);

            currentState =
                ShopTransactionState.ItemSelection;

            if (isSelling)
                StartCoroutine(SelectFirstSellSlot());
            else
                StartCoroutine(SelectFirstBuySlot());

            return;
        }

        // inside page
        if (pageOpened)
        {
            OpenTabSelection();
        }
        else
        {
            ShopManager.Instance.CloseShop();
        }
    }

    // =========================
    // TAB MODE
    // =========================

    public void OpenTabSelection()
    {
        pageOpened = false;

        tabsRoot.SetActive(true);

        buyPage.SetActive(false);
        sellPage.SetActive(false);

        StartCoroutine(SelectTabButton());
    }

    private IEnumerator SelectTabButton()
    {
        EventSystem.current.SetSelectedGameObject(null);

        yield return null;

        EventSystem.current.SetSelectedGameObject(buyButton);
    }

    // =========================
    // BUY
    // =========================

    public void OpenBuyPage()
    {
        isSelling = false;
        pageOpened = true;

        tabsRoot.SetActive(true);

        buyPage.SetActive(true);
        sellPage.SetActive(false);

        RefreshBuyPage();

        amountPanel.SetActive(false);
        confirmationPanel.SetActive(false);

        currentState = ShopTransactionState.ItemSelection;

        StartCoroutine(SelectFirstBuySlot());
    }

    private IEnumerator SelectFirstBuySlot()
    {
        EventSystem.current.SetSelectedGameObject(null);

        yield return null;

        GameObject firstSlot = buyListUI.GetFirstSlotObject();

        if (firstSlot != null)
        {
            EventSystem.current.SetSelectedGameObject(firstSlot);
        }
    }

    public void OpenQuantityPanel(ItemData item)
    {
        selectedItem = item;

        currentQuantity = 1;

        amountPanel.SetActive(true);

        confirmationPanel.SetActive(false);

        currentState = ShopTransactionState.QuantitySelection;

        InventoryDescriptionUI desc =
            FindFirstObjectByType<InventoryDescriptionUI>();

        if (desc != null)
        {
            desc.Hide();
        }
        RefreshQuantityUI();

        StartCoroutine(SelectQuantityButton());
    }

   public void OpenSellQuantityPanel(
    ItemData item,
    int maxAmount)
    {
        selectedItem = item;

        currentQuantity = 1;

        maxQuantity = maxAmount;

        amountPanel.SetActive(true);

        confirmationPanel.SetActive(false);

        currentState =
            ShopTransactionState.QuantitySelection;

        InventoryDescriptionUI desc =
            FindFirstObjectByType<InventoryDescriptionUI>();

        if (desc != null)
        {
            desc.Hide();
        }

        RefreshQuantityUI();

        StartCoroutine(SelectQuantityButton());
    }

    private IEnumerator SelectQuantityButton()
    {
        EventSystem.current.SetSelectedGameObject(null);

        yield return null;

        EventSystem.current.SetSelectedGameObject(quantityButton);
    }

    private void RefreshQuantityUI()
    {
        quantityText.text =
            currentQuantity.ToString();

        int price =
            isSelling
            ? selectedItem.SellPrice
            : selectedItem.BuyPrice;

        totalCostText.text =
            (price * currentQuantity).ToString();
    }

    public void IncreaseQuantity()
    {
        if (selectedItem == null)
            return;

        currentQuantity++;

        if (currentQuantity > maxQuantity)
            currentQuantity = maxQuantity;

        RefreshQuantityUI();
    }

    public void DecreaseQuantity()
    {
        currentQuantity--;

        if (currentQuantity < 1)
            currentQuantity = 1;

        RefreshQuantityUI();
    }

    public void OpenConfirmation()
    {
        confirmationPanel.SetActive(true);

        currentState = ShopTransactionState.Confirmation;

        StartCoroutine(SelectYesButton());
    }

    private IEnumerator SelectYesButton()
    {
        EventSystem.current.SetSelectedGameObject(null);

        yield return null;

        EventSystem.current.SetSelectedGameObject(yesButton);
    }

    public void ConfirmTransaction()
    {
        bool success;

        if (isSelling)
        {
            success =
                ShopManager.Instance.SellItem(
                    selectedItem,
                    currentQuantity);
        }
        else
        {
            success =
                ShopManager.Instance.BuyItem(
                    selectedItem,
                    currentQuantity);
        }

        if (!success)
            return;

        confirmationPanel.SetActive(false);
        amountPanel.SetActive(false);

        currentState =
            ShopTransactionState.ItemSelection;

        if (isSelling)
            StartCoroutine(SelectFirstSellSlot());
        else
            StartCoroutine(SelectFirstBuySlot());
    }

    public void CancelConfirmation()
    {
        confirmationPanel.SetActive(false);

        currentState = ShopTransactionState.QuantitySelection;

        StartCoroutine(SelectQuantityButton());
    }

    // =========================
    // SELL
    // =========================

    public void OpenSellPage()
    {
        isSelling = true;

        pageOpened = true;

        tabsRoot.SetActive(true);

        buyPage.SetActive(false);
        sellPage.SetActive(true);

        RefreshSellPage();

        amountPanel.SetActive(false);
        confirmationPanel.SetActive(false);

        currentState =
            ShopTransactionState.ItemSelection;

        StartCoroutine(SelectFirstSellSlot());
    }

    private IEnumerator SelectFirstSellSlot()
    {
        EventSystem.current.SetSelectedGameObject(null);

        yield return null;

        GameObject firstSlot = sellListUI.GetFirstSlotObject();

        if (firstSlot != null)
        {
            EventSystem.current.SetSelectedGameObject(firstSlot);
        }
    }

    // =========================
    // REFRESH
    // =========================

    public void RefreshAll()
    {
        RefreshBuyPage();
        RefreshSellPage();
    }

    private void RefreshBuyPage()
    {
        ShopData currentShop = ShopManager.Instance.GetCurrentShop();

        if (currentShop == null) return;

        buyListUI.ShowBuyItems(currentShop, currentFilter);
    }

    private void RefreshSellPage()
    {
        sellListUI.ShowSellItems(InventoryManager.Instance.Inventory);
    }

    public void SetFilter(ShopFilter filter)
    {
        currentFilter = filter;

        RefreshBuyPage();
    }

    public GameObject GetFirstSlotObject()
    {
        return buyListUI.GetFirstSlotObject();
    }
    }