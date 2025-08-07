using System;
using System.Collections.Generic;
using UnityEngine;

public class Bonus : MonoBehaviour
{
    public static Bonus Instance { get; private set; }

    [SerializeField] private GameObject bonusMenuPrefab;
    [SerializeField] private AudioSource bonusAudio;
    [SerializeField] private AudioSource selectAudio;
    [SerializeField] private List<BonusData> allBonuses;
    Dictionary<BonusType, int> selectCounts = new();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        foreach (var bonus in allBonuses)
        {
            selectCounts[bonus.type] = 0;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("BonusItem"))
        {
            if (bonusAudio != null) bonusAudio.Play();
            Time.timeScale = 0f;

            ShowBonusMenu();

            Destroy(other.gameObject);
        }
    }

    private void ShowBonusMenu()
    {
        GameObject menuInstance = Instantiate(bonusMenuPrefab);
        BonusMenu bonusMenu = menuInstance.GetComponent<BonusMenu>();
        if (bonusMenu == null)
        {
            Debug.LogError("BonusMenu コンポーネントが見つかりません。");
            return;
        }

        List<BonusData> options = GetRandomBonuses(3);

        bonusMenu.Open(options, (selectedBonus) =>
        {
            ApplyBonus(selectedBonus);

            Destroy(menuInstance);
            Time.timeScale = 1f;
        });
    }

    private List<BonusData> GetRandomBonuses(int count)
    {
        List<BonusData> result = new List<BonusData>();
        List<BonusData> pool = new List<BonusData>(allBonuses);

        for (int i = 0; i < count && pool.Count > 0; i++)
        {
            int index = UnityEngine.Random.Range(0, pool.Count);
            result.Add(pool[index]);
            pool.RemoveAt(index);
        }

        return result;
    }

    private void ApplyBonus(BonusData bonus)
    {
        if (selectAudio != null) selectAudio.Play();
        if (bonus == null) return;

        switch (bonus.type)
        {
            case BonusType.IncreaseHP:
                Debug.Log("HP 増加！");
                break;
            case BonusType.DoubleGold:
                Debug.Log("ゴールド 2 倍！");
                break;
            case BonusType.SpeedUp:
                Debug.Log("スピードアップ！");
                break;
        }
        selectCounts[bonus.type]++;
        if (selectCounts[bonus.type] >= bonus.maxCount)
        {
            allBonuses.Remove(bonus);
        }
    }
}

public enum BonusType
{
    IncreaseHP,
    DoubleGold,
    SpeedUp,
    // 他のボーナスタイプがあれば追加
}