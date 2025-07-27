using UnityEngine;
using TMPro;

public class DamagePopup : MonoBehaviour
{
    public float moveUpSpeed = 1f;         
    public float disappearTime = 1f;       
    public Vector3 initialScale = new Vector3(0.1f, 0.1f, 1f); 

    public float minFontSize = 1f;        
    public float maxFontSize = 10f;        

    private TextMeshPro textMesh;
    private Color textColor;
    private float timer;

    public void Setup(int damageAmount)
    {
        textMesh = GetComponent<TextMeshPro>();
        textMesh.text = damageAmount.ToString();
        textColor = textMesh.color;
        transform.localScale = initialScale;

        float fontSize = Mathf.Lerp(minFontSize, maxFontSize, Mathf.InverseLerp(10, 100, damageAmount));
        textMesh.fontSize = fontSize; 
    }

    void Update()
    {
        transform.position += new Vector3(0, moveUpSpeed * Time.deltaTime, 0);

        float scaleFactor = Mathf.Lerp(0.1f, 1f, timer / disappearTime);
        transform.localScale = new Vector3(scaleFactor, scaleFactor, 1f);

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
