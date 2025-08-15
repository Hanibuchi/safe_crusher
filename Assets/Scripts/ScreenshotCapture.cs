#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.IO;

public class EditorScreenshotCapture : MonoBehaviour
{
    [Header("保存設定")]
    [SerializeField] private string saveFolderPath = "Screenshots";
    [SerializeField] private string filePrefix = "screenshot_";
    [SerializeField] private int superSize = 1;

    private int screenshotCount = 0;

    [ContextMenu("Take Screenshot (Even if Paused)")]
    public void TakeScreenshot()
    {
        // シーンを再描画（エディタ停止中でも反映）
        SceneView.RepaintAll();
        EditorApplication.delayCall += () =>
        {
            if (!Directory.Exists(saveFolderPath))
                Directory.CreateDirectory(saveFolderPath);

            string fileName = $"{filePrefix}{System.DateTime.Now:yyyyMMdd_HHmmss}_{screenshotCount++}.png";
            string filePath = Path.Combine(saveFolderPath, fileName);

            ScreenCapture.CaptureScreenshot(filePath, superSize);
            Debug.Log($"スクリーンショット保存: {filePath}");
        };
    }
}
#endif
