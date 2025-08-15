// File: PlayerSpawner.cs
using UnityEngine;
using System.Collections;
using Unity.Cinemachine;

public class PlayerSpawner : MonoBehaviour
{
    [Header("Cấu hình Spawn")]
    [SerializeField]
    [Tooltip("Kéo Prefab của Player vào đây")]
    private GameObject playerPrefab;

    [SerializeField]
    [Tooltip("Vị trí Player sẽ được sinh ra. Có thể là một GameObject rỗng.")]
    private Transform spawnPoint;

    [SerializeField]
    [Tooltip("Player sẽ được thả từ độ cao này so với spawnPoint")]
    private float spawnHeightOffset = 10f;
    [Header("Camera")]
    [SerializeField] private CinemachineCamera virtualCamera;

    // Biến để lưu trữ đối tượng Player sau khi được tạo ra
    private GameObject currentPlayerInstance;

    // Sử dụng Awake để đảm bảo Player được sinh ra trước khi các script khác cần đến
    private void Awake()
    {
        if (playerPrefab == null || spawnPoint == null)
        {
            Debug.LogError("PlayerSpawner chưa được thiết lập Prefab hoặc Spawn Point!", this);
            return;
        }
        if (virtualCamera == null)
        {
            Debug.LogError("Chưa gán Cinemachine Virtual Camera cho PlayerSpawner!", this);
            return;
        }

        SpawnPlayer();
    }

    public void SpawnPlayer()
    {
        // Tính toán vị trí "trên trời"
        Vector3 spawnPosition = spawnPoint.position + new Vector3(0, spawnHeightOffset, 0);

        // Tạo ra một thực thể (instance) của Player từ Prefab
        currentPlayerInstance = Instantiate(playerPrefab, spawnPosition, Quaternion.identity);
        HealthSystem playerHealth = currentPlayerInstance.GetComponent<HealthSystem>();
        if (playerHealth != null && GameUIManager.Instance != null)
        {
            GameUIManager.Instance.RegisterPlayer(playerHealth);
        }
        // Lấy script của Player và báo cho nó biết rằng đây là chuỗi sự kiện spawn
        PlayerMovement playerMovement = currentPlayerInstance.GetComponent<PlayerMovement>();
        if (playerMovement != null)
        {
            playerMovement.InitiateSpawnSequence();
        }
        else
        {
            Debug.LogWarning("Không tìm thấy script PlayerMovement trên Prefab của Player.", currentPlayerInstance);
        }
        virtualCamera.Follow = currentPlayerInstance.transform;
    }

    // ✨ HÀM HỒI SINH (Dùng cho tương lai)
    public void RespawnPlayer(float delay)
    {
        // Hủy đối tượng Player cũ (nếu có)
        if (currentPlayerInstance != null)
        {
            Destroy(currentPlayerInstance);
        }
        // Gọi hàm Spawn lại sau một khoảng thời gian
        StartCoroutine(RespawnCoroutine(delay));
    }

    private IEnumerator RespawnCoroutine(float delay)
    {
        yield return new WaitForSeconds(delay);
        SpawnPlayer();
    }
}