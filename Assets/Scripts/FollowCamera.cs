using UnityEngine;

public class FollowCamera : MonoBehaviour
{
    public static FollowCamera Instance { get; private set; }


    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(Instance);
            return;
        }

        Instance = this;
    }
    [Header("追従対象（車）")]
    [SerializeField] private Transform target;

    [Header("カメラの相対位置（ワールド座標系）")]
    [SerializeField] private Vector3 fixedOffset = new(-20, 20f, 20f);

    [Header("カメラの固定角度")]
    [SerializeField] private Vector3 fixedRotation = new(30f, 135f, 0f);

    private void LateUpdate()
    {
        if (target == null) return;

        // 車の位置にオフセットを加えてカメラ位置を更新
        transform.position = target.position + fixedOffset;

        // 常に固定角度に設定（変更が即反映される）
        transform.rotation = Quaternion.Euler(fixedRotation);
    }

    // 外部からオフセットを変更
    public void SetFixedOffset(Vector3 newOffset)
    {
        fixedOffset = newOffset;
    }

    // 外部から回転を変更（即時適用）
    public void SetFixedRotation(Vector3 newRotation)
    {
        fixedRotation = newRotation;
    }

    // 外部から追従対象を設定
    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }
}
