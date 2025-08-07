using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System;

public class ShopEntry : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI priceText;
    [SerializeField] private TextMeshProUGUI descriptionText;
    [SerializeField] private TextMeshProUGUI purchaseCountText;
    [SerializeField] private Button buyButton;

    private ShopEntryData data;
    private Action onPurchased;
    private bool purchased = false;

    public void Initialize(ShopEntryData entryData, Action onPurchasedCallback)
    {
        data = entryData;
        onPurchased = onPurchasedCallback;

        descriptionText.text = data.Description;

        buyButton.onClick.RemoveAllListeners();
        buyButton.onClick.AddListener(OnBuyClicked);
        Debug.Log("ccc");
        Refresh();
    }

    private void OnBuyClicked()
    {
        if (purchased) return;

        Debug.Log("bbb");
        if (PlayerGoldManager.Instance.GetCurrentGold() >= data.Prices[ShopManager.Instance.GetPurchaseCount(data.Type)])
        {
            Debug.Log("aaa");
            purchased = true;
            ShopManager.Instance.Purchase(data.Type);
            onPurchased?.Invoke(); // 通知して再更新などを促す
        }
    }

    public void Refresh()
    {
        int count = ShopManager.Instance.GetPurchaseCount(data.Type);
        purchaseCountText.text = $"購入数: {count}";

        if (count >= data.Prices.Count)
        {
            buyButton.interactable = false;
            priceText.text = $"Max";
            return;
        }
        else
        {
            var price = data.Prices[ShopManager.Instance.GetPurchaseCount(data.Type)];
            buyButton.interactable = PlayerGoldManager.Instance.GetCurrentGold() >= price;
            priceText.text = $"${price}";
        }
        purchased = false;
    }
}
