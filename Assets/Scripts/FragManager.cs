using UnityEngine;

public class FragManager : MonoBehaviour
{
    public static FragManager Instance { get; private set; }

    public bool enableGoldDrop = false;

    public bool enableExplosion = false;
    public float explosionSpeed = 20;
    public int explosionDamage = 20;
    public float bonusItemRate = 0f;
    public float damageMultiplier = 1;
    public bool isGoldAttractEnabled = false;
    public float goldAttractRange = 0;
    public bool isSafeHomingEnabled = false;
    public float safeHomingForce = 0;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }
}
