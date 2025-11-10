using UnityEngine;
using Firebase;
using Firebase.Auth;
using Firebase.Database;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json; // Thư viện xử lý JSON mạnh mẽ

/// <summary>
/// Script Singleton, "bất tử" (DontDestroyOnLoad), chịu trách nhiệm duy nhất
/// cho việc giao tiếp (Lưu & Tải) với Firebase Realtime Database.
/// </summary>
public class FirebaseDataManager : MonoBehaviour
{
    // --- Singleton Pattern ---
    public static FirebaseDataManager Instance { get; private set; }

    // --- Dữ liệu & Trạng thái ---
    [Tooltip("Dữ liệu local của người chơi, được tải về từ server")]
    public PlayerData LocalPlayerData { get; private set; }
    
    [Tooltip("Cờ báo hiệu dữ liệu đã được tải thành công ít nhất một lần")]
    public static bool IsDataLoaded { get; private set; } = false;
    
    // --- Sự kiện (Event) ---
    [Tooltip("Sự kiện được phát đi khi dữ liệu được tải xong, để các UI khác lắng nghe")]
    public static event Action OnDataLoaded;

    // --- Biến nội bộ ---
    private DatabaseReference dbReference;
    private FirebaseAuth auth;
    private string userId;
    private bool isSaving = false;
    private bool isDirty = false; // Cờ báo hiệu dữ liệu có thay đổi hay không

