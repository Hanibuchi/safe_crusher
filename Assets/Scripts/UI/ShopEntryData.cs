using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class ShopEntryData
{
    public ShopEntryType Type; // ← ここを追加
    public List<int> Prices;
    public string Description;
}