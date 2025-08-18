// File: GameSession.cs (Phiên bản mới)
using UnityEngine;
using Firebase.Auth; // ✨ Thêm thư viện Auth

public class GameSession : MonoBehaviour
{
    public static GameSession Instance { get; private set; }

    public CharacterProgressionData SelectedCharacter { get; private set; }
    public FirebaseUser CurrentUser { get; private set; } // ✨ Thêm biến lưu người dùng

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

    public void SelectCharacter(CharacterProgressionData characterData)
    {
        SelectedCharacter = characterData;
        Debug.Log($"Đã chọn nhân vật: {characterData.characterName}");
    }

    // ✨ Thêm hàm mới để Login.cs gọi vào
    public void SetCurrentUser(FirebaseUser user)
    {
        CurrentUser = user;
        Debug.Log($"Người dùng đã đăng nhập: {user.Email} (ID: {user.UserId})");
    }
}