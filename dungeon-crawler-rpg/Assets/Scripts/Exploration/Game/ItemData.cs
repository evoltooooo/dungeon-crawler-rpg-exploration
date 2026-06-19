using UnityEngine;

[CreateAssetMenu(fileName = "newItemData", menuName = "RPG/Item")]
public class ItemData : ScriptableObject
{
    [Header("Item Desc")]
    [SerializeField] private string itemID;
    [SerializeField] private string itemName;
    [TextArea]
    [SerializeField] private string description;

    [Header("Icon")]
    [SerializeField] private Sprite icon;

    [Header("Category")]
    [SerializeField] private ItemType itemType;
    
    [Header("Economy")]
    [SerializeField] private int buyPrice;
    [SerializeField] private int sellPrice;

    [Header("Stack")]
    [SerializeField] private bool stackable = true;
    [SerializeField] private int maxStack = 99;

    public string ItemID => itemID;
    public string ItemName => itemName;
    public string Description => description;
    public Sprite Icon => icon;
    public ItemType ItemType => itemType;
    public int BuyPrice => buyPrice;
    public int SellPrice => sellPrice;
    public bool Stackable => stackable;
    public int MaxStack => maxStack;
}
