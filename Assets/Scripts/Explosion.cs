using UnityEngine;

[RequireComponent(typeof(ParticleSystem))]
[RequireComponent(typeof(SphereCollider))]
public class Explosion : MonoBehaviour, IDamageSource
{
    private float lifetime;
    private float elapsedTime;
    private float targetRadius;

    private SphereCollider sphereCollider;

    public int GetDamage()
    {
        return FragManager.Instance.explosionDamage;
    }

    private void Start()
    {
        var particle = GetComponent<ParticleSystem>();
        sphereCollider = GetComponent<SphereCollider>();

        var main = particle.main;
        main.startSpeed = FragManager.Instance.explosionSpeed;

        // 半径をパーティクル速度 × 寿命 で見積もる
        lifetime = main.startLifetime.constant;
        targetRadius = main.startSpeed.constant * lifetime;

        sphereCollider.radius = 0f; // 最初は0からスタート

        Destroy(gameObject, lifetime); // 一定時間後に削除
    }

    private void Update()
    {
        elapsedTime += Time.deltaTime;

        // 徐々にradiusを拡大していく
        float progress = Mathf.Clamp01(elapsedTime / lifetime);
        sphereCollider.radius = Mathf.Lerp(0f, targetRadius, progress);
    }
}
