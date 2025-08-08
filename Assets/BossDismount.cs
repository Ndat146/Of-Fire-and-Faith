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

        // 2. Spawn ngựa
        GameObject horse = GameObject.Instantiate(horsePrefab, spawnPos, Quaternion.identity);

        // 3. Ngựa chạy
        HorseRunner horseScript = horse.GetComponent<HorseRunner>();
        if (horseScript != null)
        {
            horseScript.RunAway(); // bạn định nghĩa hướng chạy trong script
        }

        // 4. Ẩn Rider
        riderTransform.gameObject.SetActive(false);

        Debug.Log("✅ Boss và ngựa đã được spawn từ OnStateEnter!");
    }
}
