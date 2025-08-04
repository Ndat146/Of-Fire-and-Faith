// File: BossController.cs
using UnityEngine;

public class BossController : CombatController
{
    [Header("Thiết lập bắn")]
    public GameObject bulletPrefab;
    public Transform shootPoint;

    [Header("Ngựa và Hiệp sĩ")]
    public GameObject horseObject;
    public Animator knightAnimator;

    [Header("Kỹ năng Boss")]
    public MonsterData monsterData;

    [Header("Cooldown kỹ năng")]
    public float attackInterval = 5f;
    private float attackTimer = 0f;
    private int attackIndex = 0; // 0 = Charge, 1 = Stomp

    private bool hasDismounted = false;

    private Transform player;

    // -------------------- Unity Lifecycle -------------------- //
    protected override void Awake()
    {
        base.Awake();

        player = GameObject.FindGameObjectWithTag("Player")?.transform;

        if (!player)
        {
            Debug.LogError("❌ Không tìm thấy Player trong scene!", this);
            this.enabled = false;
        }
    }

    protected override void Start()
    {
        base.Start();

        if (monsterData != null)
        {
            //InitializeFromData();
        }
        else
        {
            Debug.LogError("❌ Chưa gán MonsterData!", this);
        }

        attackTimer = attackInterval;
    }

    void Update()
    {
        if (IsDead || player == null) return;

        FacePlayer();

        attackTimer += Time.deltaTime;

        if (attackTimer >= attackInterval)
        {
            if (attackIndex == 0)
                anim.SetTrigger("DoCharge");
            else
                anim.SetTrigger("DoStomp");

            attackIndex = (attackIndex + 1) % 2;
            attackTimer = 0f;
        }

        // TEST: Nhấn M để xuống ngựa
        if (!hasDismounted && Input.GetKeyDown(KeyCode.M))
        {
            DismountHorse();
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

    private void DismountHorse()
    {
        Debug.Log("🏇 Boss xuống ngựa!");
        hasDismounted = true;

        if (horseObject != null)
            horseObject.SetActive(false);

        anim.SetTrigger("Dismount");

        if (knightAnimator != null)
            knightAnimator.SetTrigger("Dismount");

        // Có thể thêm logic đổi hành vi sau khi xuống ngựa ở đây
    }

   
}
