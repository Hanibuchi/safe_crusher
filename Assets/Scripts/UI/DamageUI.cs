using TMPro;
using UnityEngine;

public class DamageUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI text;
    [SerializeField] private float duration = 1.0f;
    [SerializeField] private float floatSpeed = 1.0f;

    private Vector3 targetWorldPos;
    private float timer = 0f;
    private Color originalColor;

    void Awake()
    {
        originalColor = text.color;
    }

    public void Setup(Vector3 pos, int damage)
    {
        targetWorldPos = pos;
        text.text = $"{damage}";
        Destroy(gameObject, duration); // 自動で消える
    }

    private void Update()
    {
        // 経過時間を更新
        timer += Time.deltaTime;

        // ワールド座標をスクリーン座標に変換してUIを位置更新
        transform.position = RectTransformUtility.WorldToScreenPoint(Camera.main, targetWorldPos);
        targetWorldPos += Vector3.up * floatSpeed * Time.deltaTime;

        // 透明度を徐々に下げる
        float alpha = Mathf.Clamp01(1 - (timer / duration));
        text.color = new Color(originalColor.r, originalColor.g, originalColor.b, alpha);
    }
}
