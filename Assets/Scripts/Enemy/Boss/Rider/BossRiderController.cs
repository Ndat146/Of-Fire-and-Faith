// File: BossRiderController.cs
using UnityEngine;

public class BossRiderController : BossController
{
    [Header("Skill Rider")]
    [SerializeField] private SkillData[] riderSkills;

    [Header("Thiết lập bắn")]
    public GameObject bulletPrefab;
    public Transform shootPoint;

    [Header("Tấn công")]
    [SerializeField] private float attackInterval = 5f;
    private float attackTimer = 0f;
    private int attackIndex = 0;

    [Header("Ngưỡng xuống ngựa")]
    [SerializeField, Range(0f, 1f)] private float dismountHealthThreshold = 0.5f;
    private bool hasDismounted = false;

    protected override void Awake()
    {
        base.Awake();
    }
    protected override void Start()
    {
        base.Start();


        if (riderSkills == null || riderSkills.Length == 0)
        {
            Debug.LogError("❌ RiderSkills chưa được gán!");
        }
        InitializeFromData();
    }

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
    public override void InitializeFromData()
    {
        base.InitializeFromData(); // Gọi nếu có stats ở trên


        if (riderSkills == null || riderSkills.Length == 0)
        {
            Debug.LogWarning("⚠️ Rider chưa có kỹ năng nào trong MonsterData!", this);
        }
    }

    protected override void HandleDeath()
    {
        // Gọi xử lý gốc (đánh dấu chết, disable collider, animator, rigidbody,...)
        base.HandleDeath();

        // Nếu chưa từng xuống ngựa, thì gọi xuống ngựa
        if (!hasDismounted)
        {
            Debug.Log("<color=red>[BossRider]</color> Boss chết — buộc xuống ngựa!");

            anim.SetBool("isDismounting", true); // Trigger animation dismount
            hasDismounted = true;
        }
    }


}
