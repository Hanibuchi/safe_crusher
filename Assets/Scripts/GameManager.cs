using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
        Instance = this;
        AudioListener.volume = 0.5f;
    }

    public void GameStart()
    {
        // ゲーム開始時の処理
    }
    [SerializeField] GameObject gameOverMenu;
    public void GameOver()
    {
        var ui = Instantiate(gameOverMenu).GetComponent<ResultUI>();
        ui.Open(Safe.Instance.GetCurrentHP(), PlayerGoldManager.Instance.GetCurrentGold());
    }
    public void Restart()
    {

    }
}
