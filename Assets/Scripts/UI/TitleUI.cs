using UnityEngine;
using UnityEngine.UI;

public class TitleUI : MonoBehaviour
{
    [SerializeField] private Button startButton;

    private void Awake()
    {
        if (startButton != null)
        {
            startButton.onClick.AddListener(OnStartButtonClicked);
        }
        else
        {
            Debug.LogError("Startボタンがインスペクタで設定されていません！");
        }
    }

    private void OnStartButtonClicked()
    {
        GameManager.Instance.GameStart();
    }
}
