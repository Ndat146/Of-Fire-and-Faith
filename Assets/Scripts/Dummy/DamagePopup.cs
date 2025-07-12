using UnityEngine;
using TMPro;

public class DamagePopup : MonoBehaviour
{
    public float moveUpSpeed = 1f;
    public float disappearTime = 1f;

    private TextMeshPro textMesh;
    private Color textColor;
    private float timer;

    public void Setup(int damageAmount)
    {
        textMesh = GetComponent<TextMeshPro>();
        textMesh.text = damageAmount.ToString();
        textColor = textMesh.color;
    }

    void Update()
    {
        transform.position += new Vector3(0, moveUpSpeed * Time.deltaTime, 0);
        timer += Time.deltaTime;

        if (timer > disappearTime)
        {
            textColor.a -= 2f * Time.deltaTime;
            textMesh.color = textColor;

            if (textColor.a <= 0)
                Destroy(gameObject);
        }
    }
}
