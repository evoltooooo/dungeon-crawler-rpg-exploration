using System.Collections.Generic;
using UnityEngine;

public class Chest : MonoBehaviour
{
    [Header("Loot")]
    [SerializeField] private List<LootItem> lootItems = new();

    [Header("Lock Settings")]
    [SerializeField] private bool isLocked;
    [SerializeField] private ItemData requiredKey;
    [SerializeField] private int keyAmount = 1;

    [Header("Chest Sprites")]
    [SerializeField] private Sprite closedSprite;
    [SerializeField] private Sprite openedSprite;

    [Header("Interaction")]
    [SerializeField] private GameObject interactIcon;

    private SpriteRenderer spriteRenderer;
    private bool opened;

    public bool IsOpened => opened;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (closedSprite != null)
        {
            spriteRenderer.sprite = closedSprite;
        }

        HideIcon();
    }

    public void ShowIcon()
    {
        Debug.Log("ShowIcon dipanggil");
        Debug.Log("opened = " + opened);

        if (opened)
        {
            Debug.Log("Chest sudah terbuka");
            return;
        }

        Debug.Log("interactIcon == null ? " + (interactIcon == null));

        if (interactIcon != null)
        {
            interactIcon.SetActive(true);

            Debug.Log("Nama Object = " + interactIcon.name);
            Debug.Log("ActiveSelf = " + interactIcon.activeSelf);
            Debug.Log("ActiveInHierarchy = " + interactIcon.activeInHierarchy);
        }
    }

    public void HideIcon()
    {
        Debug.Log("HideIcon dipanggil");

        if (interactIcon != null)
        {
            interactIcon.SetActive(false);
        }
    }

    public virtual void Open()
    {
        if (opened) return;

        if (isLocked)
        {
            if (!InventoryManager.Instance.HasItem(requiredKey, keyAmount))
            {
                Debug.Log("Chest terkunci. Butuh kunci.");
                return;
            }

            InventoryManager.Instance.RemoveItem(requiredKey, keyAmount);

            Debug.Log($"Menggunakan {keyAmount}x {requiredKey.ItemName}");
        }

        opened = true;

        foreach (LootItem loot in lootItems)
        {
            if (loot.item == null) continue;

            InventoryManager.Instance.AddItem(loot.item, loot.amount);

            Debug.Log($"Mendapat {loot.amount}x {loot.item.ItemName}");
        }

        if (openedSprite != null)
        {
            spriteRenderer.sprite = openedSprite;
        }

        HideIcon();
    }
}