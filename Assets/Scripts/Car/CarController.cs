using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Rigidbody))]
public class CarController : MonoBehaviour
{
    [SerializeField]
    private float currentSpeed = 0f;

    [SerializeField]
    public float targetSpeed = 0f;

    [SerializeField]
    private float speedLerpRate = 0.9f; // 収束速度

    public float handling = 100f; // ハンドリング性能

    private AudioSource steeringAudioSource;

    private Rigidbody rb;
    public static CarController Instance;

    // ← 追加：スマホボタンから渡す入力値
    float steerInputMobile = 0f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(Instance);
        }
        Instance = this;
        enabled = false;
        rb = GetComponent<Rigidbody>();
        steeringAudioSource = gameObject.GetComponent<AudioSource>();
    }
    void Start()
    {
        GameManager.Instance.Paused += StopSteringAudio;
    }
    void StopSteringAudio()
    {
        if (steeringAudioSource.isPlaying)
            steeringAudioSource.Stop();
    }
    void OnDestroy()
    {
        GameManager.Instance.Paused -= StopSteringAudio;
    }
    private void Update()
    {
        if (GameManager.Instance.IsPaused) return; // ここで完全に終了

        // 入力取得
        float steerInput = Input.GetAxisRaw("Horizontal");
        if (steerInput == 0f) // PCで入力ない場合だけスマホ入力を使う
        {
            steerInput = steerInputMobile;
        }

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
        currentSpeed = Mathf.Lerp(currentSpeed, targetSpeed * FragManager.Instance.maxSpeedMultipler, speedLerpRate * Time.deltaTime);

    }

    private void FixedUpdate()
    {
        // 前方に進む力を加える
        rb.linearVelocity = transform.forward * currentSpeed;
    }

    public void OnGameStart()
    {
        enabled = true;
    }

    public void OnGameOver()
    {
        enabled = false;
        if (steeringAudioSource.isPlaying)
            steeringAudioSource.Stop();
    }



    // ← スマホボタンから呼ぶ用
    public void OnLeftButtonDown() { steerInputMobile = -1f; }
    public void OnLeftButtonUp() { steerInputMobile = 0f; }
    public void OnRightButtonDown() { steerInputMobile = 1f; }
    public void OnRightButtonUp() { steerInputMobile = 0f; }
}
