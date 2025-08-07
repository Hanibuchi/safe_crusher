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
            return;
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

        // シールド回復タイマー
        shieldRecoveryTimer += Time.deltaTime;
        if (shieldRecoveryTimer >= shieldRecoveryTime && shieldCount > 0)
        {
            shieldRecoveryTimer = 0f;
            shieldCount++;
            shieldRecoverAudioSource.Play();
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
            shieldRecoverAudioSource.Play();
            shieldCount--;
        }
        else
        {
            currentHP--;
            damageAudioSource.Play();
            Debug.Log($"Damage taken! Current HP: {currentHP}");

            if (currentHP <= 0)
            {
                GameOver();
            }
        }
    }

    private void GameOver()
    {
        enabled = false;
        GetComponent<CarController>()?.OnGameOver();

        // ゲームオーバー処理。必要に応じて書き換えてね
        AudioSource.PlayClipAtPoint(gameOverClip, Camera.main.transform.position);
        // 爆発エフェクト生成
        if (vehicleExplosion != null)
        {
            Instantiate(vehicleExplosion, transform.position, Quaternion.identity);
        }
        FollowCamera.Instance.SetTarget(null);
        Explode();
        GameManager.Instance.GameOver();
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

            rb.linearVelocity = (Random.insideUnitSphere.normalized + Vector3.up * upModifier) * explosionForce;
        }
        transform.DetachChildren();

        // 車本体にも吹き飛ばす力を加える
        Rigidbody carRb = GetComponent<Rigidbody>();
        carRb.constraints = RigidbodyConstraints.None;
        carRb.linearVelocity = (Random.insideUnitSphere.normalized + Vector3.up * upModifier) * explosionForce;
    }

    // ===============================
    // 📣 外部公開用メソッドたち
    // ===============================

    public void SetCurrentHP(int hp)
    {
        currentHP = Mathf.Clamp(hp, 0, maxHP);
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
    }

    public void ResetMaxHP()
    {
        maxHP = defaultMaxHP;
        currentHP = maxHP;
    }

    public void RestoreFullHP()
    {
        currentHP = maxHP;
    }

    public void SetInvincibleTime(float seconds)
    {
        invincibleTime = Mathf.Max(0, seconds);
    }

    public void SetShieldRecoveryTime(float seconds)
    {
        shieldRecoveryTime = Mathf.Max(0.1f, seconds);
    }

    public void AddShield(int count = 1)
    {
        shieldCount += Mathf.Max(0, count);
    }

    public int GetCurrentHP() => currentHP;
    public int GetMaxHP() => maxHP;
    public int GetShieldCount() => shieldCount;
    public float GetInvincibleTime() => invincibleTime;
    public float GetShieldRecoveryTime() => shieldRecoveryTime;
}
