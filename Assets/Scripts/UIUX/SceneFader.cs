
using UnityEngine;
using DG.Tweening;
using System;

public class SceneFader : MonoBehaviour
{
    public static SceneFader Instance { get; private set; }

    private CanvasGroup canvasGroup;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            canvasGroup = GetComponent<CanvasGroup>();
            canvasGroup.alpha = 0f;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public Tween FadeIn(float duration = 1f)
    {
        return canvasGroup.DOFade(0f, duration).SetEase(Ease.OutQuad);
    }
    public Tween FadeOut(float duration = 1f, Action onComplete = null)
    {
        return canvasGroup.DOFade(1f, duration)
                          .SetEase(Ease.InQuad)
                          .OnComplete(() => onComplete?.Invoke());
    }
}