using UnityEngine;
using UnityEngine.UI;

public class TutorialPanelController : MonoBehaviour
{
    [Header("UI設定")]
    [SerializeField] private Button nextButton;          // 次に進むためのボタン

    [Header("ゲーム開始設定")]
    [SerializeField] private bool startGameOnNext = false; // 次に進んだらゲーム開始するか
    [SerializeField] AudioClip clip;

    private void Start()
    {
        if (nextButton != null)
        {
            nextButton.onClick.AddListener(OnNextButtonClicked);
        }
        else
        {
            Debug.LogWarning("Next Button が設定されていません: " + gameObject.name);
        }
    }


    private void OnNextButtonClicked()
    {
        // ゲーム開始フラグが立っていたらGameManager経由で開始
        if (startGameOnNext)
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.GameStart();
            }
            else
            {
                Debug.LogWarning("GameManagerがシーンに存在しません");
            }
        }
        AudioSource.PlayClipAtPoint(clip, Camera.main.transform.position);

        // このオブジェクトを削除
        Destroy(gameObject);
    }
}
