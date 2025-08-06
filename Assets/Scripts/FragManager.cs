using UnityEngine;

public class FragManager : MonoBehaviour
{
    public static FragManager Instance { get; private set; }

    public bool enableGoldDrop = false;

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
