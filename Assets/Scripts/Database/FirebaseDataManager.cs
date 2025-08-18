// File: FirebaseDataManager.cs
using UnityEngine;
using Firebase;
using Firebase.Auth;
using Firebase.Database;
using Firebase.Extensions;
using System.Threading.Tasks;
using System; // <<< Thêm dòng này để dùng Action


public class FirebaseDataManager : MonoBehaviour
{
    public static FirebaseDataManager Instance { get; private set; }
    public PlayerData LocalPlayerData { get; private set; }

    private DatabaseReference dbReference;
    private FirebaseAuth auth;
    private string userId;
    
    // "Lá cờ" báo hiệu dữ liệu đã sẵn sàng
    public static bool IsDataLoaded { get; private set; } = false;
    
    // "Cái loa" để thông báo khi dữ liệu được tải xong
    public static event Action OnDataLoaded;


    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Gọi hàm này ngay sau khi đăng nhập thành công
    public void Initialize()
    {
        auth = FirebaseAuth.DefaultInstance;
        userId = auth.CurrentUser.UserId;
        dbReference = FirebaseDatabase.DefaultInstance.RootReference;
        Debug.Log("FirebaseDataManager Initialized for user: " + userId);
    }

    public async Task<bool> LoadPlayerData()
    {
        IsDataLoaded = false;
        
        // Bọc toàn bộ logic trong try-catch để bắt lỗi
        try
        {
            Debug.Log("[FDM] Bắt đầu thực thi LoadPlayerData()...");

            if (string.IsNullOrEmpty(userId))
            {
                Debug.LogError("[FDM] LỖI: User ID rỗng. Dừng lại.");
                return false;
            }

            Debug.Log($"[FDM] Chuẩn bị lấy dữ liệu từ database cho user: {userId}");
            
            // Đây là bước quan trọng nhất, nơi có thể bị treo
            var dataSnapshot = await dbReference.Child("users").Child(userId).GetValueAsync();
            
            Debug.Log("[FDM] Đã thực thi xong lệnh GetValueAsync().");

            if (dataSnapshot != null && dataSnapshot.Exists)
            {
                Debug.Log("[FDM] Dữ liệu tồn tại trên server. Bắt đầu xử lý...");
                string json = dataSnapshot.GetRawJsonValue();
                LocalPlayerData = JsonUtility.FromJson<PlayerData>(json);
                Debug.Log("[FDM] Xử lý JSON thành công.");
            }
            else
            {
                Debug.Log("[FDM] Không tìm thấy dữ liệu. Tạo profile mới...");
                LocalPlayerData = new PlayerData();
                if (CharacterManager.Instance != null)
                {
                    foreach(var charInfo in CharacterManager.Instance.AllCharacters)
                    {
                        if (charInfo.IsDefaultCharacter)
                        {
                            LocalPlayerData.characters[charInfo.CharacterID] = new CharacterData();
                            Debug.Log($"[FDM] Đã thêm nhân vật mặc định: {charInfo.CharacterName}");
                        }
                    }
                }
                await SavePlayerData();
                Debug.Log("[FDM] Đã lưu profile mới lên server.");
            }

            IsDataLoaded = true;
            OnDataLoaded?.Invoke();
            Debug.Log("<color=green>[FDM] Hoàn tất LoadPlayerData và đã phát tín hiệu!</color>");
            return true;
        }
        catch (Exception ex)
        {
            // Nếu có bất kỳ lỗi nào xảy ra trong khối try, nó sẽ được bắt ở đây
            Debug.LogError($"<color=red>[FDM] ĐÃ XẢY RA LỖI NGHIÊM TRỌNG KHI TẢI DỮ LIỆU: {ex.Message}\n{ex.StackTrace}</color>");
            return false;
        }
    }

    public Task SavePlayerData()
    {
        if (string.IsNullOrEmpty(userId) || LocalPlayerData == null)
        {
            Debug.LogError("Cannot save data. User ID or LocalPlayerData is null.");
            return Task.CompletedTask;
        }
        
        string json = JsonUtility.ToJson(LocalPlayerData);
        return dbReference.Child("users").Child(userId).SetRawJsonValueAsync(json);
    }
}