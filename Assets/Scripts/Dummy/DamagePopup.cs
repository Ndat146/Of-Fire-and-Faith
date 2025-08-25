using UnityEngine;
using TMPro;

public class DamagePopup : MonoBehaviour, IPoolable
{
    [Header("Animation Settings")]
    public float flyDistance = 0.5f;          // khoảng bay lệch
    public float flyUpSpeed = 1.5f;           // tốc độ bay lên
    public float moveDuration = 0.3f;         // thời gian chuyển động
    public float disappearTime = 1f;          // tổng thời gian sống
    public Vector3 initialScale = new Vector3(0.05f, 0.05f, 1f);
    public float minFontSize = 1f;
    public float maxFontSize = 3f;

    private TextMeshPro textMesh;
    private Color textColor;
    private float timer;
    private bool isActive;

    private Vector3 startPos;
    private Vector3 targetOffset;
    private Vector3 velocity;

    public static void Create(int damageAmount, Vector3 worldPosition, Transform targetTransform)
    {
        // Spawn ở đúng tâm đối tượng (có thể thêm offset Y)
        float heightOffset = 0f;
        Collider col = targetTransform.GetComponent<Collider>();
        if (col != null)
        {
            heightOffset = col.bounds.size.y;
        }

        Vector3 spawnPos = worldPosition + new Vector3(0, heightOffset, 0);

        GameObject popupObj = ObjectPool.Instance.SpawnFromPool("DamagePopup", spawnPos, Quaternion.identity);
        if (popupObj == null) return;

        DamagePopup popup = popupObj.GetComponent<DamagePopup>();
        if (popup != null)
        {
            Color color = Color.white;

            if (targetTransform.CompareTag("Player"))
                color = Color.red;
            else if (targetTransform.CompareTag("Enemy"))
                color = Color.yellow;

            popup.Setup(damageAmount, color);
        }
    }

    public void Setup(int damageAmount, Color color)
    {
        if (textMesh == null)
            textMesh = GetComponent<TextMeshPro>();

        textMesh.text = damageAmount.ToString();
        textColor = color;
        textColor.a = 1f;
        textMesh.color = textColor;

        transform.localScale = initialScale;

        int clampedDamage = Mathf.Clamp(damageAmount, 10, 150);
        float fontSize = Mathf.Lerp(minFontSize, maxFontSize, Mathf.InverseLerp(10, 100, clampedDamage));
        textMesh.fontSize = fontSize;

        timer = 0f;
        isActive = true;

        startPos = transform.position;

        // Random nhẹ sang trái hoặc phải
        float xDir = Random.value < 0.5f ? -1f : 1f;
        float xOffset = xDir * Random.Range(0.1f, 0.25f); // nhẹ thôi!
        float yOffset = Random.Range(0.8f, 1.2f);
        targetOffset = new Vector3(xOffset, yOffset, 0f);
    }

    public void OnSpawn()
    {
        isActive = true;
        timer = 0f;

        if (textMesh == null)
            textMesh = GetComponent<TextMeshPro>();
    }

    void Update()
    {
        if (!isActive) return;

        timer += Time.deltaTime;

        // Chuyển động từ startPos → startPos + targetOffset
        if (timer < moveDuration)
        {
            float t = timer / moveDuration;
            transform.position = startPos + Vector3.Lerp(Vector3.zero, targetOffset, t);
        }
        else
        {
            // Sau khi move xong, giữ nguyên vị trí
            transform.position = startPos + targetOffset;
        }

        // Fade out sau disappearTime
        if (timer > disappearTime)
        {
            textColor.a -= 2f * Time.deltaTime;
            textMesh.color = textColor;

            if (textColor.a <= 0f)
            {
                isActive = false;
                gameObject.SetActive(false);
            }
        }
    }

}
