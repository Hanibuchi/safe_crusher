using UnityEngine;

[System.Serializable]
public class ShopEntryData
{
    public ShopEntryType Type; // ← ここを追加
    public int Price;
    public string Description;
}
public enum ShopEntryType
{
    SpeedUpgrade,
    HPIncrease,
    GoldMultiplier,
    ArmorBoost,
    MagnetRange,
    // 必要に応じてここに追加
}