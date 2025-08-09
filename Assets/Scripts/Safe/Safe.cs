using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.AssetImporters;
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
        if (Instance != null && Instance != this) Destroy(Instance);
        Instance = this;

        ResetMaxHP();
    }

    public void OnCollisionEnter(Collision collision)
    {
        DetectOther(collision.gameObject, collision.contacts[0].point);
    }
    public void OnTriggerEnter(Collider other)
    {
        DetectOther(other.gameObject, transform.position);
    }
    private void DetectOther(GameObject other, Vector3 pos)
    {
        foreach (var damageTag in damageTags)
        {
            if (other.CompareTag(damageTag))
            {
                IDamageSource damageSource = other.GetComponent<IDamageSource>();
                if (damageSource == null) return;

                int damage = damageSource.GetDamage();
                TakeDamage(damage, pos);
            }
        }
    }


    private void TakeDamage(int amount, Vector3 worldPos)
    {
        if (amount <= 0) return;

        amount = (int)(FragManager.Instance.damageMultiplier * amount);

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
            // ワールド座標にランダムなオフセットを加える（横と縦に少しずらす）
            Vector3 randomOffset = new Vector3(
                UnityEngine.Random.Range(-0.5f, 0.5f),  // X方向
                UnityEngine.Random.Range(0.5f, 1.0f),  // Y方向（上方向に少しだけ大きめに）
                UnityEngine.Random.Range(-0.5f, 0.5f)  // Z方向（立体感のために）
            );

            Vector3 offsetWorldPos = worldPos + randomOffset;

            // UI生成
            GameObject uiObj = Instantiate(damageUIPrefab, damageUICanvas.transform);
            uiObj.GetComponent<DamageUI>()?.Setup(offsetWorldPos, amount);
        }
        if (currentHP <= 0)
        {
            if (isCleared)
                return;
            isCleared = true;
            StartCoroutine(GameClear());
        }
    }

    public void OnGameStart()
    {
        gameObject.GetComponent<Collider>().enabled = true;
    }
    bool isCleared = false;
    [SerializeField] AudioClip safeBreakClip;
    [SerializeField] GameObject safeExplosion;
    [SerializeField] float timeFromExplodeToGameEnd = 5f;
    [SerializeField] float goldSpawnDuration = 1f;
    [SerializeField] int spawnGold = 123;
    [SerializeField] float interval = 0.2f;          // スポーン間隔
    private IEnumerator GameClear()
    {
        GameManager.Instance.BGMStop();
        GameManager.Instance.isRunning = false;
        gameObject.GetComponent<Collider>().enabled = false;

        // ゲームオーバー処理。必要に応じて書き換えてね
        AudioSource.PlayClipAtPoint(safeBreakClip, Camera.main.transform.position);
        // 爆発エフェクト生成
        if (safeExplosion != null)
        {
            Instantiate(safeExplosion, transform.position, Quaternion.identity);
        }
        FollowCamera.Instance.SetTarget(null);
        Explode();

        float timer = 0f;
        while (timer < goldSpawnDuration)
        {
            // スポーン位置：金庫の周囲にランダム
            Vector3 spawnPos = transform.position + new Vector3(
                UnityEngine.Random.Range(-2f, 2f),
                UnityEngine.Random.Range(0f, 2f),
                UnityEngine.Random.Range(-2f, 2f)
            );

            // ゴールド生成
            GoldManager.Instance.SpawnGold(spawnPos, spawnGold);

            // 待機して次へ
            yield return new WaitForSeconds(interval);
            timer += interval;
        }

        yield return new WaitForSeconds(timeFromExplodeToGameEnd);

        GameManager.Instance.GameEnd();
    }

    [Header("explosion")]
    public float explosionForce = 10f;
    public float upModifier = 0.5f;
    public void Explode()
    {
        // 子オブジェクトを個別に吹き飛ばす
        foreach (Transform child in transform)
        {
            if (child.CompareTag("SafeChild"))
            {
                Destroy(child.gameObject);
                continue;
            }

            if (child.TryGetComponent<Rigidbody>(out var rb))
            {
                rb.linearVelocity = (UnityEngine.Random.insideUnitSphere.normalized + Vector3.up * upModifier) * explosionForce;
                rb.isKinematic = false;
            }
            if (child.TryGetComponent<Collider>(out var collider))
            {
                collider.isTrigger = false;
            }

        }
        transform.DetachChildren();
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

    public List<SubSafe> subSafes = new();
    int unlockSubSafeCount = 0;

    public void AddSubSafe()
    {
        if (subSafes.Count > unlockSubSafeCount)
        {
            Debug.Log("SetActiveTrue");
            subSafes[unlockSubSafeCount].gameObject.SetActive(true);
        }
        unlockSubSafeCount++;
    }
}
