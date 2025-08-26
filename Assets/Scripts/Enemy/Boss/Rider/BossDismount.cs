using UnityEditor.EditorTools;
using UnityEngine;

public class BossDismount : StateMachineBehaviour
{
    public GameObject bossPrefab;
    public GameObject horsePrefab;

    private bool hasSpawned = false;

    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (hasSpawned) return;

        hasSpawned = true;

        Transform riderTransform = animator.transform;
        Vector3 spawnPos = riderTransform.position;

        // 1. Spawn Boss mới
        GameObject boss = GameObject.Instantiate(bossPrefab, spawnPos, Quaternion.identity);

        var bossController = boss.GetComponent<BossController>();
        if (bossController != null)
        {
            var roomManager = GameObject.FindFirstObjectByType<RoomManager>();
            bossController.SetRoomManager(roomManager);

            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                bossController.Setup(playerObj.transform);
            }

            roomManager?.RegisterMonster(boss); // 🔥 Rất quan trọng
        }
        else
        {
            Debug.LogWarning("❌ Boss phase 2 không có BossController!");
        }
      
        // ❌ Ngay lập tức disable hành động của boss mới
        var phase2Ctrl = boss.GetComponent<BossWalkerController>();
        if (phase2Ctrl != null)
        {
            phase2Ctrl.enabled = false;
            phase2Ctrl.StartCoroutine(EnableAfterDelay(phase2Ctrl, 1f));
        }

        // 2. Spawn ngựa
        GameObject horse = GameObject.Instantiate(horsePrefab, spawnPos, Quaternion.identity);
        horse.layer = LayerMask.NameToLayer("Enemy");
        Destroy(horse, 5f);

        // 3. Ngựa chạy
        HorseProjectile horseScript = horse.GetComponent<HorseProjectile>();
        if (horseScript != null)
        {
            // Ngựa chạy thẳng sang phải (hoặc trái tuỳ hướng bạn chọn)
            horseScript.Launch(Vector2.right, null); // null vì chưa cần gây sát thương
        }

        var Manager = GameObject.FindFirstObjectByType<RoomManager>();
        // 4. Ẩn Rider
        Manager?.UnregisterMonster(riderTransform.gameObject); // 👈 Xoá Rider khỏi danh sách
        riderTransform.gameObject.SetActive(false); 

        Debug.Log("✅ Boss và ngựa đã được spawn, chờ chuyển phase...");
    }

    // Coroutine để delay
    private System.Collections.IEnumerator EnableAfterDelay(MonoBehaviour script, float delay)
    {
        yield return new WaitForSeconds(delay);
        script.enabled = true;
    }
}
