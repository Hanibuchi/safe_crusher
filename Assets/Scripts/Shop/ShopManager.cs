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
                CarHealth.Instance.SetCurrentHP(CarHealth.Instance.GetCurrentHP() + 1);
                break;

            case ShopEntryType.HandlingUpgrade:
                CarController.Instance.handling += 50;
                break;

            case ShopEntryType.DamageUpgrade:
                FragManager.Instance.damageMultiplier += 0.2f;
                break;

            case ShopEntryType.AdditionalSafe:
                // PlayerStats.Instance.AddArmor(1);
                break;

            case ShopEntryType.MagnetRange:
                FragManager.Instance.isGoldAttractEnabled = true;
                FragManager.Instance.goldAttractRange += 10;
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
    CarGradeUp,
}
