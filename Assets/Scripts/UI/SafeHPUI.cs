using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SafeHPUI : MonoBehaviour
{
    [SerializeField] private Slider hpSlider;
    [SerializeField] private TextMeshProUGUI hpText;


    private void Awake()
    {
        if (Safe.Instance == null)
        {
            Debug.LogError("Safe インスタンスが見つかりません！");
            return;
        }

        Safe.Instance.OnHPChanged += OnHPChanged;

        // 初期表示の更新
        OnHPChanged(Safe.Instance.GetCurrentHP(), Safe.Instance.GetMaxHP());
    }

    private void OnDestroy()
    {
        if (Safe.Instance != null)
        {
            Safe.Instance.OnHPChanged -= OnHPChanged;
        }
    }

    private void OnHPChanged(int currentHP, int maxHP)
    {
        if (hpSlider != null)
        {
            hpSlider.maxValue = maxHP;
            hpSlider.value = currentHP;
        }

        if (hpText != null)
        {
            hpText.text = $"{currentHP} / {maxHP}";
        }
    }
}
