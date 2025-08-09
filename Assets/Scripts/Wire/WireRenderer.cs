using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;

[RequireComponent(typeof(LineRenderer))]
public class WireRenderer : MonoBehaviour
{
    private List<Transform> wireSegments = new();

    [Header("Safe")]

    [SerializeField] LineRenderer lineRenderer;
    public static WireRenderer Instance;

    private void Awake()
    {
        if (Instance != null && Instance != this) Destroy(Instance);
        Instance = this;
        CollectWireSegments();
    }

    private void Update()
    {
        if (wireSegments == null || wireSegments.Count == 0) return;

        // 座標リスト作成（車 -> セグメント1 -> セグメント2 -> ... -> safeEnd）
        int totalPoints = 1 + wireSegments.Count;
        lineRenderer.positionCount = totalPoints;

        int index = 0;

        // 車の位置（自分）
        lineRenderer.SetPosition(index++, transform.position);

        // セグメントたち
        foreach (Transform segment in wireSegments)
        {
            lineRenderer.SetPosition(index++, segment.position);
        }
    }

    /// <summary>
    /// 車のHingeJointからつながっているワイヤーセグメントをすべてたどる。ワイヤーを更新したあと必ず実行する。
    /// </summary>
    public void CollectWireSegments()
    {
        wireSegments.Clear();

        // 最初のHingeJoint（車に付いてるやつ）
        HingeJoint currentJoint = GetComponent<HingeJoint>();
        if (currentJoint == null)
        {
            Debug.LogWarning("車にHingeJointが付いていません");
            return;
        }

        Rigidbody connectedBody = currentJoint.connectedBody;

        while (connectedBody != null)
        {
            Transform segmentTransform = connectedBody.transform;

            wireSegments.Add(segmentTransform);

            HingeJoint nextJoint = segmentTransform.GetComponent<HingeJoint>();
            if (nextJoint == null)
                break;

            connectedBody = nextJoint.connectedBody;
        }
    }
    public void Disable()
    {
        enabled = false;
    }
    public void Activate()
    {
        enabled = true;
    }

    [SerializeField] GameObject wire;
    public void AddWire(int count)
    {
        var hinge = GetComponent<HingeJoint>();
        Rigidbody rb = hinge.connectedBody;
        for (int i = 0; i < count; i++)
        {
            var newHinge = Instantiate(wire, transform.position, Quaternion.identity).GetComponent<HingeJoint>();
            newHinge.connectedBody = rb;
            rb = newHinge.GetComponent<Rigidbody>();
        }
        hinge.connectedBody = rb;
        CollectWireSegments();
    }
}
