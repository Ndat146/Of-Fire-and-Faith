// using UnityEngine;
//
// public class HitboxController : MonoBehaviour
// {
//     private CharacterStats attackerStats;
//     private AttackData attackData;
//     private bool hasBeenSetup = false;
//     private string ownerName = "CHƯA XÁC ĐỊNH"; // Tên chủ nhân
//
//     void Awake()
//     {
//         // Log này chỉ chạy 1 lần khi đối tượng được tạo ra
//         Debug.Log($"[Awake] Hitbox '{gameObject.name}' đã được tạo, trạng thái ban đầu: INACTIVE.");
//     }
//
//     // ✨ "CAMERA GIẤU KÍN" CỦA CHÚNG TA ✨
//     // Hàm này được gọi ngay khi GameObject này được SetActive(true)
//     void OnEnable()
//     {
//         Debug.Log($"<color=orange>[OnEnable] Hitbox '{gameObject.name}' của '{ownerName}' VỪA ĐƯỢC BẬT LÊN.</color> Trạng thái Setup lúc này: {hasBeenSetup}");
//         
//         if (!hasBeenSetup)
//         {
//             Debug.LogWarning($"[OnEnable] CẢNH BÁO: Hitbox '{gameObject.name}' được BẬT nhưng chưa hề được gọi hàm Setup()!");
//         }
//     }
//
//     public void Setup(CharacterStats stats, AttackData data)
//     {
//         if (stats == null || data == null)
//         {
//             Debug.LogError($"Hàm Setup() được gọi nhưng dữ liệu bị null!");
//             return;
//         }
//
//         this.attackerStats = stats;
//         this.attackData = data;
//         this.ownerName = stats.gameObject.name; // Lưu lại tên chủ nhân
//         this.hasBeenSetup = true;
//
//         Debug.Log($"<color=green>[Setup] Hitbox của '{ownerName}' đã được Setup() thành công.</color>");
//     }
//
//     private void OnTriggerEnter2D(Collider2D other)
//     {
//         // In ra log va chạm
//         Debug.Log($"[OnTriggerEnter2D] Hitbox '{gameObject.name}' của '{ownerName}' va chạm với '{other.name}'. Trạng thái Setup: {hasBeenSetup}");
//
//         if (!hasBeenSetup)
//         {
//             Debug.LogError($"[OnTriggerEnter2D] LỖI VA CHẠM KHI CHƯA SETUP! ", this.gameObject);
//             Debug.Break(); // Dừng game để kiểm tra
//             return;
//         }
//
//         // Logic gây sát thương không đổi
//         if (other.transform.root.gameObject == attackerStats.gameObject) return;
//         
//         IDamageable damageableObject = other.GetComponentInParent<IDamageable>();
//         if (damageableObject != null)
//         {
//             float calculatedDamage = attackerStats.baseAttackDamage * attackData.damageMultiplier;
//             int finalDamage = Mathf.RoundToInt(calculatedDamage);
//             damageableObject.TakeDamage(finalDamage);
//             gameObject.SetActive(false);
//         }
//     }
// }