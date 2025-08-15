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
            Destroy(Instance);
        }
        Instance = this;
        foreach (BonusType bonus in Enum.GetValues(typeof(BonusType)))
        {
            selectCounts[bonus] = 0;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("BonusItem"))
        {
            if (bonusAudio != null) bonusAudio.Play();
            GameManager.Instance.PauseGame();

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
            Destroy(menuInstance);
            GameManager.Instance.ResumeGame();

            ApplyBonus(selectedBonus);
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
    [SerializeField] BonusData explosionRangeUp;
    [SerializeField] BonusData explosionDamageUp;

    private void ApplyBonus(BonusData bonus)
    {
        if (selectAudio != null) selectAudio.Play();
        if (bonus == null) return;

        switch (bonus.type)
        {
            case BonusType.InvincibilityTimeUp:
                CarHealth.Instance.SetInvincibleTime(CarHealth.Instance.GetInvincibleTime() + 1f);
                break;
            case BonusType.DoubleGold:
                GoldManager.Instance.goldMultiplier *= 2;
                break;
            case BonusType.ExplosiveBuildings:
                FragManager.Instance.enableExplosion = true;
                allBonuses.Add(explosionRangeUp);
                allBonuses.Add(explosionDamageUp);
                break;
            case BonusType.ExplosionRangeUp:
                FragManager.Instance.explosionSpeed += 5f;
                break;
            case BonusType.ExplosionDamageUp:
                FragManager.Instance.explosionDamage = (int)(FragManager.Instance.explosionDamage + 2);
                break;
            case BonusType.MaxSpeedUp:
                FragManager.Instance.maxSpeedMultipler *= 1.5f;
                break;
            case BonusType.AddMaxHP:
                CarHealth.Instance.SetMaxHP(CarHealth.Instance.GetMaxHP() + 1);
                CarHealth.Instance.RestoreFullHP();
                break;
            case BonusType.AddShield:
                CarHealth.Instance.AddShield();
                break;
            case BonusType.BuildingDropGold:
                FragManager.Instance.enableGoldDrop = true;
                break;
            // case BonusType.WireLengthUp:
            //     WireRenderer.Instance.AddWire(5);
            // break;
            case BonusType.ShrinkCar:
                CarHealth.Instance.gameObject.transform.localScale /= 2;
                break;
            case BonusType.Homing:
                FragManager.Instance.isSafeHomingEnabled = true;
                FragManager.Instance.safeHomingForce += 1000;
                break;
            case BonusType.BonusRateIncrease:
                FragManager.Instance.bonusItemRate += 0.02f;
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
    InvincibilityTimeUp,     // 無敵時間延長
    DoubleGold,              // ゴールド2倍
    ExplosiveBuildings,      // 建物が爆発するように
    ExplosionRangeUp,        // 爆発範囲増加
    ExplosionDamageUp,        // 爆発範囲増加
    MaxSpeedUp,              // 最高速度アップ
    AddMaxHP,                // 最大HP追加 + 全回復
    AddShield,               // シールド追加（時間経過で回復）
    BuildingDropGold,        // 建物からもお金が出てくる
    // WireLengthUp,            // ワイヤーが長くなる
    ShrinkCar,               // 車体が半分になる
    Homing,                  // ホーミング
    BonusRateIncrease,
}