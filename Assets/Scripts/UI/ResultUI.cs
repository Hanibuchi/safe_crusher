using UnityEngine;
using UnityEngine.UI;
using TMPro;
using naichilab;

public class ResultUI : MonoBehaviour
{
    [Header("UI Components")]

    [SerializeField] private TextMeshProUGUI resultText;
    [SerializeField] private TextMeshProUGUI hpText;
    [SerializeField] private TextMeshProUGUI goldText;
    [SerializeField] private TextMeshProUGUI commentText;
    [SerializeField] private Button retryButton;
    [SerializeField] private Button xButton;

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
            resultText.text = "ゲームオーバー";
        else
            resultText.text = "ゲームクリア！";

        // 表示をいい感じに整形
        hpText.text = $"{remainingHP}";
        goldText.text = $"{earnedGold}";

        commentText.text = Comment();
    }

    private void OnRetryButtonClicked()
    {
        GameManager.Instance.Restart();
    }

    private void OnXButtonClicked()
    {
        string tweet = $"【ぶつけて壊せ！金庫クラッシャー】\n{Comment()}\n" +
                       $"金庫の残りHP：{_remainingHP}\n" +
                       $"獲得額：{_earnedGold}G\n";
        UnityRoomTweet.TweetWithImage("safe_crusher", tweet, "unityroom", "unity1week", "#金庫クラッシャー");
    }

    private string Comment()
    {
        if (_remainingHP <= 0)
        {
            return "金庫が破壊された…！";
        }
        else if (_remainingHP < 200)
        {
            return "ギリギリの防衛に成功！";
        }
        else if (_remainingHP < 500)
        {
            return "善戦！金庫を守りきった！";
        }
        else
        {
            return "完璧な防衛！無傷の金庫！";
        }
    }
}
