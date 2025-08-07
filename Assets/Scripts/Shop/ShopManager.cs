using System.Collections.Generic;
using UnityEngine;

public class ShopManager : MonoBehaviour
{
    public static ShopManager Instance { get; private set; }

    [SerializeField] private List<ShopEntryData> shopDataList = new List<ShopEntryData>();

    private Dictionary<ShopEntryType, ShopEntryData> dataByType = new Dictionary<ShopEntryType, ShopEntryData>();
    private Dictionary<ShopEntryType, int> purchaseCounts = new Dictionary<ShopEntryType, int>();

    [SerializeField] AudioSource buySound;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        foreach (var data in shopDataList)
        {
            dataByType[data.Type] = data;
            purchaseCounts[data.Type] = 0;
        }
    }

    public List<ShopEntryData> GetAllEntries()
    {
        return shopDataList;
    }

    public int GetPurchaseCount(ShopEntryType type)
    {
        return purchaseCounts.ContainsKey(type) ? purchaseCounts[type] : 0;
    }

    public void Purchase(ShopEntryType type)
    {
        if (!dataByType.ContainsKey(type)) return;

        var data = dataByType[type];
        if (PlayerGoldManager.Instance.GetCurrentGold() >= data.Prices[GetPurchaseCount(data.Type)])
        {
            PlayerGoldManager.Instance.SpendGold(data.Prices[purchaseCounts[type]]);
            purchaseCounts[type]++;

            ApplyUpgradeEffect(type);
            buySound.Play();
        }
    }
    private void ApplyUpgradeEffect(ShopEntryType type)
    {
        switch (type)
        {
            case ShopEntryType.HPIncrease:
                // PlayerStats.Instance.IncreaseSpeed(0.5f);
                break;

            case ShopEntryType.HandlingUpgrade:
                // PlayerStats.Instance.IncreaseMaxHP(1);
                break;

            case ShopEntryType.DamageUpgrade:
                // GoldManager.Instance.IncreaseMultiplier(0.2f);
                break;

            case ShopEntryType.AdditionalSafe:
                // PlayerStats.Instance.AddArmor(1);
                break;

            case ShopEntryType.MagnetRange:
                // PlayerStats.Instance.IncreaseMagnetRange(1f);
                break;
            case ShopEntryType.BonusRateIncrease:
                // PlayerStats.Instance.IncreaseMagnetRange(1f);
                break;
            case ShopEntryType.CarGradeUp:
                // PlayerStats.Instance.IncreaseMagnetRange(1f);
                break;

            default:
                Debug.LogWarning($"未実装のアップグレードタイプ: {type}");
                break;
        }
    }
    public ShopEntryData GetEntryData(ShopEntryType type)
    {
        return dataByType.TryGetValue(type, out var data) ? data : null;
    }
}
public enum ShopEntryType
{
    HPIncrease,
    HandlingUpgrade,
    DamageUpgrade,
    AdditionalSafe,
    MagnetRange,
    BonusRateIncrease,
    CarGradeUp,
}
