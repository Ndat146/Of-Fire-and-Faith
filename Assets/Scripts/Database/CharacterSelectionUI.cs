using UnityEngine;
using UnityEngine.UI;

public class CharacterSelectionUI : MonoBehaviour
{
    [Header("UI Prefab & Container")]
    [Tooltip("Kéo Prefab của nút chọn nhân vật vào đây")]
    public GameObject characterButtonPrefab;
    [Tooltip("Kéo GameObject chứa các nút sẽ được tạo ra vào đây")]
    public Transform buttonContainer;

    [Header("Navigation")]
    [Tooltip("Kéo GameObject CharacterHub_Panel vào đây")]
    public GameObject characterHubPanel;

    // Đăng ký lắng nghe sự kiện khi được tạo ra
    private void Awake()
    {
        FirebaseDataManager.OnDataLoaded += PopulateSelection;
    }

    // Hủy đăng ký để tránh lỗi rò rỉ bộ nhớ
    private void OnDestroy()
    {
        FirebaseDataManager.OnDataLoaded -= PopulateSelection;
    }

    // Được gọi khi panel này được kích hoạt
    private void OnEnable()
    {
        // Xóa các nút cũ đi để chuẩn bị cho lần hiển thị mới
        if (buttonContainer != null)
        {
            foreach (Transform child in buttonContainer)
            {
                Destroy(child.gameObject);
            }
        }
        
        // Nếu dữ liệu đã có sẵn từ trước, hãy vẽ UI ngay lập tức
        // Điều này xử lý trường hợp người chơi quay lại màn hình này
        if (FirebaseDataManager.IsDataLoaded)
        {
            PopulateSelection();
        }
    }

    /// <summary>
    /// Hàm này tạo ra các nút chọn nhân vật dựa trên dữ liệu từ CharacterManager.
    /// Nó được gọi bởi sự kiện OnDataLoaded hoặc trong OnEnable.
    /// </summary>
    private void PopulateSelection()
    {
        if (buttonContainer == null)
        {
            Debug.LogError("Button Container chưa được gán trong Inspector!", this);
            return;
        }

        if (characterButtonPrefab == null)
        {
            Debug.LogError("Character Button Prefab chưa được gán trong Inspector!", this);
            return;
        }
        
        // Xóa lại một lần nữa để chắc chắn container trống
        foreach (Transform child in buttonContainer)
        {
            Destroy(child.gameObject);
        }

        // Lặp qua tất cả các nhân vật được định nghĩa trong CharacterManager
        foreach (var charInfo in CharacterManager.Instance.AllCharacters)
        {
            GameObject buttonGO = Instantiate(characterButtonPrefab, buttonContainer);
            CharacterButtonUI buttonUI = buttonGO.GetComponent<CharacterButtonUI>();
            
            // Giao nhiệm vụ setup cho chính script của nút đó
            if (buttonUI != null)
            {
                buttonUI.Setup(charInfo, characterHubPanel);
            }
        }
    }
}