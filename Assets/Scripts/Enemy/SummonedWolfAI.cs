using UnityEngine;
using System.Collections;

public class SummonedWolfAI : EnemyBase
{
    private enum WolfState { Idle, Attacking, Recovering, Dead }
    private WolfState wolfcurrentState;

    [Header("Wolf AI Settings")]
    [Tooltip("Thời gian Sói đứng yên sau khi được triệu hồi trước khi tấn công")]
    [SerializeField] private float initialIdleTime = 0.5f;

    [Tooltip("Thời gian Sói đứng yên sau khi tấn công xong trước khi chết")]
    [SerializeField] private float recoveryTime = 1.0f;

    [Tooltip("Lực của cú lao tấn công. Hãy điều chỉnh giá trị này cho phù hợp với animation.")]
    [SerializeField] private float leapForce = 20f;

    private float stateTimer; // Một bộ đếm thời gian đa năng

    // Ghi đè Start để khởi tạo state machine
    protected override void Start()
    {
        // Không gọi base.Start() để tránh các logic không cần thiết
        // DisableAllHitboxes();
        
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj == null)
        {
            Destroy(gameObject);
            return;
        }
        player = playerObj.transform;
        
        // Khởi đầu với trạng thái Idle
        wolfcurrentState = WolfState.Idle;
        stateTimer = initialIdleTime;
    }

    // Update sẽ là bộ não của Sói
    protected override void Update()
    {

        if (player == null || IsDead) return;

        // Xử lý logic theo từng state
        switch (wolfcurrentState)
        {
            case WolfState.Idle:
                // Đếm ngược thời gian chờ
                stateTimer -= Time.deltaTime;
                if (stateTimer <= 0)
                {
                    Debug.Log("<color=orange>TIMER ENDED! Trying to start attack...</color>");
                    StartLeapAttack();
                }
                break;

            case WolfState.Attacking:
                // Không làm gì ở đây, chúng ta chờ Animation Event
                break;

            case WolfState.Recovering:
                stateTimer -= Time.deltaTime;
                if (stateTimer <= 0)
                {
                    // ✨ THAY ĐỔI QUAN TRỌNG: Gọi thẳng HandleDeath()
                    // HandleDeath() đã có sẵn logic bật cờ IsDead và chạy animation
                    HandleDeath(); 
                    // Đánh dấu để không gọi lại
                    wolfcurrentState  = WolfState.Dead; 
                }
                break;
        }
    }

    private void StartLeapAttack()
    {
        wolfcurrentState = WolfState.Attacking;

        // 1. Quay mặt về phía người chơi
        FaceDirection(player.position.x - transform.position.x);

        // 2. ♻️ SỬA LẠI DÒNG NÀY ♻️
        // Thay vì gọi Trigger trực tiếp, hãy gọi hàm ExecuteSkill
        // Nó sẽ tự động làm cả hai việc: set currentSkill VÀ trigger animation
        if (skills != null && skills.Length > 0)
        {
            ExecuteSkill(skills[0]);
        }
    
        // Logic vật lý vẫn sẽ được gọi từ Animation Event như cũ
    }
    public void AnimationEvent_ApplyLeapForce()
    {
        // Vector2 directionToPlayer = (player.position - transform.position).normalized;
        Vector2 leapDirection = transform.right * Mathf.Sign(transform.localScale.x);
        rb.AddForce(leapDirection * leapForce, ForceMode2D.Impulse);
    }
    // Hàm này sẽ được gọi bằng Animation Event ở cuối animation tấn công
    public void AnimationEvent_FinishAttack()
    {
        // Dừng Sói lại sau cú lao
        rb.linearVelocity = Vector2.zero;
        // Chuyển sang trạng thái hồi phục
        wolfcurrentState = WolfState.Recovering;
        stateTimer = recoveryTime;
    }
}