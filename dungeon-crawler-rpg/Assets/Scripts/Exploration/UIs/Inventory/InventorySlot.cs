using System;

[Serializable]
public class InventorySlot
{
    private ItemData item;
    private int amount;
    public ItemData Item => item;
    public int Amount => amount;

    public InventorySlot(ItemData item, int amount)
    {
        this.item = item;
        this.amount = amount;
    }

    public void AddAmount(int value)
    {
        amount += value;
    }

    public void RemoveAmount(int value)
    {
        amount -= value;

        if (amount < 0)
        {
            amount = 0;
        }
    }
}