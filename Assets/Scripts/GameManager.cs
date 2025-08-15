using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    [Header("UIプレハブ")]
    [SerializeField] GameObject titleUIPrefab;
    [SerializeField] GameObject volumeCanvas;
    [SerializeField] private GameObject goldAndTimeUIPrefab;
    [SerializeField] private GameObject playerHPCanvasPrefab;
    [SerializeField] private GameObject safeHealthUIPrefab;
    [SerializeField] private GameObject shopButtonUIPrefab;

    // 生成されたUIを保持
    TitleUI titleUI;
    VolumeController volumeController;
    private GoldAndTimeUI goldAndTimeUIInstance;
    private CarHPUI playerHPCanvasInstance;
    private SafeHPUI safeHealthUIInstance;
    private ShopButtonCanvas shopButtonUIInstance;


    [Header("BGM/SE")]
    [SerializeField] private AudioSource bgmAudio;
    [SerializeField] private AudioSource engineStartAudio;
    [SerializeField] private float delayToTutorial = 2f; // 秒数をInspectorで調整可能に

    [SerializeField] GameObject tutorialPrefab;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        DontDestroyOnLoad(gameObject);
        Instance = this;
        AudioListener.volume = 0.5f;

        titleUI = Instantiate(titleUIPrefab).GetComponent<TitleUI>();
        volumeController = Instantiate(volumeCanvas).GetComponent<VolumeController>();
        DontDestroyOnLoad(volumeController.gameObject);
        BGMStart();
    }
    public void OnStartButtonClicked()
    {
        StartCoroutine(StartSequence());
    }

    private System.Collections.IEnumerator StartSequence()
    {
        titleUI?.Close();
        yield return new WaitForSeconds(delayToTutorial);
        Instantiate(tutorialPrefab);
    }

    public void GameStart()
    {
        BGMStop();

        timeFromStartButtonPushedToCarStart = timeFromStartButtonPushedToCarStartAtFirst;
        StartCoroutine(SubGameStartCoroutine());
    }

    public void Restart()
    {
        BGMStop();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        timeFromStartButtonPushedToCarStart = timeFromStartButtonPushedToCarStartAtRestart;
        StartCoroutine(DelayedSubGameStart());
    }
    private IEnumerator DelayedSubGameStart()
    {
        yield return null; // 1フレーム待ってから呼ぶ
        StartCoroutine(SubGameStartCoroutine());
    }
    public void BGMStart()
    {
        if (bgmAudio != null && !bgmAudio.isPlaying) bgmAudio.Play(); // BGM停止
    }
    public void BGMStop()
    {
        if (bgmAudio != null && bgmAudio.isPlaying) bgmAudio.Stop(); // BGM停止
    }

    [SerializeField] float timeFromStartButtonPushedToCarStartAtFirst = 4f;
    [SerializeField] float timeFromStartButtonPushedToCarStartAtRestart = 2f;
    float timeFromStartButtonPushedToCarStart;
    [SerializeField] float timeFromCarStartToSafeActive = 0.5f;
    // ================================
    // サブゲーム開始処理（実質本編の開始）
    // ================================
    private IEnumerator SubGameStartCoroutine()
    {
        isRunning = true;
        isGameEnd = false;
        ResumeGame();
        // エンジン音再生
        if (engineStartAudio != null)
        {
            engineStartAudio.Play();
        }

        yield return new WaitForSeconds(timeFromStartButtonPushedToCarStart);

        // タイマーをリセット
        ResetTime();

        // 各種UIを生成
        if (goldAndTimeUIPrefab != null)
            goldAndTimeUIInstance = Instantiate(goldAndTimeUIPrefab).GetComponent<GoldAndTimeUI>();
        if (playerHPCanvasPrefab != null)
            playerHPCanvasInstance = Instantiate(playerHPCanvasPrefab).GetComponent<CarHPUI>();
        if (safeHealthUIPrefab != null)
            safeHealthUIInstance = Instantiate(safeHealthUIPrefab).GetComponent<SafeHPUI>();
        if (shopButtonUIPrefab != null)
            shopButtonUIInstance = Instantiate(shopButtonUIPrefab).GetComponent<ShopButtonCanvas>();

        // 車のゲーム開始処理
        CarController.Instance?.OnGameStart();

        // 少し待ってからSafeのゲーム開始処理
        yield return new WaitForSeconds(timeFromCarStartToSafeActive);
        Safe.Instance?.OnGameStart();

        BGMStart();
    }

    void Update()
    {
        if (isRunning)
        {
            elapsedTime += Time.deltaTime;
            OnTimeChanged?.Invoke(elapsedTime);
        }
    }

    private float elapsedTime = 0f;
    public bool isRunning = true;
    public float ElapsedTime => elapsedTime;
    public Action<float> OnTimeChanged;

    public void ResetTime()
    {
        elapsedTime = 0f;
    }

    bool isGameEnd = false;
    [SerializeField] GameObject gameOverMenu;
    public void GameEnd()
    {
        if (isGameEnd) return;//
        isGameEnd = true;
        PauseGame();
        // ゲーム中のUIを削除
        if (goldAndTimeUIInstance != null)
            Destroy(goldAndTimeUIInstance.gameObject);
        if (playerHPCanvasInstance != null)
            Destroy(playerHPCanvasInstance.gameObject);
        if (safeHealthUIInstance != null)
            Destroy(safeHealthUIInstance.gameObject);
        if (shopButtonUIInstance != null)
            Destroy(shopButtonUIInstance.gameObject);

        var ui = Instantiate(gameOverMenu).GetComponent<ResultUI>();
        ui.Open(Safe.Instance.GetCurrentHP(), PlayerGoldManager.Instance.GetCurrentGold());

    }

    private bool isPaused = false;
    public bool IsPaused => isPaused;
    public void PauseGame()
    {
        if (!isPaused)
        {
            isPaused = true;
            Time.timeScale = 0f;
            // 必要に応じて：BGM停止・UI表示など
            Paused?.Invoke();
        }
    }
    public event Action Paused;

    public void ResumeGame()
    {
        if (isPaused)
        {
            isPaused = false;
            Time.timeScale = 1f;
            // 必要に応じて：BGM再生・UI非表示など
        }
    }
}
