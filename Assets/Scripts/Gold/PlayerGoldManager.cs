using UnityEngine;
using System;
using unityroom.Api;

public class PlayerGoldManager : MonoBehaviour
{
    public static PlayerGoldManager Instance { get; private set; }

    [Header("total gold")]
    [SerializeField]
    private int currentGold = 0;

    // ゴールドの値が変化したときに呼ばれるイベント
    public Action<int> OnGoldChanged;
    [SerializeField]
    private AudioSource goldPickupAudioSource;  // インスペクタで設定

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    /// <summary>
    /// ゴールドを追加
    /// </summary>
    public void AddGold(int amount)
    {
        currentGold += amount;
        OnGoldChanged?.Invoke(currentGold);
        // 効果音再生（AudioSourceが設定されていれば）
        if (goldPickupAudioSource != null && !goldPickupAudioSource.isPlaying)
        {
            goldPickupAudioSource.PlayOneShot(goldPickupAudioSource.clip);
        }

        UnityroomApiClient.Instance.SendScore(1, currentGold, ScoreboardWriteMode.HighScoreDesc);
    }
    public void SpendGold(int amount)
    {
        currentGold -= amount;
        OnGoldChanged?.Invoke(currentGold);
    }

    /// <summary>
    /// 所持ゴールドを取得
    /// </summary>
    public int GetCurrentGold()
    {
        return currentGold;
    }
    //
    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Gold"))
        {
            Gold gold = other.gameObject.GetComponent<Gold>();
            if (gold != null)
            {
                AddGold(gold.GetValue());
                gold.Collect(); // Gold 側の処理を呼び出す
            }
        }
    }
}
