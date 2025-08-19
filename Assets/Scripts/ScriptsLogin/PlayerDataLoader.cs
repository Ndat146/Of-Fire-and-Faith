// File: PlayerDataLoader.cs
using UnityEngine;
using System.Threading.Tasks;

// Gắn script này vào một đối tượng trong MainMenu Scene
public class PlayerDataLoader : MonoBehaviour
{
    // Dùng async void cho Start để có thể dùng await
    private async void Start()
    {
        Debug.Log("[PlayerDataLoader] Bắt đầu kiểm tra và tải dữ liệu người chơi...");

        // Kiểm tra xem FirebaseDataManager có tồn tại không
        if (FirebaseDataManager.Instance == null)
        {
            Debug.LogError("[PlayerDataLoader] Không tìm thấy FirebaseDataManager.Instance!");
            return;
        }

        // Tải dữ liệu người chơi
        bool loadSuccess = await FirebaseDataManager.Instance.LoadPlayerData();

        if (loadSuccess)
        { 
        Debug.Log("<color=green>[PlayerDataLoader] Tải dữ liệu người chơi thành công!</color>");
         }
        else
        {
            Debug.LogError("<color=red>[PlayerDataLoader] Tải dữ liệu người chơi thất bại!</color>");
            // Tại đây bạn có thể hiển thị một popup báo lỗi và đưa người chơi về màn hình Login
        }
    }
}