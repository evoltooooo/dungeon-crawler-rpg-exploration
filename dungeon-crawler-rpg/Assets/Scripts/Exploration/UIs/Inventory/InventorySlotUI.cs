using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventorySlotUI : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private TextMeshProUGUI itemName;
    [SerializeField] private TextMeshProUGUI amountText;
    [SerializeField] private Button button;
    [SerializeField] private TextMeshProUGUI priceText;

    private InventorySlot currentSlot;
    public Button Button => button;
    public InventorySlot Slot => currentSlot;
    private ShopSlotMode currentMode;

    public void Setup(InventorySlot slot, ShopSlotMode mode)
    {
        currentSlot = slot;
        currentMode = mode;

        icon.sprite = slot.Item.Icon;

        itemName.text = slot.Item.ItemName;

        amountText.text = slot.Amount.ToString();

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(OnClick);
        switch (mode)
        {
            case ShopSlotMode.Inventory:
                priceText.gameObject.SetActive(false);
                break;
            case ShopSlotMode.ShopBuy:
                priceText.gameObject.SetActive(true);
                priceText.text = slot.Item.BuyPrice.ToString();
                break;
            case ShopSlotMode.ShopSell:
                priceText.gameObject.SetActive(true);
                priceText.text = slot.Item.SellPrice.ToString();
                break;
        }
    }

    public void OnClick()
    {
        switch (currentMode)
        {
            case ShopSlotMode.ShopBuy:
                ShopUIController.Instance.OpenQuantityPanel(currentSlot.Item);
                break;

            case ShopSlotMode.ShopSell:
            Debug.Log("SELL SLOT");
            ShopUIController.Instance.OpenSellQuantityPanel(
                currentSlot.Item,
                currentSlot.Amount);

            break;
        }
    }
}