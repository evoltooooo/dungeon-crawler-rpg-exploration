using UnityEngine;

public class ShopManager : MonoBehaviour
{
    public static ShopManager Instance;

    [Header("UI")]
    [SerializeField] private GameObject shopMenu;
    [SerializeField] private ShopUIController shopUI;

    private ShopData currentShop;

    public ShopData GetCurrentShop()
    {
        return currentShop;
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void OpenShop(ShopData shopData)
    {
        currentShop = shopData;

        DialogueManager.Instance.HideUI();

        GameManager.Instance.SetState(GameState.Shop);

        shopMenu.SetActive(true);

        UIStackManager.Instance.Push(UIState.Shop);

        shopUI.OpenTabSelection();
    }

    public void CloseShop()
    {
        shopMenu.SetActive(false);

        UIStackManager.Instance.Pop();

        GameManager.Instance.SetState(GameState.Dialogue);

        DialogueManager.Instance.ShowUI();

        DialogueManager.Instance.ResumeFromShop();
    }


    // =========================
    // BUY
    // =========================

    public bool BuyItem(ItemData item, int quantity)
    {

        Debug.Log($"BUY ITEM: {item?.ItemName} x{quantity}");

        Debug.Log("Current Shop: " + currentShop);
        Debug.Log("Inventory Manager: " + InventoryManager.Instance);

    if (item == null)
        return false;
        if (item == null)
        {
            return false;
        }

        int totalCost = item.BuyPrice * quantity;

        Debug.Log("CurrencyManager: " + CurrencyManager.Instance);

        if (!CurrencyManager.Instance.CanAfford(totalCost))
        {
            Debug.Log("Not enough gold");
            return false;
        }

        CurrencyManager.Instance.SpendFragment(totalCost);

        ReduceStock(item, quantity);

        InventoryManager.Instance.AddItem(item, quantity);

        shopUI.RefreshAll();

        Debug.Log($"Bought {quantity}x {item.ItemName}");

        return true;
    }

    // =========================
    // SELL
    // =========================

    public bool SellItem(
    ItemData item,
    int quantity)
    {
        if (item == null)
        {
            return false;
        }

        int totalValue =
            item.SellPrice * quantity;

        CurrencyManager.Instance.Addfragment(
            totalValue);

        InventoryManager.Instance.RemoveItem(
            item,
            quantity);

        shopUI.RefreshAll();

        Debug.Log($"Sold {quantity}x {item.ItemName}");

        return true;
    }

    // =========================
    // STOCK
    // =========================

    private void ReduceStock(ItemData item, int quantity)
    {
        foreach (ShopItem shopItem in currentShop.Items)
        {
            if (shopItem.Item == item)
            {
                shopItem.Stock -= quantity;

                if (shopItem.Stock < 0)
                {
                    shopItem.Stock = 0;
                }

                break;
            }
        }
    }
}