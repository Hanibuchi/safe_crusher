using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class HPRateSpeedPair
{
    [Range(0f, 1f)]
    public float hpRate;  // HPの割合（0.0～1.0）
    public float speed;   // 対応する車の速度
}

public class CarSpeedController : MonoBehaviour
{
    [Tooltip("HP割合に応じた速度設定（HP割合が大きい順に並べてください）")]
    [SerializeField] private List<HPRateSpeedPair> hpSpeedList;

    private void Start()
    {
        if (Safe.Instance != null)
        {
            Safe.Instance.OnHPChanged += OnSafeHPChanged;
        }

        // 初期値の反映（Safeがすでに値を持っている場合用）
        OnSafeHPChanged(Safe.Instance.GetCurrentHP(), Safe.Instance.GetMaxHP());
    }

    private void OnDestroy()
    {
        if (Safe.Instance != null)
        {
            Safe.Instance.OnHPChanged -= OnSafeHPChanged;
        }
    }

    private void OnSafeHPChanged(int currentHP, int maxHP)
    {
        float hpRate = (maxHP > 0) ? (float)currentHP / maxHP : 0f;

        foreach (var pair in hpSpeedList)
        {
            if (hpRate >= pair.hpRate)
            {
                if (CarController.Instance != null)
                {
                    CarController.Instance.targetSpeed = pair.speed;
                }
                return;
            }
        }

        // 一致するものがなかった場合、リストの最後の速度を使用
        if (hpSpeedList.Count > 0 && CarController.Instance != null)
        {
            CarController.Instance.targetSpeed = hpSpeedList[^1].speed;
        }
    }
}
