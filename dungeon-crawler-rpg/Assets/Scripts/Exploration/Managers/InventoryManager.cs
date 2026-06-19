using System;
using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;
    [SerializeField] private List<InventorySlot> inventory =new List<InventorySlot>();
    public List<InventorySlot> Inventory => inventory;
    public event Action OnInventoryChanged;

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

    public void AddItem(ItemData item, int amount = 1)
    {
        if (item == null)
        {
            return;
        }

        if (item.Stackable)
        {
            foreach (InventorySlot slot in inventory)
            {
                if (slot.Item == item && slot.Amount < item.MaxStack)
                {
                    int spaceLeft = item.MaxStack - slot.Amount;
                    int amountToAdd = Mathf.Min(spaceLeft, amount);

                    slot.AddAmount(amountToAdd);
                    amount -= amountToAdd;

                    if (amount <= 0)
                    {
                        OnInventoryChanged?.Invoke();
                        return;
                    }
                }
            }
        }

        while (amount > 0)
        {
            int stackAmount = Mathf.Min(amount, item.MaxStack);

            inventory.Add(new InventorySlot(item, stackAmount));
            amount -= stackAmount;
        }

        OnInventoryChanged?.Invoke();
    }

    public void RemoveItem(ItemData item, int amount = 1)
    {
        InventorySlot slot = inventory.Find(s => s.Item == item);

        if (slot == null)
        {
            return;    
        }

        slot.RemoveAmount(amount);

        if (slot.Amount <= 0)
        {
            inventory.Remove(slot);
        }

        OnInventoryChanged?.Invoke();
    }

    public bool HasItem(ItemData item, int amount = 1)
    {
        int total = 0;

        foreach (InventorySlot slot in inventory)
        {
            if (slot.Item == item)
            {
                total += slot.Amount;

                if (total >= amount)
                    return true;
            }
        }

        return false;
    }
}