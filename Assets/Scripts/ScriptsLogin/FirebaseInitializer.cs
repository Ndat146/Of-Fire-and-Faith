using Firebase;
using Firebase.Extensions;
using UnityEngine;

public class FirebaseInitializer : MonoBehaviour
{
    private void Awake()
    {
        Debug.Log("[FirebaseInitializer] Đang kiểm tra dependencies...");
        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task =>
        {
            var dependencyStatus = task.Result;
            if (dependencyStatus == DependencyStatus.Available)
            {
                Debug.Log("<color=green>[FirebaseInitializer] Firebase đã sẵn sàng!</color>");
            }
            else
            {
                Debug.LogError($"[FirebaseInitializer] Firebase lỗi: {dependencyStatus}");
            }
        });
    }
}
