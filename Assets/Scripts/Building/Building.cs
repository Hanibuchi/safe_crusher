using System.Collections.Generic;
using UnityEngine;

public class Building : MonoBehaviour, IDamageSource
{
    [Header("destroy tags")]
    [Tooltip("このタグのついたオブジェクトに触れると破壊される")]
    [SerializeField] private List<string> destroyOnTags = new() { "Safe", "Car" };

    [Header("effect")]
    [SerializeField] private AudioClip destroySound;
    [SerializeField] private GameObject destroyEffectPrefab;

    [Header("money")]
    [SerializeField] private int damage = 10; // 破壊時の基礎ダメージ（お金の量に比例）

    [SerializeField] private bool isDestroyed = false;

    public int GetDamage()
    {
        return damage;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (isDestroyed) return;

        string otherTag = collision.gameObject.tag;

        if (destroyOnTags.Contains(otherTag))
        {
            DestroyBuilding(collision.contacts[0].point);
        }
    }

    private void DestroyBuilding(Vector3 position)
    {
        isDestroyed = true;

        // 効果音
        if (destroySound != null)
            AudioSource.PlayClipAtPoint(destroySound, Camera.main.transform.position);

        // パーティクル生成
        if (destroyEffectPrefab != null)
            Instantiate(destroyEffectPrefab, position, Quaternion.identity);

        // お金を落とす（FragManager が許可していれば）
        if (FragManager.Instance != null && FragManager.Instance.enableGoldDrop)
        {
            int goldAmount = Mathf.RoundToInt(damage * GoldManager.Instance.goldMultiplier);
            // 実際のゴールド生成は GoldManager に任せる
            GoldManager.Instance.SpawnGold(position, goldAmount);
        }

        if (MapGenerator.Instance != null)
        {
            MapGenerator.Instance.ClearBuildingAt(mapX, mapY);
        }
        // 自身を破壊
        Destroy(gameObject);
    }

    private int mapX, mapY;
    public void SetMapPosition(int x, int y)
    {
        mapX = x;
        mapY = y;
    }
}
