using UnityEngine;

public class DamageDummy : MonoBehaviour
{
    public GameObject damagePopupPrefab;

    public void TakeDamage(int damage)
    {
        ShowDamagePopup(damage);
    }

    void ShowDamagePopup(int damage)
    {
        Vector2 randomOffset = Random.insideUnitCircle * 1f; 
        Vector3 popupPosition = transform.position + (Vector3)randomOffset;

        GameObject popup = Instantiate(damagePopupPrefab, popupPosition, Quaternion.identity);
        popup.GetComponent<DamagePopup>().Setup(damage);
    }

    // test bằng chuột
    private void OnMouseDown()
    {
        int randomDamage = Random.Range(10, 100);
        TakeDamage(randomDamage);
    }
}
