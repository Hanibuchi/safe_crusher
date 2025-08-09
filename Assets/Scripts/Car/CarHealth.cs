using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class CarHealth : MonoBehaviour
{
    [Header("初期設定")]
    [SerializeField] private int defaultMaxHP = 3;

    [Header("タグ設定")]
    [SerializeField] private List<string> damageTags = new() { "Building" };

    [SerializeField] private int maxHP;
    [SerializeField] private int currentHP;
    [SerializeField] private int shieldCount = 0;

    [SerializeField] private float invincibleTime = 0.5f;
    private float invincibleTimer = 0f;

    [SerializeField] private float shieldRecoveryTime = 10.0f;
    private float shieldRecoveryTimer = 0f;

    [SerializeField] private AudioSource damageAudioSource;
    [SerializeField] private AudioSource shieldRecoverAudioSource;
    [SerializeField] private AudioSource shieldDamageAudioSource;
    [SerializeField] private AudioClip gameOverClip;
    [SerializeField] GameObject vehicleExplosion;
    public static CarHealth Instance;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(Instance);
        }
        Instance = this;
        ResetMaxHP();
    }

    private void Update()
    {
        // 無敵時間のカウント
        if (invincibleTimer > 0f)
        {
            invincibleTimer -= Time.deltaTime;
        }

        if (isShield && shieldCount <= 0)
        {
            // シールド回復タイマー
            shieldRecoveryTimer += Time.deltaTime;
            if (shieldRecoveryTimer >= shieldRecoveryTime)
            {
                shieldRecoveryTimer = 0f;
                SetShield(true);
                shieldRecoverAudioSource.Play();
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        foreach (var damageTag in damageTags)
        {
            if (collision.gameObject.CompareTag(damageTag))
            {
                TakeDamage();
            }
        }
    }

    private void TakeDamage()
    {
        if (invincibleTimer > 0f) return;

        invincibleTimer = invincibleTime;

        if (shieldCount > 0)
        {
            shieldDamageAudioSource.Play();
            SetShield(false);
            shieldRecoveryTimer = 0f;
        }
        else
        {
            SetCurrentHP(currentHP - 1);
            damageAudioSource.Play();
            Debug.Log($"Damage taken! Current HP: {currentHP}");

            if (currentHP <= 0)
            {
                StartCoroutine(GameOver());
            }
        }
    }

    [SerializeField] float timeFromExplodeToGameEnd = 5f;
    private IEnumerator GameOver()
    {
        GameManager.Instance.BGMStop();
        enabled = false;
        GameManager.Instance.isRunning = false;
        GetComponent<CarController>()?.OnGameOver();
        if (TryGetComponent(out HingeJoint component)) Destroy(component);
        WireRenderer.Instance.Disable();

        // ゲームオーバー処理。必要に応じて書き換えてね
        AudioSource.PlayClipAtPoint(gameOverClip, Camera.main.transform.position);
        // 爆発エフェクト生成
        if (vehicleExplosion != null)
        {
            Instantiate(vehicleExplosion, transform.position, Quaternion.identity);
        }
        FollowCamera.Instance.SetTarget(null);
        Explode();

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

            if (!child.TryGetComponent<Rigidbody>(out var rb))
            {
                rb = child.gameObject.AddComponent<Rigidbody>();
                child.gameObject.AddComponent<BoxCollider>();
            }

            rb.linearVelocity = (UnityEngine.Random.insideUnitSphere.normalized + Vector3.up * upModifier) * explosionForce;
        }
        transform.DetachChildren();

        // 車本体にも吹き飛ばす力を加える
        Rigidbody carRb = GetComponent<Rigidbody>();
        carRb.constraints = RigidbodyConstraints.None;
        carRb.linearVelocity = (UnityEngine.Random.insideUnitSphere.normalized + Vector3.up * upModifier) * explosionForce;
    }

    /// <summary>
    /// maxHP, currentHP
    /// </summary>
    public Action<int, int> OnHPChanged;

    // ===============================
    // 📣 外部公開用メソッドたち
    // ===============================

    public void SetCurrentHP(int hp)
    {
        currentHP = Mathf.Clamp(hp, 0, maxHP);
        OnHPChanged?.Invoke(maxHP, currentHP);
    }

    public void SetMaxHP(int newMax)
    {
        newMax = Mathf.Max(1, newMax);

        int difference = newMax - maxHP;

        maxHP = newMax;

        // 増えた分だけ回復する（減った場合はHP維持）
        if (difference > 0)
            currentHP = Mathf.Min(currentHP + difference, maxHP);
        else
            currentHP = Mathf.Min(currentHP, maxHP);

        OnHPChanged?.Invoke(maxHP, currentHP);
    }

    public void ResetMaxHP()
    {
        maxHP = defaultMaxHP;
        currentHP = maxHP;
        OnHPChanged?.Invoke(maxHP, currentHP);
    }

    public void RestoreFullHP()
    {
        currentHP = maxHP;
        OnHPChanged?.Invoke(maxHP, currentHP);
    }

    public void SetInvincibleTime(float seconds)
    {
        invincibleTime = Mathf.Max(0, seconds);
    }

    public void SetShieldRecoveryTime(float seconds)
    {
        shieldRecoveryTime = Mathf.Max(0.1f, seconds);
    }
    bool isShield;
    public void AddShield()
    {
        isShield = true;
        SetShield(true);
    }

    public Action<bool> OnShieldChanged;

    public void SetShield(bool enabled)
    {
        if (enabled)
            shieldCount = 1;
        else
            shieldCount = 0;
        OnShieldChanged?.Invoke(enabled);
    }

    public int GetCurrentHP() => currentHP;
    public int GetMaxHP() => maxHP;
    public int GetShieldCount() => shieldCount;
    public float GetInvincibleTime() => invincibleTime;
    public float GetShieldRecoveryTime() => shieldRecoveryTime;
}
