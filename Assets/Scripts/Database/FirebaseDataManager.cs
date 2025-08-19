// File: FirebaseDataManager.cs
using UnityEngine;
using Firebase;
using Firebase.Auth;
using Firebase.Database;
using Firebase.Extensions;
using System.Threading.Tasks;
using System; // <<< Thêm dòng này để dùng Action
using Newtonsoft.Json; // <<< THÊM DÒNG NÀY



public class FirebaseDataManager : MonoBehaviour
{
    public static FirebaseDataManager Instance { get; private set; }
    public PlayerData LocalPlayerData { get; private set; }

    private DatabaseReference dbReference;
    private FirebaseAuth auth;
    private string userId;
    
    private bool isSaving = false;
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
                LocalPlayerData = JsonConvert.DeserializeObject<PlayerData>(json); 
                // LocalPlayerData = JsonUtility.FromJson<PlayerData>(json);
                Debug.Log("[FDM] Xử lý JSON thành công.");
                Debug.Log($"<color=lime>[FDM DEBUG] Dữ liệu nhân vật đã tải: {LocalPlayerData.characters.Count} nhân vật.</color>");
                foreach(var character in LocalPlayerData.characters)
                {
                    Debug.Log($"<color=lime>-- Nhân vật sở hữu: {character.Key}</color>");
                }
            }
            else
            {
                Debug.Log("[FDM] Không tìm thấy dữ liệu. Tạo profile mới...");
                LocalPlayerData = new PlayerData();
                Debug.Log("--- [FDM] Bắt đầu kiểm tra CharacterManager để thêm nhân vật mặc định ---");
                if (CharacterManager.Instance == null)
                {
                    Debug.LogError("<color=red>LỖI NGHIÊM TRỌNG: CharacterManager.Instance đang là NULL! Script này có trong scene và được chạy trước FDM không?</color>");
                }
                else
                {
                    Debug.Log("<color=green>OK: CharacterManager.Instance đã tồn tại.</color>");
                
                    // BƯỚC KIỂM TRA 2: Danh sách AllCharacters có rỗng không?
                    if (CharacterManager.Instance.AllCharacters == null || CharacterManager.Instance.AllCharacters.Count == 0)
                    {
                        Debug.LogError("<color=red>LỖI: Danh sách 'AllCharacters' trong CharacterManager đang RỖNG! Bạn đã kéo các file CharacterInfo vào Inspector chưa?</color>");
                    }
                    else
                    {
                        Debug.Log($"<color=green>OK: Danh sách 'AllCharacters' có {CharacterManager.Instance.AllCharacters.Count} phần tử.</color>");

                        // BƯỚC KIỂM TRA 3: Duyệt qua danh sách để xem trạng thái 'IsDefaultCharacter'
                        foreach(var charInfo in CharacterManager.Instance.AllCharacters)
                        {
                            if (charInfo == null)
                            {
                                Debug.LogWarning("-- Một phần tử trong danh sách AllCharacters là NULL.");
                                continue;
                            }
                        
                            Debug.Log($"-- Đang kiểm tra: '{charInfo.CharacterName}', IsDefault: {charInfo.IsDefaultCharacter}");
                            if (charInfo.IsDefaultCharacter)
                            {
                                LocalPlayerData.characters[charInfo.CharacterID] = new CharacterData();
                                Debug.Log($"<color=yellow>ĐÃ THÊM nhân vật mặc định: {charInfo.CharacterName}</color>");
                            }
                        }
                    }
                }
                Debug.Log("--- [FDM] Kết thúc kiểm tra CharacterManager ---");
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
        isSaving = true; // Đánh dấu là đang bắt đầu lưu

        Debug.Log("<color=orange>[FDM] Bắt đầu lưu dữ liệu người chơi lên server...</color>");
        // string json = JsonUtility.ToJson(LocalPlayerData);
        string json = JsonConvert.SerializeObject(LocalPlayerData, Formatting.Indented);

        
        // Trả về Task để có thể await
        return dbReference.Child("users").Child(userId).SetRawJsonValueAsync(json).ContinueWith(task => {
            isSaving = false; // Mở khóa sau khi lưu xong
            if (task.IsCompletedSuccessfully) {
                Debug.Log("<color=green>[FDM] Lưu dữ liệu thành công!</color>");
            } else if (task.IsFaulted) {
                Debug.LogError($"<color=red>[FDM] Lưu dữ liệu thất bại: {task.Exception}</color>");
            }
        });
    }
    private void OnApplicationFocus(bool hasFocus)
    {
        // Nếu game bị mất focus (người dùng chuyển app khác)
        if (!hasFocus)
        {
            Debug.Log("[AutoSave] Game mất focus. Kích hoạt tự động lưu.");
            _ = SavePlayerData();
        }
    }

    // Được gọi khi game bị tạm dừng (trên mobile)
    private void OnApplicationPause(bool isPaused)
    {
        if (isPaused)
        {
            Debug.Log("[AutoSave] Game bị tạm dừng. Kích hoạt tự động lưu.");
            _ = SavePlayerData();
        }
    }

    // Được gọi ngay trước khi game tắt hoàn toàn
    private void OnApplicationQuit()
    {
        Debug.Log("[AutoSave] Game sắp tắt. Kích hoạt tự động lưu.");
        // Ở đây chúng ta không thể dùng async, nhưng hàm SavePlayerData đã được thiết kế
        // để chạy nền nên vẫn ổn.
        _ = SavePlayerData();
    }
}