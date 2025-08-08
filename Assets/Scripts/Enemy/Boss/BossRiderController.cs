// File: BossRiderController.cs
using UnityEngine;

public class BossRiderController : BossController
{
    [Header("Skill Rider")]
    [SerializeField] private SkillData[] riderSkills;

    [Header("Tấn công")]
    [SerializeField] private float attackInterval = 5f;
    private float attackTimer = 0f;
    private int attackIndex = 0;

    [Header("Ngưỡng xuống ngựa")]
    [SerializeField, Range(0f, 1f)] private float dismountHealthThreshold = 0.5f;
    private bool hasDismounted = false;

    protected override void Update()
    {
        base.Update();

        if (IsDead || player == null || hasDismounted) return;

        // Kiểm tra máu để chuyển sang phase dismount
        if (healthSystem.currentHealth <= healthSystem.GetMaxHealth() * dismountHealthThreshold)
        {
            Debug.Log("<color=orange>[BossRider]</color> Máu dưới ngưỡng, chuyển sang animation dismount");
            anim.SetBool("isDismounting", true); // Trigger animation
            hasDismounted = true;
            return;
        }

        // Logic tấn công
        attackTimer += Time.deltaTime;

        if (attackTimer >= attackInterval)
        {
            if (attackIndex == 0)
            {
                currentSkill = riderSkills[0]; // Charge
                anim.SetTrigger("DoCharge");
            }
            else
            {
                currentSkill = riderSkills[1]; // Stomp
                anim.SetTrigger("DoStomp");
            }

            attackIndex = (attackIndex + 1) % 2;
            attackTimer = 0f;
        }

    }
}
