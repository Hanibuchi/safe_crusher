using System;
using UnityEngine;
using TMPro;

public class GoldAndTimeUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI goldText;
    [SerializeField] private TextMeshProUGUI timeText;

    private void Start()
    {
        if (PlayerGoldManager.Instance != null)
        {
            PlayerGoldManager.Instance.OnGoldChanged += UpdateGold;
            UpdateGold(PlayerGoldManager.Instance.GetCurrentGold());
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnTimeChanged += UpdateTime;
        }
    }

    private void OnDestroy()
    {
        if (PlayerGoldManager.Instance != null)
        {
            PlayerGoldManager.Instance.OnGoldChanged -= UpdateGold;
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnTimeChanged -= UpdateTime;
        }
    }

    private void UpdateGold(int gold)
    {
        if (goldText != null)
        {
            goldText.text = $"{gold}G";
        }
    }

    private void UpdateTime(float totalSeconds)
    {
        if (timeText == null) return;

        TimeSpan timeSpan = TimeSpan.FromSeconds(totalSeconds);

        if (timeSpan.TotalHours >= 1)
        {
            timeText.text = string.Format("{0}:{1:D2}:{2:D2}", (int)timeSpan.TotalHours, timeSpan.Minutes, timeSpan.Seconds);
        }
        else
        {
            timeText.text = string.Format("{0}:{1:D2}", timeSpan.Minutes, timeSpan.Seconds);
        }
    }
}
