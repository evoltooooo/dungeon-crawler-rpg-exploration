using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "RPG/Shop Data")]
public class ShopData : ScriptableObject
{
    [SerializeField] private List<ShopItem> items = new List<ShopItem>();
    public List<ShopItem> Items => items;
}