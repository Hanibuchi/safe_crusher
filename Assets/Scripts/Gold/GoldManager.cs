using UnityEngine;

public class GoldManager : MonoBehaviour
{
    public static GoldManager Instance { get; private set; }

    public float goldMultiplier = 1.0f;
    [SerializeField] GameObject goldPrefab1;
    [SerializeField] GameObject goldPrefab10;
    [SerializeField] GameObject goldPrefab100;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(Instance);
        }
        Instance = this;
    }


    [Header("初期力の範囲")]
    [SerializeField] private float maxForce = 30f;
    [Header("スポーン位置のオフセット範囲")]
    [SerializeField] private float spawnRadius = 1.0f;   // 出現範囲の半径

    public void SpawnGold(Vector3 position, int amount)
    {
        int gold100 = amount / 100;
        int gold10 = amount % 100 / 10;
        int gold1 = amount % 10;

        for (int i = 0; i < gold100; i++)
            SpawnWithRandomForce(goldPrefab100, position);

        for (int i = 0; i < gold10; i++)
            SpawnWithRandomForce(goldPrefab10, position);

        for (int i = 0; i < gold1; i++)
            SpawnWithRandomForce(goldPrefab1, position);
    }

    private void SpawnWithRandomForce(GameObject prefab, Vector3 center)
    {
        // ランダムな水平オフセット（XZ平面）
        Vector2 offset2D = Random.insideUnitCircle * spawnRadius;
        float yOffset = Random.Range(0f, spawnRadius); // Y方向は負にならないように

        Vector3 spawnPosition = center + new Vector3(offset2D.x, yOffset, offset2D.y);

        GameObject obj = Instantiate(prefab, spawnPosition, Quaternion.identity);

        Rigidbody rb = obj.GetComponent<Rigidbody>();
        if (rb != null)
        {
            float force = Random.Range(0, maxForce);
            Vector3 direction = Random.onUnitSphere;
            rb.AddForce(direction * force, ForceMode.Impulse);
        }
    }
}
