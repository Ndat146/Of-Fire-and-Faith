// LoadingScreenController.cs
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using DG.Tweening; // <<< DOTWEEN: Thêm thư viện DoTween

public class LoadingScreenController : MonoBehaviour
{
    [Header("UI Elements")]
    public Slider progressBar;
    public TextMeshProUGUI progressText;

    [Header("Settings")]
    public float minimumLoadTime = 2.5f;

    private float _targetProgress; // <<< DOTWEEN: Biến lưu giá trị mục tiêu

    void Start()
    {
        // Gán giá trị ban đầu cho UI
        if (progressBar != null)
        {
            progressBar.value = 0;
            // <<< DOTWEEN: Dùng DOTween để cập nhật Text khi Slider thay đổi
            progressBar.onValueChanged.AddListener((value) => {
                if (progressText != null) progressText.text = (value * 100f).ToString("F0") + "%";
            });
        }
        if (progressText != null)
        {
            progressText.text = "0%";
        }

        string sceneToLoad = PlayerPrefs.GetString("SceneToLoad", "MainMenuScene");
        StartCoroutine(LoadSceneAsynchronously(sceneToLoad));
    }

    private IEnumerator LoadSceneAsynchronously(string sceneName)
    {
        float startTime = Time.time;
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
        operation.allowSceneActivation = false;

        // Dừng mọi tween cũ của slider
        progressBar.DOKill();

        // Vòng lặp để cập nhật tiến trình
        while (operation.progress < 0.9f)
        {
            // Cập nhật giá trị mục tiêu
            _targetProgress = Mathf.Clamp01(operation.progress / 0.9f);
            // <<< DOTWEEN: Chạy animation cho slider đến giá trị mục tiêu
            progressBar.DOValue(_targetProgress, 0.5f);

            yield return null;
        }

        // Đảm bảo slider đạt gần 100% trước khi chờ
        progressBar.DOValue(1f, 0.5f);
        _targetProgress = 1f;

        float elapsedTime = Time.time - startTime;
        if (elapsedTime < minimumLoadTime)
        {
            yield return new WaitForSeconds(minimumLoadTime - elapsedTime);
        }

        // Cho phép scene mới được kích hoạt
        operation.allowSceneActivation = true;
    }
}