using System.Collections;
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

    [Header("移動設定")]
    [SerializeField] RectTransform titleUI;
    [SerializeField] private Vector3 startOffset = new Vector3(0, 300, 0); // 上から
    [SerializeField] private float moveDuration = 1f;
    [SerializeField] private Vector3 targetPosition;

    [Header("フェード設定")]
    [SerializeField] private float fadeDuration = 1f;

    private CanvasGroup canvasGroup;

    private void Start()
    {
        // 初期位置を上にオフセット
        titleUI.localPosition = targetPosition + startOffset;

        // CanvasGroup を確保（なければ追加）
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }

        canvasGroup.alpha = 1f;

        // 移動開始
        StartCoroutine(MoveDownCoroutine());
    }

    private IEnumerator MoveDownCoroutine()
    {
        Vector3 start = titleUI.localPosition;
        Vector3 end = targetPosition;
        float time = 0f;

        while (time < moveDuration)
        {
            time += Time.deltaTime;
            float t = Mathf.Clamp01(time / moveDuration);
            titleUI.localPosition = Vector3.Lerp(start, end, t);
            yield return null;
        }

        titleUI.localPosition = end;
    }

    /// <summary>
    /// 外部から呼び出すことでタイトルがフェードアウトし、削除される
    /// </summary>
    public void Close()
    {
        StartCoroutine(FadeOutCoroutine());
    }

    private IEnumerator FadeOutCoroutine()
    {
        float time = 0f;
        while (time < fadeDuration)
        {
            time += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(time / fadeDuration);
            canvasGroup.alpha = 1f - t;
            yield return null;
        }

        canvasGroup.alpha = 0f;
        Destroy(gameObject);
    }

    private void OnStartButtonClicked()
    {
        GameManager.Instance.OnStartButtonClicked();
    }
}
