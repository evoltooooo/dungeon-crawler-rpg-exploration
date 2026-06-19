using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShopListUI : MonoBehaviour
{
    [SerializeField] private InventorySlotUI slotPrefab;
    [SerializeField] private Transform contentParent;
    [SerializeField] private Button filterButton;

    private List<InventorySlotUI> spawnedSlots = new List<InventorySlotUI>();
    public List<InventorySlotUI> SpawnedSlots => spawnedSlots;

    // =========================
    // BUY PAGE
    // =========================

    public void ShowBuyItems(ShopData shopData)
    {
        Clear();

        foreach (ShopItem shopItem in shopData.Items)
        {
            InventorySlot fakeSlot =
                new InventorySlot(
                    shopItem.Item,
                    shopItem.Stock);

            InventorySlotUI slot =
                Instantiate(slotPrefab, contentParent);

            slot.Setup(
                fakeSlot,
                ShopSlotMode.ShopBuy);

            spawnedSlots.Add(slot);
        }
        SetupNavigation();
    }

    // =========================
    // SELL PAGE
    // =========================

    public void ShowSellItems(
        List<InventorySlot> inventory)
    {
        Clear();

        foreach (InventorySlot slotData in inventory)
        {
            // only consumable/material
            if (
                slotData.Item.ItemType
                != ItemType.Consumable
                &&
                slotData.Item.ItemType
                != ItemType.Material
            )
            {
                continue;
            }

            InventorySlotUI slot =
                Instantiate(slotPrefab, contentParent);

            slot.Setup(
                slotData,
                ShopSlotMode.ShopSell);

            spawnedSlots.Add(slot);
        }
        SetupNavigation();
    }

    // =========================
    // CLEAR
    // =========================

    private void Clear()
    {
        foreach (InventorySlotUI slot in spawnedSlots)
        {
            Destroy(slot.gameObject);
        }

        spawnedSlots.Clear();
    }

    public GameObject GetFirstSlotObject()
    {
        if (spawnedSlots.Count <= 0)
        {
            return null;
        }

        return spawnedSlots[0].gameObject;
    }

    public void SetupNavigation()
    {
        if (spawnedSlots.Count == 0)
            return;

        for (int i = 0; i < spawnedSlots.Count; i++)
        {
            Navigation nav = new Navigation();
            nav.mode = Navigation.Mode.Explicit;

            // UP
            if (i == 0)
            {
                nav.selectOnUp = filterButton;
            }
            else
            {
                nav.selectOnUp = spawnedSlots[i - 1].Button;
            }

            // DOWN
            if (i < spawnedSlots.Count - 1)
            {
                nav.selectOnDown = spawnedSlots[i + 1].Button;
            }

            spawnedSlots[i].Button.navigation = nav;
        }

        if (filterButton != null)
        {
            Navigation filterNav = filterButton.navigation;
            filterNav.mode = Navigation.Mode.Explicit;

            filterNav.selectOnDown =
                spawnedSlots[0].Button;

            filterButton.navigation = filterNav;
        }
    }

    public void ShowBuyItems(
    ShopData shopData,
    ShopFilter filter)
{
    Clear();

    foreach (ShopItem shopItem in shopData.Items)
    {
        if (filter != ShopFilter.All)
        {
            if (filter == ShopFilter.Consumable &&
                shopItem.Item.ItemType != ItemType.Consumable)
                continue;

            if (filter == ShopFilter.Material &&
                shopItem.Item.ItemType != ItemType.Material)
                continue;
        }

        InventorySlot fakeSlot =
            new InventorySlot(
                shopItem.Item,
                shopItem.Stock);

        InventorySlotUI slot =
            Instantiate(slotPrefab, contentParent);

        slot.Setup(
            fakeSlot,
            ShopSlotMode.ShopBuy);

        spawnedSlots.Add(slot);
    }

    SetupNavigation();
}
}