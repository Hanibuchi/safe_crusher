using UnityEngine;

public class GoldMagnet : MonoBehaviour
{
    [SerializeField] private LayerMask goldLayer; // ゴールド用レイヤーを指定
    [SerializeField] private float pullSpeed = 10f; // 引き寄せスピード

    private void Update()
    {
        if (!FragManager.Instance.isGoldAttractEnabled) return;

        float range = FragManager.Instance.goldAttractRange;
        Collider[] goldsInRange = Physics.OverlapSphere(transform.position, range, goldLayer);

        foreach (var gold in goldsInRange)
        {
            // ゴールドの方向へ引っ張る
            Transform goldTransform = gold.transform;
            Vector3 direction = (transform.position - goldTransform.position).normalized;

            // 移動（Rigidbodyがある場合はforceのほうが自然）
            goldTransform.position += direction * pullSpeed * Time.deltaTime;
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (FragManager.Instance == null) return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, FragManager.Instance.goldAttractRange);
    }
}
