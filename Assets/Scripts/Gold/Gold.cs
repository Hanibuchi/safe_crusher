using UnityEngine;

public class Gold : MonoBehaviour
{
    [Header("このゴールドの価値")]
    [SerializeField]
    private int value = 10;

    [SerializeField]
    private float lifetime = 10f;

    private void Start()
    {
        Destroy(gameObject, lifetime); // 一定時間で自動削除
    }

    public int GetValue()
    {
        return value;
    }

    /// <summary>
    /// プレイヤーに取得された時に呼ばれる
    /// </summary>
    public void Collect()
    {
        // アニメーションやエフェクトを入れたいならここに
        Destroy(gameObject);
    }
}
