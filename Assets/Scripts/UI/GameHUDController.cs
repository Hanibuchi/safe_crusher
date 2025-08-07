using UnityEngine;
using UnityEngine.UI;

public class GameHUDController : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private Slider volumeSlider;

    private void Start()
    {
        // 初期音量スライダー設定
        volumeSlider.value = AudioListener.volume;
        volumeSlider.onValueChanged.AddListener(SetVolume);

    }

    private void SetVolume(float volume)
    {
        AudioListener.volume = volume;
    }
}
