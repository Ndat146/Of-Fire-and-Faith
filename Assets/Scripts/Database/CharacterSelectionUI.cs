// File: CharacterSelectionUI.cs
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class CharacterSelectionUI : MonoBehaviour
{
    public GameObject characterButtonPrefab; // Prefab của nút chọn nhân vật
    public Transform buttonContainer;      // Nơi chứa các nút
    public GameObject upgradePanel;   // Panel nâng cấp để bật lên
    [Header("Scene Navigation")]
    public string loadingSceneName = "LoadScene"; // Tên scene loading
    public string gameplaySceneName = "Player"; // Tên scene gameplay

    private void Awake()
    {
        FirebaseDataManager.OnDataLoaded += PopulateSelection;
    }

    // Luôn hủy đăng ký khi không cần nữa để tránh lỗi
    private void OnDestroy()
    {
        FirebaseDataManager.OnDataLoaded -= PopulateSelection;
    }

    // Start() vẫn hữu ích để xử lý trường hợp panel được kích hoạt
    // sau khi dữ liệu đã được tải xong từ trước
    private void Start()
    {
        // Xóa các nút cũ đi để chuẩn bị
        foreach (Transform child in buttonContainer)
        {
            Destroy(child.gameObject);
        }
        
        // Nếu dữ liệu đã có sẵn, vẽ luôn không cần chờ
        if (FirebaseDataManager.IsDataLoaded)
        {
            PopulateSelection();
        }
    }

    void PopulateSelection()
    {
        if (buttonContainer == null) return;

        foreach (Transform child in buttonContainer)
        {
            Destroy(child.gameObject);
        }

        foreach (var charInfo in CharacterManager.Instance.AllCharacters)
        {
            GameObject buttonGO = Instantiate(characterButtonPrefab, buttonContainer);
            
            // Lấy script của nút và gọi hàm Setup
            CharacterButtonUI buttonUI = buttonGO.GetComponent<CharacterButtonUI>();
            buttonUI.Setup(charInfo);
        }
    }
    public void ConfirmCharacterAndStartGame(string characterID)
    {
        // 1. Ghi nhận lựa chọn vào CharacterManager
        CharacterManager.Instance.SelectCharacter(characterID);

        // 2. Chuẩn bị thông tin để tải scene gameplay
        PlayerPrefs.SetString("SceneToLoad", gameplaySceneName);
        PlayerPrefs.SetInt("LoadSceneWaitForInput", 1); // Cần chờ nhấn nút để vào game
        PlayerPrefs.Save();

        // 3. Tải scene loading để bắt đầu quá trình chuyển cảnh
        // (Giả sử bạn có SceneFader để làm mờ màn hình)
        if (SceneFader.Instance != null)
        {
            SceneFader.Instance.FadeOut(0.5f, () => {
                SceneManager.LoadScene(loadingSceneName);
            });
        }
        else
        {
            SceneManager.LoadScene(loadingSceneName);
        }
    }
}