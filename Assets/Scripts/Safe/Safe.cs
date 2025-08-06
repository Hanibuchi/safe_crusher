using System;
using System.Collections.Generic;
using UnityEngine;

public class Safe : MonoBehaviour
{
    [SerializeField] private int defaultMaxHP = 1000;

    [SerializeField] private List<string> damageTags = new() { "DamageSource" };

    [Header("effect/audio")]
    [SerializeField] private AudioSource damageAudioSource;
    [SerializeField] GameObject damageUICanvas;
    [SerializeField] private GameObject damageUIPrefab;

    [SerializeField] private int maxHP;
    [SerializeField] private int currentHP;

    public static Safe Instance { get; private set; }

    public Action<int, int> OnHPChanged; // (現在HP, 最大HP)

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        ResetMaxHP();
    }

    private void OnCollisionEnter(Collision collision)
    {
        foreach (var damageTag in damageTags)
        {
            if (collision.gameObject.CompareTag(damageTag))
            {
                IDamageSource damageSource = collision.gameObject.GetComponent<IDamageSource>();
                if (damageSource == null) return;

                int damage = damageSource.GetDamage();
                TakeDamage(damage, collision.contacts[0].point);
            }
        }
    }

    private void TakeDamage(int amount, Vector3 worldPos)
    {
        if (amount <= 0) return;

        int oldHP = currentHP;
        currentHP = Mathf.Max(0, currentHP - amount);
        OnHPChanged?.Invoke(currentHP, maxHP);

        // 効果音
        if (damageAudioSource != null)
            damageAudioSource.Play();

        // ゴールド生成
        int goldAmount = Mathf.RoundToInt(amount * GoldManager.Instance.goldMultiplier);
        GoldManager.Instance.SpawnGold(worldPos, goldAmount);

        // ダメージUI表示
        if (damageUIPrefab != null && damageUICanvas != null)
        {
            Instantiate(damageUIPrefab, RectTransformUtility.WorldToScreenPoint(Camera.main, worldPos), Quaternion.identity, damageUICanvas.transform)
                .GetComponent<DamageUI>()?.Setup(amount); // DamageUI に setup メソッドを想定
        }
        if (currentHP <= 0)
        {
            GameClear();
        }
    }


    private void GameClear()
    {
        Debug.Log("[Safe] ゲームクリア！");
        // ゲームマネージャーを呼ぶ・リザルト画面遷移など
    }

    // ===============================
    // 📣 外部公開用メソッドたち
    // ===============================

    public void SetCurrentHP(int hp)
    {
        currentHP = Mathf.Clamp(hp, 0, maxHP);
        OnHPChanged?.Invoke(currentHP, maxHP);
    }

    public void SetMaxHP(int newMax)
    {
        int diff = newMax - maxHP;
        maxHP = Mathf.Max(1, newMax);
        currentHP = Mathf.Min(currentHP + diff, maxHP);
        OnHPChanged?.Invoke(currentHP, maxHP);
    }

    public void ResetMaxHP()
    {
        maxHP = defaultMaxHP;
        currentHP = maxHP;
        OnHPChanged?.Invoke(currentHP, maxHP);
    }

    public void RestoreFullHP()
    {
        currentHP = maxHP;
        OnHPChanged?.Invoke(currentHP, maxHP);
    }

    public int GetCurrentHP() => currentHP;
    public int GetMaxHP() => maxHP;
}
