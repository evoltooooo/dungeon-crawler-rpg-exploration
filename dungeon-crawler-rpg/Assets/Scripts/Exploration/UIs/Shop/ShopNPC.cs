using UnityEngine;

public class ShopNPC : MonoBehaviour
{
    [SerializeField] private ShopData shopData;
    [SerializeField] private TextAsset inkJSON;

    public ShopData ShopData => shopData;
    public TextAsset InkJSON => inkJSON;
}