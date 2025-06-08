using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    private Animator anim;
    private PlayerMovement movement; 

    [Header("Combat Settings")]
    private bool canAirAttack = true; 
    
    void Awake()
    {
        anim = GetComponent<Animator>();
        movement = GetComponent<PlayerMovement>();
    }

    void Update()
    {
        // Tấn công nhẹ (Chuột trái)
        if (Input.GetMouseButtonDown(0))
        {
            LightAttack();
        }

        // Tấn công nặng (Chuột phải)
        if (Input.GetMouseButtonDown(1))
        {
            HeavyAttack();
        }
    }

    private void LightAttack()
    {
        // Dưới đất hay trên không, chỉ cần gửi trigger
        // Animator sẽ tự quyết định chạy animation nào dựa trên điều kiện IsGrounded
        if (movement.isGrounded || canAirAttack)
        {
            anim.SetTrigger("LightAttack");
            if (!movement.isGrounded)
            {
                canAirAttack = false; // Đánh trên không xong thì không cho đánh nữa
            }
        }
    }

    private void HeavyAttack()
    {
        if (movement.isGrounded || canAirAttack)
        {
            anim.SetTrigger("HeavyAttack");
            if (!movement.isGrounded)
            {
                canAirAttack = false;
            }
        }
    }

    // Hàm này được gọi từ PlayerMovement khi chạm đất
    public void ResetAirAttack()
    {
        canAirAttack = true;
    }
}