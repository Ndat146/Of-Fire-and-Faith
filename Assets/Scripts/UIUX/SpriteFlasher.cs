using UnityEngine;
using System.Collections;
using DG.Tweening;

public class SpriteFlasher : MonoBehaviour
{
    [Header("Flash Effect")]
    public Color flashColor = Color.white;
    public float flashDuration = 0.2f;
    public float flashIntensity = 0.8f;

    [Header("Arrow Effect")]
    public Sprite arrowSprite;
    public Color arrowColor = Color.yellow;
    public float startScale = 0.1f;
    public float endScale = 0.5f;
    public float moveUpDistance = 1f;
    public float duration = 0.8f;
    public Ease easeType = Ease.OutQuad;

    // <<< THÊM 2 BIẾN MỚI ĐỂ TÙY CHỈNH >>>
    [Tooltip("Vị trí mũi tên xuất hiện so với tâm của nhân vật")]
    public Vector3 spawnOffset = new Vector3(0, 0.5f, 0);

    [Tooltip("Độ trễ giữa 2 lần phóng mũi tên")]
    public float delayBetweenArrows = 0.2f;

    private SpriteRenderer spriteRenderer;
    private MaterialPropertyBlock propertyBlock;
    private Coroutine flashCoroutine;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        propertyBlock = new MaterialPropertyBlock();
    }

    // --- Logic cho hiệu ứng Lóe sáng (giữ nguyên) ---
    public void FlashOnce()
    {
        if (flashCoroutine != null) StopCoroutine(flashCoroutine);
        flashCoroutine = StartCoroutine(FlashOnceRoutine());
    }

    private IEnumerator FlashOnceRoutine()
    {
        propertyBlock.SetColor("_FlashColor", flashColor);
        propertyBlock.SetFloat("_FlashAmount", flashIntensity);
        spriteRenderer.SetPropertyBlock(propertyBlock);
        yield return new WaitForSeconds(flashDuration);
        propertyBlock.SetFloat("_FlashAmount", 0f);
        spriteRenderer.SetPropertyBlock(propertyBlock);
        flashCoroutine = null;
    }

    // --- <<< LOGIC MỚI CHO HIỆU ỨNG MŨI TÊN >>> ---

    // Hàm Play() bây giờ sẽ bắt đầu một chuỗi phóng 2 mũi tên
    public void Play()
    {
        StartCoroutine(PlayArrowsRoutine());
    }

    // Coroutine để điều khiển việc phóng 2 mũi tên nối tiếp nhau
    private IEnumerator PlayArrowsRoutine()
    {
        // Phóng mũi tên thứ nhất
        CreateAndAnimateSingleArrow();

        // Đợi một chút
        yield return new WaitForSeconds(delayBetweenArrows);

        // Phóng mũi tên thứ hai
        CreateAndAnimateSingleArrow();
    }

    // Hàm helper để tạo và thực hiện animation cho MỘT mũi tên
    private void CreateAndAnimateSingleArrow()
    {
        if (arrowSprite == null) return;

        GameObject arrowObject = new GameObject("LevelUpArrow");
        SpriteRenderer renderer = arrowObject.AddComponent<SpriteRenderer>();

        renderer.sprite = arrowSprite;
        renderer.color = arrowColor;

        // Sử dụng spawnOffset để tùy chỉnh vị trí xuất hiện
        arrowObject.transform.position = transform.position + spawnOffset;
        arrowObject.transform.localScale = Vector3.one * startScale;

        // Tạo chuỗi animation cho một mũi tên
        Sequence sequence = DOTween.Sequence();

        // Cùng lúc: Phóng to, Di chuyển lên, và Mờ dần đi
        sequence.Append(arrowObject.transform.DOScale(Vector3.one * endScale, duration).SetEase(easeType));
        sequence.Join(arrowObject.transform.DOMoveY(arrowObject.transform.position.y + moveUpDistance, duration).SetEase(easeType));
        sequence.Join(renderer.DOFade(0, duration).SetEase(easeType)); // <<< THÊM HIỆU ỨNG MỜ DẦN

        // Tự hủy sau khi animation hoàn thành
        sequence.AppendCallback(() => Destroy(arrowObject));
    }
}