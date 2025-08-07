using System.Collections.Generic;
using UnityEngine;

public class CarAppearanceChanger : MonoBehaviour
{
    [SerializeField] private List<GameObject> carPrefabs;        // 車の見た目リスト（Prefab）
    [SerializeField] private MeshFilter meshFilter;              // 見た目を変える対象のMeshFilter
    [SerializeField] private MeshRenderer meshRenderer;          // 見た目を変える対象のMeshRenderer

    public static CarAppearanceChanger Instance;
    void Awake()
    {
        if (Instance != null && Instance != this)
            Destroy(Instance);
        Instance = this;
    }

    private int currentIndex = 0;

    public void ChangeAppearance()
    {
        if (carPrefabs == null || carPrefabs.Count == 0)
        {
            Debug.LogWarning("Car prefab list is empty!");
            return;
        }

        if (meshFilter == null || meshRenderer == null)
        {
            Debug.LogError("MeshFilter or MeshRenderer is not assigned!");
            return;
        }

        // 次のインデックスへ（ループ）
        currentIndex = (currentIndex + 1) % carPrefabs.Count;

        GameObject prefab = carPrefabs[currentIndex];

        // MeshFilter と MeshRenderer を取得
        MeshFilter prefabMeshFilter = prefab.GetComponentInChildren<MeshFilter>();
        MeshRenderer prefabMeshRenderer = prefab.GetComponentInChildren<MeshRenderer>();

        if (prefabMeshFilter == null || prefabMeshRenderer == null)
        {
            Debug.LogWarning($"Missing MeshFilter or MeshRenderer in prefab: {prefab.name}");
            return;
        }

        // 見た目の更新
        meshFilter.mesh = prefabMeshFilter.sharedMesh;
        meshRenderer.materials = prefabMeshRenderer.sharedMaterials;
    }
}