    void Awake()
    {
        // Thiết lập Singleton và đảm bảo nó không bị hủy khi chuyển scene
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

    /// <summary>
    /// Được gọi ngay sau khi đăng nhập thành công để lấy thông tin xác thực.
    /// </summary>
    public void Initialize()
    {
        auth = FirebaseAuth.DefaultInstance;
        if (auth.CurrentUser != null)
        {
            userId = auth.CurrentUser.UserId;
            dbReference = FirebaseDatabase.DefaultInstance.RootReference;
            Debug.Log("FirebaseDataManager Initialized for user: " + userId);
        }
        else
        {
            Debug.LogError("Lỗi Initialize: Không tìm thấy người dùng đã đăng nhập!");
        }
    }

    /// <summary>
    /// Tải dữ liệu người chơi từ Firebase. Sẽ tạo dữ liệu mới nếu chưa có.
    /// </summary>
    public async Task<bool> LoadPlayerData()
    {
        IsDataLoaded = false; // Reset cờ khi bắt đầu tải
        
        if (string.IsNullOrEmpty(userId))
        {
            Debug.LogError("[FDM] LỖI: User ID rỗng. Không thể tải dữ liệu.");
            return false;
        }

        try
        {
            var dataSnapshot = await dbReference.Child("users").Child(userId).GetValueAsync();

            if (dataSnapshot != null && dataSnapshot.Exists)
            {
                string json = dataSnapshot.GetRawJsonValue();
                LocalPlayerData = JsonConvert.DeserializeObject<PlayerData>(json);
                Debug.Log("<color=green>[FDM] Tải và xử lý dữ liệu từ server thành công.</color>");

                // <<< DI CHUYỂN DÒNG NÀY VÀO TRONG IF >>>
                IsDataLoaded = true; // Dữ liệu đã tải xong
                isDirty = false;
                OnDataLoaded?.Invoke();
            }
            else
            {
                Debug.Log("[FDM] Không tìm thấy dữ liệu trên server. Tạo profile mới...");
                LocalPlayerData = new PlayerData();

                if (CharacterManager.Instance != null && CharacterManager.Instance.AllCharacters != null)
                {
                    foreach (var charInfo in CharacterManager.Instance.AllCharacters)
                    {
                        if (charInfo.IsDefaultCharacter)
                        {
                            LocalPlayerData.characters[charInfo.CharacterID] = new CharacterData();
                        }
                    }
                }

                // <<< THAY ĐỔI QUAN TRỌNG NHẤT NẰM Ở ĐÂY >>>
                IsDataLoaded = true; // 1. "Cấp thẻ" để cho phép lưu
                MarkDataAsDirty(); // 2. Đánh dấu là có dữ liệu mới cần lưu
                await SavePlayerData(); // 3. Lệnh lưu bây giờ sẽ thành công

                // 4. Phát tín hiệu cho UI sau khi đã lưu xong
                OnDataLoaded?.Invoke();
            }
            return true;
        }
        catch (Exception ex)
        {
            Debug.LogError($"<color=red>[FDM] ĐÃ XẢY RA LỖI KHI TẢI DỮ LIỆU: {ex.Message}</color>");
            return false;
        }
    }

    public async Task UpdateUsername(string newName)
    {
        if (LocalPlayerData == null || string.IsNullOrEmpty(userId)) return;

        // Cập nhật tên trong dữ liệu local
        LocalPlayerData.username = newName;
    
        // Đánh dấu để lưu lại toàn bộ PlayerData (bao gồm cả tên mới)
        MarkDataAsDirty();
        await SavePlayerData();

        Debug.Log($"<color=cyan>Đã cập nhật tên người dùng thành: {newName}</color>");

        // Đồng thời cập nhật tên trên bảng xếp hạng nếu đã tồn tại
        var leaderboardEntryRef = dbReference.Child("leaderboard").Child("highScores").Child(userId);
        var snapshot = await leaderboardEntryRef.GetValueAsync();
        if (snapshot.Exists)
        {
            await leaderboardEntryRef.Child("username").SetValueAsync(newName);
            Debug.Log("Đã đồng bộ tên mới lên bảng xếp hạng.");
        }
    }
    public void MarkDataAsDirty()
    {
        if(IsDataLoaded) // Chỉ cho phép đánh dấu sau khi dữ liệu đã tải xong
        {
            isDirty = true;
        }
    }
    public void ResetInstance()
    {
        Instance = null;
    }

    /// <summary>
    /// Lưu dữ liệu người chơi hiện tại lên Firebase, có các cổng kiểm soát an toàn.
    /// </summary>
    public Task SavePlayerData()
    {
        // Cổng 1: Dữ liệu phải được tải xong
        if (!IsDataLoaded)
        {
            Debug.LogWarning("[FDM] Dữ liệu chưa được tải. Yêu cầu lưu bị từ chối.");
            return Task.CompletedTask;
        }

        // Cổng 2: Dữ liệu phải có sự thay đổi ("bẩn")
        if (!isDirty)
        {
            return Task.CompletedTask;
        }

        // Cổng 3: Tránh lưu chồng chéo
        if (isSaving || string.IsNullOrEmpty(userId) || LocalPlayerData == null)
        {
            return Task.CompletedTask;
        }
        
        isSaving = true;
        Debug.Log("<color=orange>[FDM] Dữ liệu có thay đổi. Bắt đầu lưu...</color>");
        string json = JsonConvert.SerializeObject(LocalPlayerData, Formatting.Indented);
        
        return dbReference.Child("users").Child(userId).SetRawJsonValueAsync(json).ContinueWith(task => {
            isSaving = false;
            if (task.IsCompletedSuccessfully) {
                Debug.Log("<color=green>[FDM] Lưu dữ liệu thành công!</color>");
                // Quan trọng: Hạ cờ xuống sau khi lưu xong
                isDirty = false;
            } else if (task.IsFaulted) {
                Debug.LogError($"<color=red>[FDM] Lưu dữ liệu thất bại: {task.Exception}</color>");
            }
        });
    }
    private async Task UpdateOnlineLeaderboard(int newScore)
    {
        if (string.IsNullOrEmpty(userId)) return;

        // Tạo đối tượng Leaderboard Entry
        var leaderboardEntry = new Dictionary<string, object>
        {
            ["username"] = LocalPlayerData.username,
            ["score"] = newScore,
            ["date"] = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ")
        };
        string json = JsonConvert.SerializeObject(leaderboardEntry);

        // Ghi đè lên entry của người chơi trong nhánh leaderboard
        await dbReference.Child("leaderboard").Child("highScores").Child(userId).SetRawJsonValueAsync(json);
        Debug.Log("<color=cyan>[FDM] Đã cập nhật điểm cao trên bảng xếp hạng.</color>");
    }

    // ✨ THÊM MỚI: Hàm công khai để lưu điểm cao
    public async Task SaveHighScore(int score)
    {
        if (LocalPlayerData == null || !IsDataLoaded) return;

        if (score > LocalPlayerData.highScore)
        {
            LocalPlayerData.highScore = score;
            MarkDataAsDirty(); // Đánh dấu dữ liệu cá nhân cần lưu
            await UpdateOnlineLeaderboard(score); // Cập nhật cả trên leaderboard online
            Debug.Log($"<color=green>[FDM] ĐIỂM CAO MỚI: {score}!</color>");
        }
    }

    // ✨ THÊM MỚI: Hàm công khai để tải bảng xếp hạng
    public async Task<List<LeaderboardEntry>> GetLeaderboardData()
    {
        try
        {
            // Truy vấn 100 điểm cao nhất, sắp xếp theo điểm giảm dần
            var dataSnapshot = await dbReference.Child("leaderboard").Child("highScores").OrderByChild("score").LimitToLast(100).GetValueAsync();
            var leaderboard = new List<LeaderboardEntry>();

            if (dataSnapshot != null && dataSnapshot.Exists)
            {
                // Lặp qua các entry và thêm vào danh sách
                foreach (var childSnapshot in dataSnapshot.Children.Reverse<DataSnapshot>()) // Đảo ngược để có điểm cao nhất ở trên
                {
                    string json = childSnapshot.GetRawJsonValue();
                    LeaderboardEntry entry = JsonConvert.DeserializeObject<LeaderboardEntry>(json);
                    leaderboard.Add(entry);
                }
            }
            return leaderboard;
        }
        catch (Exception ex)
        {
            Debug.LogError($"<color=red>[FDM] Lỗi khi tải bảng xếp hạng: {ex.Message}</color>");
            return new List<LeaderboardEntry>();
        }
    }

    #region Auto-Save Logic
    // Được gọi khi người dùng chuyển app hoặc click ra ngoài cửa sổ game
    private void OnApplicationFocus(bool hasFocus)
    {
        // Chỉ lưu nếu đã đăng nhập và dữ liệu đã tải
        if (!hasFocus && auth != null && auth.CurrentUser != null && IsDataLoaded)
        {
            _ = SavePlayerData();
        }
    }

    private void OnApplicationPause(bool isPaused)
    {
        // Chỉ lưu nếu đã đăng nhập và dữ liệu đã tải
        if (isPaused && auth != null && auth.CurrentUser != null && IsDataLoaded)
        {
            _ = SavePlayerData();
        }
    }

    private void OnApplicationQuit()
    {
        // Chỉ lưu nếu đã đăng nhập và dữ liệu đã tải
        if (auth != null && auth.CurrentUser != null && IsDataLoaded)
        {
            _ = SavePlayerData();
        }
    }

    #endregion
}