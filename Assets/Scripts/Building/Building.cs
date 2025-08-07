using System.Collections.Generic;
using Unity.VisualScripting;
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
        DetectOther(collision.gameObject, collision.contacts[0].point);
    }
    void OnTriggerEnter(Collider other)
    {
        DetectOther(other.gameObject, transform.position);
    }

    void DetectOther(GameObject other, Vector3 pos)
    {
        if (isDestroyed) return;

        string otherTag = other.tag;

        if (destroyOnTags.Contains(otherTag))
        {
            DestroyBuilding(pos);
        }
    }
    [SerializeField] GameObject explosion;
    [SerializeField] AudioClip explosionSound;
    [SerializeField] GameObject bonusItem;
    [SerializeField] bool isBonus = false;

    private void DestroyBuilding(Vector3 position)
    {
        isDestroyed = true;


        if (!FragManager.Instance.enableExplosion)
        {
            // パーティクル生成
            if (destroyEffectPrefab != null)
                Instantiate(destroyEffectPrefab, position, Quaternion.identity);
            // 効果音
            if (destroySound != null)
                AudioSource.PlayClipAtPoint(destroySound, Camera.main.transform.position);
        }
        else
        {
            if (explosion != null)
                Instantiate(explosion, position, Quaternion.identity);
            if (explosionSound != null)
                AudioSource.PlayClipAtPoint(explosionSound, Camera.main.transform.position);
        }

        // お金を落とす（FragManager が許可していれば）
        if (FragManager.Instance != null && FragManager.Instance.enableGoldDrop)
        {
            int goldAmount = Mathf.RoundToInt(damage * GoldManager.Instance.goldMultiplier);
            // 実際のゴールド生成は GoldManager に任せる
            GoldManager.Instance.SpawnGold(position, goldAmount);
        }
        
        if (Random.value < FragManager.Instance.bonusItemRate || isBonus)
        {
            Instantiate(bonusItem, transform.position, Quaternion.identity);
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
