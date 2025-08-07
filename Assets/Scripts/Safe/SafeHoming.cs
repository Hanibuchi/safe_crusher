using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class SafeHoming : MonoBehaviour
{
    [SerializeField] private LayerMask buildingLayer;          // 建物のレイヤー
    [SerializeField] private float searchRadius = 10f;         // 検索する範囲（インスペクタから設定）

    private Rigidbody rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        if (!FragManager.Instance.isSafeHomingEnabled) return;

        Collider[] colliders = Physics.OverlapSphere(transform.position, searchRadius, buildingLayer);

        if (colliders.Length == 0) return;

        Transform nearest = GetNearestTarget(colliders);
        if (nearest == null) return;

        Vector3 direction = (nearest.position - transform.position);
        float distance = direction.magnitude;

        if (distance <= 0.01f) return;

        direction.Normalize();

        // 力は距離の逆数で調整（近いほど強い → 逆にすると "遠いほど弱い" になる）
        float pullStrength = FragManager.Instance.safeHomingForce / distance;

        rb.AddForce(direction * pullStrength, ForceMode.Acceleration);
    }

    private Transform GetNearestTarget(Collider[] colliders)
    {
        Transform nearest = null;
        float minDistance = float.MaxValue;

        foreach (var col in colliders)
        {
            float dist = (col.transform.position - transform.position).sqrMagnitude;
            if (dist < minDistance)
            {
                minDistance = dist;
                nearest = col.transform;
            }
        }

        return nearest;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, searchRadius);
    }
}
