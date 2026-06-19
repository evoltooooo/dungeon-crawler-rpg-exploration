using UnityEngine;

public class InventoryTester : MonoBehaviour
{
    [SerializeField] private ItemData potion;

    private void Start()
    {
        InventoryManager.Instance
            .AddItem(potion, 200);
    }
}