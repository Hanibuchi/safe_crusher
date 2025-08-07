using System.Collections.Generic;
using UnityEngine;

public class CarHPUI : MonoBehaviour
{
    [SerializeField] private GameObject heartPrefab;     // 現在のHP用
    [SerializeField] private GameObject lostHeartPrefab; // 減ったHP用
    [SerializeField] private Transform container;         // ハートを並べる親オブジェクト

    private void Start()
    {
        if (CarHealth.Instance != null)
        {
            CarHealth.Instance.OnHPChanged += UpdateHPUI;
            CarHealth.Instance.OnShieldChanged += UpdateShieldUI;
        }
        UpdateHPUI(CarHealth.Instance.GetMaxHP(), CarHealth.Instance.GetCurrentHP());
        UpdateShieldUI(CarHealth.Instance.GetShieldCount() > 0);
    }

    private void OnDestroy()
    {
        if (CarHealth.Instance != null)
        {
            CarHealth.Instance.OnHPChanged -= UpdateHPUI;
            CarHealth.Instance.OnShieldChanged -= UpdateShieldUI;
        }
    }

    private void UpdateHPUI(int maxHP, int currentHP)
    {
        // 既存のUIをクリア
        foreach (Transform child in container)
        {
            Destroy(child.gameObject);
        }

        // 現在HP分のハートを生成（左側に）
        for (int i = 0; i < currentHP; i++)
        {
            Instantiate(heartPrefab, container);
        }

        // 失ったHP分のハートを生成（右側に）
        for (int i = 0; i < maxHP - currentHP; i++)
        {
            Instantiate(lostHeartPrefab, container);
        }
    }

    [SerializeField] private GameObject shieldPrefab;     // 現在のHP用
    [SerializeField] private GameObject lostShieldPrefab; // 減ったHP用
    [SerializeField] Transform shieldContainer;
    private void UpdateShieldUI(bool enabled)
    {
        // 既存のUIをクリア
        foreach (Transform child in shieldContainer)
        {
            Destroy(child.gameObject);
        }

        if (enabled)
            Instantiate(shieldPrefab, shieldContainer);
        else
            Instantiate(lostShieldPrefab, shieldContainer);
    }
}
