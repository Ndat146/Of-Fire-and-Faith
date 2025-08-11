// File: BossController.cs
using UnityEngine;

public class BossController : CombatController
{
    [Header("Thiết lập bắn")]
    public GameObject bulletPrefab;
    public Transform shootPoint;

    [Header("Dữ liệu Boss")]
    public MonsterData monsterData;
    protected SkillData[] skills;

    protected Transform player;

    // -------------------- Unity Lifecycle -------------------- //
    protected override void Awake()
    {
        base.Awake();
    }

    protected override void Start()
    {
        base.Start();

        if (monsterData != null)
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
    }

    protected virtual void Update()
    {
        if (IsDead || player == null) return;

        FacePlayer();
    }

    protected virtual void FacePlayer()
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
        if (hurtbox.healthSystem.gameObject.CompareTag("Player"))
        {
            base.OnHitboxCollision(hurtbox);
        }
    }

    public virtual void InitializeFromData()
    {
        this.stats = monsterData.characterData;

        if (stats != null)
        {
            healthSystem.Initialize(stats.maxHealth);
        }
        else
        {
            Debug.LogWarning("⚠️ Không có CharacterStats trong MonsterData!");
        }
    }
}
