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

        priceText.text = $"${data.Price}";
        descriptionText.text = data.Description;

        buyButton.onClick.RemoveAllListeners();
        buyButton.onClick.AddListener(OnBuyClicked);

        Refresh();
    }

    private void OnBuyClicked()
    {
        if (purchased) return;

        if (PlayerGoldManager.Instance.GetCurrentGold() >= data.Price)
        {
            purchased = true;
            ShopManager.Instance.Purchase(data.Type);
            onPurchased?.Invoke(); // 通知して再更新などを促す
        }
    }

    public void Refresh()
    {
        int count = ShopManager.Instance.GetPurchaseCount(data.Type);
        purchaseCountText.text = $"購入数: {count}";
        buyButton.interactable = PlayerGoldManager.Instance.GetCurrentGold() >= data.Price;
        purchased = false;
    }
}
