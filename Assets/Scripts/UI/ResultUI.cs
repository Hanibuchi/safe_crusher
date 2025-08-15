using UnityEngine;
using UnityEngine.UI;
using TMPro;
using naichilab;
using System;
using unityroom.Api;

public class ResultUI : MonoBehaviour
{
    [Header("UI Components")]

    [SerializeField] private TextMeshProUGUI resultText;
    [SerializeField] private TextMeshProUGUI hpText;
    [SerializeField] GameObject hpTextObj;
    [SerializeField] private TextMeshProUGUI goldText;
    [SerializeField] TextMeshProUGUI timeText;
    [SerializeField] GameObject timeTextObj;
    [SerializeField] private TextMeshProUGUI commentText;
    [SerializeField] private Button retryButton;
    [SerializeField] private Button xButton;
    [SerializeField] AudioClip clearSound;

    private void Awake()
    {
        if (retryButton != null)
        {
            retryButton.onClick.AddListener(OnRetryButtonClicked);
        }
        else
        {
            Debug.LogError("Retryボタンがインスペクタで設定されていません！");
        }
        if (xButton != null)
        {
            xButton.onClick.AddListener(OnXButtonClicked);
        }
        else
        {
            Debug.LogError("Xボタンがインスペクタで設定されていません！");
        }
    }

    int _remainingHP;
    int _earnedGold;
    string _clearTimeStr;
    float _clearTime;
    /// <summary>
    /// ResultUIを開いて情報を表示する
    /// </summary>
    /// <param name="remainingHP">金庫の残りHP</param>
    /// <param name="earnedGold">稼いだ金額</param>
    public void Open(int remainingHP, int earnedGold)
    {
        _remainingHP = remainingHP;
        _earnedGold = earnedGold;
        gameObject.SetActive(true);

        if (remainingHP > 0)
        {
            resultText.text = "ゲームオーバー";
            timeTextObj.SetActive(false);
            hpTextObj.SetActive(true);
        }
        else
        {
            resultText.text = "ゲームクリア！";
            timeTextObj.SetActive(true);
            hpTextObj.SetActive(false);
            _clearTime = GameManager.Instance.ElapsedTime;
            TimeSpan timeSpan = TimeSpan.FromSeconds(_clearTime);
            if (timeSpan.TotalHours >= 1)
            {
                _clearTimeStr = string.Format("{0}:{1:D2}:{2:D2}", (int)timeSpan.TotalHours, timeSpan.Minutes, timeSpan.Seconds);
            }
            else
            {
                _clearTimeStr = string.Format("{0}:{1:D2}", timeSpan.Minutes, timeSpan.Seconds);
            }
            timeText.text = _clearTimeStr;

            UnityroomApiClient.Instance.SendScore(2, (int)_clearTime, ScoreboardWriteMode.HighScoreAsc);

            if (clearSound != null)
                AudioSource.PlayClipAtPoint(clearSound, Camera.main.transform.position);
        }

        // 表示をいい感じに整形
        hpText.text = $"{remainingHP}";
        goldText.text = $"{earnedGold}G";

        commentText.text = Comment();
    }

    private void OnRetryButtonClicked()
    {
        GameManager.Instance.Restart();
    }

    private void OnXButtonClicked()
    {
        string tweet;
        if (_remainingHP > 0)
        {
            tweet = $"【ぶつけて壊せ！金庫クラッシャー】\n{Comment()}\n" +
                          $"金庫の残りHP {_remainingHP}\n" +
                          $"獲得金額 {_earnedGold}G\n";
        }
        else
        {
            tweet = $"【ぶつけて壊せ！金庫クラッシャー】ゲームクリア！\n{Comment()}\n" +
                          $"獲得金額 {_earnedGold}G\n" +
                          $"クリアタイム {_clearTimeStr}\n";
        }
        UnityRoomTweet.Tweet("safe_crusher", tweet, "unityroom", "unity1week", "ローグライク", "金庫クラッシャー");
    }
    private string Comment()
    {
        var remainingHPRate = (float)_remainingHP / Safe.Instance.GetMaxHP();
        if (remainingHPRate <= 0)
        {
            if (_clearTime < 30)
                return "神速クリア！最速の称号は君のものだ！";
            else if (_clearTime < 60)
                return "驚異の速さ！伝説に残るプレイだね！";
            else if (_clearTime < 120)
                return "圧倒的なスピード！誰にも追いつけないよ！";
            else if (_clearTime < 150)
                return "素早い判断で見事にクリア！";
            else if (_clearTime < 180)
                return "爽快なスピード感！さすがだよ！";
            else if (_clearTime < 240)
                return "速さと安定感を両立したナイスクリア！";
            else if (_clearTime < 300)
                return "焦らず着実に速さを保ったね！";
            else if (_clearTime < 360)
                return "速さを意識した確実なクリア！素晴らしい！";
            else if (_clearTime < 420)
                return "スピードを維持しつつ無事クリア！お疲れさま！";
            else if (_clearTime < 480)
                return "じっくりでもあきらめずクリアしたね！";
            else if (_clearTime < 540)
                return "長時間の挑戦、お疲れさま！根気強さが光ってる！";
            else if (_clearTime < 600)
                return "時間はかかったけど勝利は勝利だ！";
            else
                return "クリアおめでとう！時間をかけての勝利だよ！";
        }
        else if (remainingHPRate < 0.0001f)
        {
            return "惜しい！あと少しで金庫を壊せたのに！";
        }
        else if (remainingHPRate < 0.31f)
        {
            return "もう少し！金庫を壊すまであと一歩だよ！";
        }
        else if (remainingHPRate < 0.56f)
        {
            return "かなり金庫にダメージを与えられてるよ！次はクリアを目指そう！";
        }
        else if (remainingHPRate < 0.75f)
        {
            return "まずまず！金庫にダメージを与えられているね！";
        }
        else if (remainingHPRate < 0.89f)
        {
            return "がんばったね！でもまだ金庫はしっかり残っているよ！";
        }
        else if (remainingHPRate < 0.97f)
        {
            return "まだまだ！金庫のHPはかなり残ってるよ！";
        }
        else
        {
            return "ほぼ無傷！金庫はほとんど壊れていないよ！";
        }
    }


}
