using UnityEngine;

public class Attack2StateMachineBehaviour : StateMachineBehaviour
{
    private FantasyWarriorController bossController;

    public float teleportHeight = 3f; // Chiều cao teleport
    public int bulletCount = 5; // Số lượng đạn trong Attack 3

    // Gọi khi trạng thái bắt đầu
    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        // Lấy đối tượng FantasyWarriorController từ Animator
        bossController = animator.GetComponent<FantasyWarriorController>();

        if (bossController == null)
        {
            Debug.LogError("Không tìm thấy FantasyWarriorController trên đối tượng!");
            return;
        }


        // Logic khi bắt đầu Attack 2
        Debug.Log("[💥] Boss bắt đầu Attack 2");

        // Teleport lên trên và bắn đạn xuống dưới
        Vector3 teleportPos = bossController.transform.position + new Vector3(0f, teleportHeight, 0f);
        bossController.transform.position = teleportPos;

        // Cập nhật shootPoint để bắn đúng vị trí
        bossController.shootPoint.position = new Vector3(bossController.shootPoint.position.x, bossController.shootPoint.position.y + teleportHeight, bossController.shootPoint.position.z);

        // Gọi hàm spawn đạn từ Object Pool
        bossController.SpawnAttackEffect(bulletCount);
    }

    // Gọi khi trạng thái kết thúc
    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        // Logic khi kết thúc Attack 2 (reset trạng thái nếu cần)
        Debug.Log("[💥] Boss kết thúc Attack 2");

        // Khôi phục lại vị trí shootPoint về ban đầu
        if (bossController != null)
        {
        }
    }
}
