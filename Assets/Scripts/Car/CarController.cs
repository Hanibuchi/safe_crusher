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


    [Header("ロール設定")]
    [SerializeField] private float speedMaxRollAngleRatio = 0.3f; // 最大ロール角
    [SerializeField] private float carWidth = 0f;      // 車幅（0なら自動取得）
    [SerializeField] private float rollLerpSpeed = 0.9f; // ロール補間速度
    [SerializeField] private float rollLerpSpeedToZero = 5f; // ロール補間速度
    private float baseYPos; float yawAngle; // 車の向き(Y軸)
    float currentRollAngle;

    [SerializeField] private AudioSource hornAudioSource; // クラクション用
    [SerializeField] private Vector2 hornIntervalRange = new Vector2(3f, 8f); // 次のクラクションまでの時間(ランダム)
    [SerializeField] private float doubleHornDelay = 0.2f; // 2回目までの間隔

    private float hornTimer = 0f;      // 次のクラクションまでの残り時間
    private bool hornSecondPending = false; // 2回目を待っているかどうか
    private float hornSecondTimer = 0f;     // 2回目の残り時間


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



        // 自動幅取得（MeshRendererがある場合）
        if (carWidth <= 0f)
        {
            var renderer = GetComponentInChildren<MeshRenderer>();
            if (renderer != null)
                carWidth = renderer.bounds.size.x;
        }

        baseYPos = transform.position.y;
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
        if (GameManager.Instance.IsPaused) return;

        // --- クラクション処理 ---
        if (!hornSecondPending)
        {
            hornTimer -= Time.deltaTime;
            if (hornTimer <= 0f)
            {
                hornAudioSource.Play();
                hornSecondPending = true;
                hornSecondTimer = doubleHornDelay; // 2回目までの待ち時間
            }
        }
        else
        {
            hornSecondTimer -= Time.deltaTime;
            if (hornSecondTimer <= 0f)
            {
                hornAudioSource.Play();
                hornSecondPending = false;
                hornTimer = Random.Range(hornIntervalRange.x, hornIntervalRange.y); // 次の間隔をセット
            }
        }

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

        // 進行方向(Y軸回転)
        yawAngle += steerInput * handling * Time.deltaTime;

        // ロール角補間
        float targetRollAngle = -steerInput * currentSpeed * speedMaxRollAngleRatio;
        if (targetRollAngle != 0)
            currentRollAngle = Mathf.Lerp(currentRollAngle, targetRollAngle, rollLerpSpeed * Time.deltaTime);
        else
            currentRollAngle = Mathf.Lerp(currentRollAngle, targetRollAngle, rollLerpSpeedToZero * Time.deltaTime);

        // 高さ補正
        float heightOffset = Mathf.Abs(Mathf.Sin(currentRollAngle * Mathf.Deg2Rad)) * (carWidth / 2f);
        Vector3 pos = transform.position;
        pos.y = baseYPos + heightOffset;
        transform.position = pos;

        // 回転合成
        transform.rotation = Quaternion.Euler(0f, yawAngle, currentRollAngle);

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
