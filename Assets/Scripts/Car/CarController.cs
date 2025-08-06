using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class CarController : MonoBehaviour
{
    [SerializeField]
    private float currentSpeed = 0f;

    [SerializeField]
    private float targetSpeed = 20f;

    [SerializeField]
    private float speedLerpRate = 0.9f; // 収束速度

    [SerializeField]
    private float handling = 100f; // ハンドリング性能

    private AudioSource steeringAudioSource;

    private Rigidbody rb;
    public static CarController Instance;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(Instance);
            return;
        }
        Instance = this;
        rb = GetComponent<Rigidbody>();
        steeringAudioSource = gameObject.GetComponent<AudioSource>();
    }

    private void Update()
    {
        // 入力取得
        float steerInput = Input.GetAxisRaw("Horizontal");

        if (steerInput != 0f)
        {
            if (!steeringAudioSource.isPlaying)
                steeringAudioSource.Play();
        }
        else
        {
            if (steeringAudioSource.isPlaying)
                steeringAudioSource.Stop();
        }

        // 回転処理
        transform.Rotate(Vector3.up, steerInput * handling * Time.deltaTime);
        // 速度収束
        currentSpeed = Mathf.Lerp(currentSpeed, targetSpeed, speedLerpRate * Time.deltaTime);
    }

    private void FixedUpdate()
    {
        // 前方に進む力を加える
        rb.linearVelocity = transform.forward * currentSpeed;
    }

    // 外部から速度の収束先を設定する
    public void SetTargetSpeed(float newTargetSpeed)
    {
        targetSpeed = newTargetSpeed;
    }

    // 外部から収束速度を設定する
    public void SetSpeedLerpRate(float newLerpRate)
    {
        speedLerpRate = newLerpRate;
    }

    // 外部からハンドリングを設定する
    public void SetHandling(float newHandling)
    {
        handling = newHandling;
    }

    public void OnGameOver()
    {
        enabled = false;
        if (steeringAudioSource.isPlaying)
            steeringAudioSource.Stop();
    }
}
