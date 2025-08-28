using UnityEngine;
using TMPro;

public enum PopupType { Damage, Heal, Exp }

public class Popup : MonoBehaviour, IPoolable
{
    [Header("Animation Settings")]
    public float flyDistance = 0.5f;
    public float flyUpSpeed = 1.5f;
    public float moveDuration = 0.3f;
    public float disappearTime = 1f;
    public Vector3 initialScale = new Vector3(0.05f, 0.05f, 1f);
    public float minFontSize = 1f;
    public float maxFontSize = 3f;

    private TextMeshPro textMesh;
    private Color textColor;
    private float timer;
    private bool isActive;

    private Vector3 startPos;
    private Vector3 targetOffset;

    // ------------------- CREATE -------------------
    public static void Create(int amount, Vector3 worldPosition, Transform targetTransform, PopupType popupType)
    {
        string poolTag = popupType switch
        {
            PopupType.Heal => "HealPopup",
            PopupType.Exp => "ExpPopup",
            _ => "DamagePopup"
        };

        float heightOffset = 0f;
        Collider col = targetTransform.GetComponent<Collider>();
        if (col != null)
        {
            heightOffset = col.bounds.size.y;
        }

        Vector3 spawnPos = worldPosition + new Vector3(0, heightOffset, 0);
        GameObject popupObj = ObjectPool.Instance.SpawnFromPool(poolTag, spawnPos, Quaternion.identity);
        if (popupObj == null) return;

        Popup popup = popupObj.GetComponent<Popup>();
        if (popup != null)
        {
            Color color = Color.white;

            switch (popupType)
            {
                case PopupType.Damage:
                    color = targetTransform.CompareTag("Player") ? Color.red : Color.yellow;
                    break;
                case PopupType.Heal:
                    color = new Color(0.4f, 1f, 0.6f);
                    break;
                case PopupType.Exp:
                    color = Color.green;
                    break;
            }


            popup.Setup(amount, color, popupType);
        }
    }

    // ------------------- SETUP -------------------
    public void Setup(int amount, Color color, PopupType type)
    {
        if (textMesh == null)
            textMesh = GetComponent<TextMeshPro>();

        textMesh.text = type == PopupType.Exp ? $"EXP +{amount}" : amount.ToString();
        textMesh.fontStyle = type == PopupType.Exp ? FontStyles.Bold : FontStyles.Normal;
        textColor = color;
        textColor.a = 1f;
        textMesh.color = textColor;

        transform.localScale = initialScale;

        int clampedValue = Mathf.Clamp(amount, 10, 150);
        float fontSize = Mathf.Lerp(minFontSize, maxFontSize, Mathf.InverseLerp(10, 100, clampedValue));
        textMesh.fontSize = fontSize;

        timer = 0f;
        isActive = true;

        startPos = transform.position;

        if (type == PopupType.Damage)
        {
            // Damage bay nhẹ lệch trái/phải
            float xDir = Random.value < 0.5f ? -1f : 1f;
            float xOffset = xDir * Random.Range(0.1f, 0.25f);
            float yOffset = Random.Range(0.8f, 1.2f);
            targetOffset = new Vector3(xOffset, yOffset, 0f);
        }
        else if (type == PopupType.Heal)
        {
            // Heal bay thẳng lên
            float yOffset = Random.Range(1.0f, 1.4f);
            targetOffset = new Vector3(0f, yOffset, 0f);
        }
        else if (type == PopupType.Exp)
        {
            // Bay thẳng nhẹ lên
            float yOffset = Random.Range(0.5f, 0.8f);
            targetOffset = new Vector3(0f, yOffset, 0f);
        }

    }

    // ------------------- POOL -------------------
    public void OnSpawn()
    {
        isActive = true;
        timer = 0f;

        if (textMesh == null)
            textMesh = GetComponent<TextMeshPro>();
    }

    // ------------------- UPDATE -------------------
    void Update()
    {
        if (!isActive) return;

        timer += Time.deltaTime;

        if (timer < moveDuration)
        {
            float t = timer / moveDuration;
            transform.position = startPos + Vector3.Lerp(Vector3.zero, targetOffset, t);
        }
        else
        {
            transform.position = startPos + targetOffset;
        }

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
