using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

public class LoadingScreenController : MonoBehaviour
{
    [Header("UI Elements")]
    public Slider progressBar;
    public TextMeshProUGUI progressText;
    public CanvasGroup pressToContinueCanvasGroup;

    [Header("Settings")]
    public float minimumLoadTime = 2.0f;
    public float progressAnimationSpeed = 2.0f;
    public float blinkDuration = 0.7f;

    private AsyncOperation operation;
    private bool readyToContinue = false;
    private bool shouldWaitForInput = true; // Biến quyết định xem có cần chờ không

    void Start()
    {
        // Đọc "tin nhắn" để quyết định hành vi
        // Nếu không có tin nhắn (giá trị 0), mặc định là sẽ chờ (từ Splash)
        // Nếu có tin nhắn là 1, sẽ tự động chuyển (từ Menu)
        shouldWaitForInput = PlayerPrefs.GetInt("LoadSceneWaitForInput", 1) == 1;

        // Gọi FadeIn ngay khi scene bắt đầu
        if (SceneFader.Instance != null)
        {
            SceneFader.Instance.FadeIn(0.5f);
        }

        if (progressBar != null) progressBar.value = 0;
        if (progressText != null) progressText.text = "0%";

        if (pressToContinueCanvasGroup != null)
        {
            pressToContinueCanvasGroup.gameObject.SetActive(false);
            pressToContinueCanvasGroup.alpha = 0;
        }

        string sceneToLoad = PlayerPrefs.GetString("SceneToLoad", "MainMenuScene");
        StartCoroutine(LoadSceneAsynchronously(sceneToLoad));
    }

    void Update()
    {
        // Chỉ lắng nghe input nếu game đang ở trạng thái chờ
        if (shouldWaitForInput && readyToContinue && Input.anyKeyDown)
        {
            readyToContinue = false;


            if (pressToContinueCanvasGroup != null)
            {
                pressToContinueCanvasGroup.DOKill();
                pressToContinueCanvasGroup.DOFade(0, 0.3f);
            }

            if (operation != null)
            {
                operation.allowSceneActivation = true;
            }
        }
    }

    private IEnumerator LoadSceneAsynchronously(string sceneName)
    {
        float startTime = Time.time;
        float displayedProgress = 0f;

        operation = SceneManager.LoadSceneAsync(sceneName);
        operation.allowSceneActivation = false;

        // Vòng lặp chạy cho đến khi thanh slider hiển thị đạt 100%
        while (displayedProgress < 1f)
        {
            float realProgress = Mathf.Clamp01(operation.progress / 0.9f);
            displayedProgress = Mathf.MoveTowards(displayedProgress, realProgress, Time.deltaTime / progressAnimationSpeed);
            if (progressBar != null) progressBar.value = displayedProgress;
            if (progressText != null) progressText.text = (displayedProgress * 100f).ToString("F0") + "%";
            yield return null;
        }

        // Đảm bảo thời gian loading tối thiểu
        float elapsedTime = Time.time - startTime;
        if (elapsedTime < minimumLoadTime)
        {
            yield return new WaitForSeconds(minimumLoadTime - elapsedTime);
        }

        // <<< LOGIC ĐIỀU KIỆN >>>
        if (shouldWaitForInput)
        {
            // Nếu cần chờ, hiển thị text và làm nhấp nháy
            if (pressToContinueCanvasGroup != null)
            {
                pressToContinueCanvasGroup.gameObject.SetActive(true);
                pressToContinueCanvasGroup.DOFade(1, blinkDuration)
                                          .SetEase(Ease.InOutSine)
                                          .SetLoops(-1, LoopType.Yoyo);
            }
            readyToContinue = true;
        }
        else
        {
            // Nếu không cần chờ, tự động kích hoạt scene mới
            operation.allowSceneActivation = true;
        }
    }
}
