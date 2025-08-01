// AchievementUI.cs
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using DG.Tweening; // <<< DOTWEEN: Thêm thư viện DoTween
using System.Collections;

public class AchievementUI : MonoBehaviour
{
    public GameObject achievementRowPrefab;
    public Transform contentContainer;
    public Color unlockedColor = Color.white;
    public Color lockedColor = new Color(0.5f, 0.5f, 0.5f, 0.8f);

    [Header("Animation Settings")]
    public float rowFadeInDuration = 0.5f;
    public float rowScaleInDuration = 0.5f;
    public float delayBetweenRows = 0.05f;

    void Start()
    {
        DrawAchievements();
    }

    private void OnEnable()
    {
        // Chạy lại DrawAchievements khi bật lại panel
        DrawAchievements();
    }

    public void DrawAchievements()
    {
        if (contentContainer == null || achievementRowPrefab == null || AchievementManager.Singleton == null)
        {
            Debug.LogWarning("AchievementUI is not fully set up. Aborting draw.");
            return;
        }

        // Dừng coroutine cũ nếu có để tránh chạy chồng chéo
        StopAllCoroutines();

        foreach (Transform child in contentContainer)
        {
            Destroy(child.gameObject);
        }

        List<Achievement> achievements = AchievementManager.Singleton.achievements;

        // <<< DOTWEEN: Sử dụng Coroutine để tạo hiệu ứng tuần tự
        StartCoroutine(AnimateDrawAchievements(achievements));
    }

    private IEnumerator AnimateDrawAchievements(List<Achievement> achievements)
    {
        for (int i = 0; i < achievements.Count; i++)
        {
            Achievement ach = achievements[i];
            if (ach == null) continue;

            GameObject newRow = Instantiate(achievementRowPrefab, contentContainer);

            // Lấy các component
            Image icon = newRow.transform.Find("Icon").GetComponent<Image>();
            TextMeshProUGUI titleText = newRow.transform.Find("TextContainer/TitleText").GetComponent<TextMeshProUGUI>();
            TextMeshProUGUI descriptionText = newRow.transform.Find("TextContainer/DescriptionText").GetComponent<TextMeshProUGUI>();
            CanvasGroup rowCanvasGroup = newRow.GetComponent<CanvasGroup>();
            if (rowCanvasGroup == null) rowCanvasGroup = newRow.AddComponent<CanvasGroup>(); // Tự thêm nếu thiếu

            // Điền thông tin
            titleText.text = ach.title;
            descriptionText.text = ach.description;

            if (ach.isUnlocked)
            {
                if (ach.unlockedIcon != null) icon.sprite = ach.unlockedIcon;
                icon.color = unlockedColor;
                titleText.color = unlockedColor;
                descriptionText.color = unlockedColor;
            }
            else
            {
                if (ach.lockedIcon != null) icon.sprite = ach.lockedIcon;
                icon.color = lockedColor;
                titleText.text = "Thành tựu bí ẩn";
                titleText.color = lockedColor;
                descriptionText.color = lockedColor;
            }

            // <<< DOTWEEN: Hiệu ứng cho từng dòng
            // Thiết lập trạng thái ban đầu
            rowCanvasGroup.alpha = 0;
            newRow.transform.localScale = Vector3.one * 0.8f;

            // Chạy animation
            rowCanvasGroup.DOFade(1, rowFadeInDuration);
            newRow.transform.DOScale(1, rowScaleInDuration).SetEase(Ease.OutBack);

            // Đợi một chút trước khi hiện dòng tiếp theo
            yield return new WaitForSeconds(delayBetweenRows);
        }
    }
}