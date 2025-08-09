using System.Collections.Generic;
using UnityEditor.PackageManager.Requests;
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
        if (Instance != null && Instance != this) Destroy(Instance);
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
        Debug.Log("aaa");
        var data = dataByType[type];
        if (PlayerGoldManager.Instance.GetCurrentGold() >= data.Prices[GetPurchaseCount(data.Type)])
        {
            PlayerGoldManager.Instance.SpendGold(data.Prices[purchaseCounts[type]]);
            purchaseCounts[type]++;
            Debug.Log("aaa");
            ApplyUpgradeEffect(type);
            buySound.Play();
        }
    }
    public float handlingIncrease = 10;
    public float damageMultiplierIncrease = 0.1f;
    public float magnetRangeIncrease = 5;
    private void ApplyUpgradeEffect(ShopEntryType type)
    {
        Debug.Log("aa");
        switch (type)
        {
            case ShopEntryType.HPIncrease:
                CarHealth.Instance.SetCurrentHP(CarHealth.Instance.GetCurrentHP() + 1);
                break;

            case ShopEntryType.HandlingUpgrade:
                CarController.Instance.handling += handlingIncrease;
                break;

            case ShopEntryType.DamageUpgrade:
                FragManager.Instance.damageMultiplier += damageMultiplierIncrease;
                break;

            case ShopEntryType.AdditionalSafe:
                Debug.Log("additionalSafe shop");
                Safe.Instance.AddSubSafe();
                break;

            case ShopEntryType.MagnetRange:
                FragManager.Instance.isGoldAttractEnabled = true;
                FragManager.Instance.goldAttractRange += magnetRangeIncrease;
                break;
            case ShopEntryType.CarGradeUp:
                CarAppearanceChanger.Instance.ChangeAppearance();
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
