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
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void SpawnGold(Vector3 position, int amount)
    {
        int gold100 = amount / 100;
        int gold10 = amount % 100 / 10;
        int gold1 = amount % 10;

        for (int i = 0; i < gold100; i++)
            Instantiate(goldPrefab100, position, Quaternion.identity);

        for (int i = 0; i < gold10; i++)
            Instantiate(goldPrefab10, position, Quaternion.identity);

        for (int i = 0; i < gold1; i++)
            Instantiate(goldPrefab1, position, Quaternion.identity);
    }
}
