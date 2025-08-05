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

    [Header("Settings")]
    public float minimumLoadTime = 2.5f;
    public float progressAnimationSpeed = 0.5f; // Tốc độ cập nhật thanh progress

    void Start()
    {
        if (progressBar != null) progressBar.value = 0;
        if (progressText != null) progressText.text = "0%";
        SceneFader.Instance.FadeIn(0.5f);

        string sceneToLoad = PlayerPrefs.GetString("SceneToLoad", "MainMenuScene");
        StartCoroutine(LoadSceneAsynchronously(sceneToLoad));
    }

    private IEnumerator LoadSceneAsynchronously(string sceneName)
    {
        float startTime = Time.time;

        // Bắt đầu quá trình tải scene bất đồng bộ
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);

        // Ngăn không cho scene tự động kích hoạt khi tải xong (90%)
        operation.allowSceneActivation = false;

        // [PHÂN TÍCH] Dừng mọi tween cũ của slider để đảm bảo an toàn.
        progressBar.DOKill();

        float currentProgress = 0f;

        // [PHÂN TÍCH] Vòng lặp này sẽ chạy cho đến khi scene được tải gần xong (progress = 0.9)
        // và thanh progress bar cũng đã chạy gần đến 100%.
        while (operation.progress < 0.9f || currentProgress < 0.99f)
        {
            // operation.progress chỉ chạy từ 0.0 đến 0.9. Ta cần chuyển nó về thang 0.0 - 1.0.
            float targetProgress = Mathf.Clamp01(operation.progress / 0.9f);

            // [PHÂN TÍCH] Thay vì gọi DOValue liên tục, ta dùng Lerp để di chuyển mượt mà giá trị hiện tại
            // về giá trị mục tiêu. Điều này cho cảm giác thanh loading luôn "chạy" chứ không bị giật.
            currentProgress = Mathf.Lerp(currentProgress, targetProgress, Time.deltaTime * (1 / progressAnimationSpeed));

            // Cập nhật UI trực tiếp từ giá trị đã được làm mượt
            if (progressBar != null) progressBar.value = currentProgress;
            if (progressText != null) progressText.text = (currentProgress * 100f).ToString("F0") + "%";

            yield return null;
        }

        // [PHÂN TÍCH] Khi vòng lặp kết thúc, đảm bảo thanh loading chạy đến 100% một cách mượt mà.
        // Dùng OnUpdate để text cũng được cập nhật theo trong quá trình tween cuối cùng này.
        if (progressBar != null)
        {
            progressBar.DOValue(1f, progressAnimationSpeed).SetEase(Ease.OutQuad).OnUpdate(() => {
                if (progressText != null) progressText.text = (progressBar.value * 100f).ToString("F0") + "%";
            });
        }

        // Đảm bảo thời gian loading tối thiểu
        float elapsedTime = Time.time - startTime;
        if (elapsedTime < minimumLoadTime)
        {
            yield return new WaitForSeconds(minimumLoadTime - elapsedTime);
        }

        // [PHÂN TÍCH] Đã tải xong và đã đợi đủ thời gian, giờ thì cho phép kích hoạt scene mới.
        operation.allowSceneActivation = true;
    }
}