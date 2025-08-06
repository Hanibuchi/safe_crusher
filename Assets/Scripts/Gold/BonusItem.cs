using System.Collections.Generic;
using UnityEngine;

public class BonusItem : MonoBehaviour
{
    [Tooltip("このオブジェクトに触れると削除されるタグのリスト")]
    [SerializeField] private List<string> targetTags = new List<string>();

    [Tooltip("回転速度（度/秒）")]
    [SerializeField] private float rotationSpeed = 90f;

    private void Update()
    {
        // y軸を軸にして回転
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        // タグが指定されたリストに含まれていれば自身を削除
        if (targetTags.Contains(other.tag))
        {
            Destroy(gameObject);
        }
    }
}
