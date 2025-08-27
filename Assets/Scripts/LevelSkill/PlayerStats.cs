// using UnityEngine;
//
// public class PlayerStats : MonoBehaviour
// {
//     public float moveSpeed = 5f;
//     public float maxHealth = 100f;
//     public float currentHealth = 100f;
//     public float damage = 10f;
//
//     public float skill1Cooldown = 5f;
//     public float skill1CooldownTimer = 0f;
//
//     void Update()
//     {
//         // Giả sử skill1CooldownTimer đang giảm theo thời gian
//         if (skill1CooldownTimer > 0)
//             skill1CooldownTimer -= Time.deltaTime;
//     }
//
//     public void ResetCooldowns()
//     {
//         skill1CooldownTimer = 0f;
//         // Nếu có nhiều kỹ năng, reset tất cả cooldown tại đây
//         Debug.Log("Hồi chiêu hoàn tất!");
//     }
// }
