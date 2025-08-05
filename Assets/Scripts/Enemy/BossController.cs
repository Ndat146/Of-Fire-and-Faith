// File: BossController.cs
using UnityEngine;

public class BossController : CombatController
{
    [Header("Thiết lập bắn")]
    public GameObject bulletPrefab;
    public Transform shootPoint;

    [Header("Kỹ năng Boss")]
    public MonsterData monsterData;
    [SerializeField] private SkillData[] skills;

    [Header("Cooldown kỹ năng")]
    public float attackInterval = 5f;
    private float attackTimer = 0f;
    private int attackIndex = 0; // 0 = Charge, 1 = Stomp


    private Transform player;

    // -------------------- Unity Lifecycle -------------------- //
    protected override void Awake()
    {
        base.Awake();

        
    }

    protected override void Start()
    {
        base.Start();

        if (skills != null)
        {
            InitializeFromData();
        }
        else
        {
            Debug.LogError("❌ Chưa gán MonsterData!", this);
        }

        player = GameObject.FindGameObjectWithTag("Player")?.transform;

        if (!player)
        {
            Debug.LogError("❌ Không tìm thấy Player trong scene!", this);
            this.enabled = false;
        }

        attackTimer = attackInterval;
    }

    void Update()
    {
        if (IsDead || player == null) return;

        FacePlayer(); // Giữ logic quay mặt theo Player

        attackTimer += Time.deltaTime;

        if (attackTimer >= attackInterval)
        {
            if (attackIndex == 0)
            {
                currentSkill = skills[0]; // Charge
                anim.SetTrigger("DoCharge");
            }
            else
            {
                currentSkill = skills[1]; // Stomp
                anim.SetTrigger("DoStomp");
            }

            attackIndex = (attackIndex + 1) % 2;
            attackTimer = 0f;
        }
    }

    // -------------------- Hành vi đặc biệt -------------------- //
    private void FacePlayer()
    {
        if (player == null) return;

        if (player.position.x > transform.position.x && transform.localScale.x < 0)
        {
            transform.localScale = new Vector3(-transform.localScale.x, transform.localScale.y, transform.localScale.z);
        }
        else if (player.position.x < transform.position.x && transform.localScale.x > 0)
        {
            transform.localScale = new Vector3(-transform.localScale.x, transform.localScale.y, transform.localScale.z);
        }
    }

    public override void OnHitboxCollision(Hurtbox hurtbox)
    {
        // Chỉ gây sát thương lên đối tượng có tag "Player"
        if (hurtbox.healthSystem.gameObject.CompareTag("Player"))
        {
            base.OnHitboxCollision(hurtbox); // Gọi logic tính sát thương của lớp cha
        }
    }
    public void InitializeFromData()
    {
        this.stats = monsterData.characterData; // ✨ Lấy core data từ monster data
        this.skills = monsterData.skills; // ✨ Lấy skills từ monster data

        healthSystem.Initialize(stats.maxHealth);
    }

     

   
}
