// File: FirebaseManager.cs (Phiên bản mới)
using UnityEngine;
using Firebase;
using Firebase.Database;
using Firebase.Auth;
using System.Threading.Tasks;

public class FirebaseManager : MonoBehaviour
{
    public static FirebaseManager Instance { get; private set; }

    // Cung cấp các thuộc tính public để các script khác có thể truy cập
    public FirebaseAuth Auth { get; private set; }
    public DatabaseReference DBreference { get; private set; }
    public FirebaseApp App { get; private set; }

    async void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            await InitializeFirebase();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private async Task InitializeFirebase()
    {
        var dependencyStatus = await FirebaseApp.CheckAndFixDependenciesAsync();
        if (dependencyStatus == DependencyStatus.Available)
        {
            App = FirebaseApp.DefaultInstance;
            Auth = FirebaseAuth.DefaultInstance;
            DBreference = FirebaseDatabase.DefaultInstance.RootReference;
            Debug.Log("Firebase khởi tạo thành công!");
        }
        else
        {
            Debug.LogError($"Không thể giải quyết các phụ thuộc của Firebase: {dependencyStatus}");
        }
    }

    // ⛔ XÓA HOÀN TOÀN HÀM SignInAnonymouslyAsync()

    // ✨ SỬA LẠI CÁC HÀM SAVE/LOAD ĐỂ NHẬN userId TỪ BÊN NGOÀI
    public async Task SaveCharacter(CharacterProgressionData data, string userId)
    {
        if (string.IsNullOrEmpty(userId)) return;

        string characterKey = data.characterName;
        string json = JsonUtility.ToJson(data);

        await DBreference.Child("userData").Child(userId).Child("characters").Child(characterKey).SetRawJsonValueAsync(json);
        Debug.Log($"<color=green>Đã lưu {characterKey} cho user {userId} lên Firebase!</color>");
    }

    public async Task LoadCharacter(CharacterProgressionData data, string userId)
    {
        if (string.IsNullOrEmpty(userId)) return;

        string characterKey = data.characterName;
        var dataSnapshot = await DBreference.Child("userData").Child(userId).Child("characters").Child(characterKey).GetValueAsync();

        if (dataSnapshot.Exists)
        {
            string json = dataSnapshot.GetRawJsonValue();
            JsonUtility.FromJsonOverwrite(json, data);
            Debug.Log($"<color=lightblue>Tải thành công dữ liệu cho {characterKey} từ Firebase!</color>");
        }
        else
        {
            Debug.LogWarning($"Không tìm thấy dữ liệu cho {characterKey} trên Firebase. Sẽ sử dụng dữ liệu mặc định.");
        }
    }
}