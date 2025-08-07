using UnityEngine;
[System.Serializable]
public class BonusData
{
    public BonusType type;
    public string description;
    // 他にも必要ならボーナスの処理など
}


public enum BonusType
{
    IncreaseHP,
    DoubleGold,
    SpeedUp,
    // 他のボーナスタイプがあれば追加
}
