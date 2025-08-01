// SplashScreenController.cs
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using DG.Tweening; // <<< DOTWEEN: Thêm thư viện DoTween

public class SplashScreenController : MonoBehaviour
{
    [Header("Settings")]
    public float displayTime = 3f; // Tổng thời gian hiển thị
    public float fadeOutDuration = 0.5f; // Thời gian mờ dần
    public string loadingSceneName = "LoadScene";
    public string mainMenuSceneName = "MainMenu";

    [Header("Components")]
    public CanvasGroup splashCanvasGroup; // <<< Kéo CanvasGroup của Splash Screen vào đây

    void Start()
    {
        if (splashCanvasGroup == null)
        {
            Debug.LogError("Splash CanvasGroup is not assigned!", this);
            return;
        }

        // <<< DOTWEEN: Thay thế Coroutine bằng DoTween Sequence
        splashCanvasGroup.alpha = 1f;

        Sequence splashSequence = DOTween.Sequence();

        // Đợi (tổng thời gian - thời gian fade out)
        splashSequence.AppendInterval(displayTime - fadeOutDuration);

        // Sau đó mờ dần
        splashSequence.Append(splashCanvasGroup.DOFade(0, fadeOutDuration));

        // Khi hoàn thành, tải scene tiếp theo
        splashSequence.OnComplete(LoadNextScene);
    }

    private void LoadNextScene()
    {
        SceneFader.Instance.FadeOut(fadeOutDuration, () => {
            PlayerPrefs.SetString("SceneToLoad", mainMenuSceneName);
            PlayerPrefs.Save();
            SceneManager.LoadScene(loadingSceneName);
        });
    }
}