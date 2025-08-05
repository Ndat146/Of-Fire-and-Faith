using UnityEngine;
using UnityEngine.SceneManagement;

public class SplashController : MonoBehaviour
{
    public float delayBeforeLoad = 3f; // Thời gian hiển thị splash screen

    void Start()
    {
        Invoke("LoadNextScene", delayBeforeLoad);
    }

    void LoadNextScene()
    {
        // "Gửi tin nhắn" đến LoadingScene
        PlayerPrefs.SetString("SceneToLoad", "MainMenu"); // Tên scene menu của bạn
        PlayerPrefs.SetInt("LoadSceneWaitForInput", 1); // 1 = Có, hãy chờ người chơi nhấn

        SceneManager.LoadScene("LoadScene"); // Tên scene loading của bạn
    }
}
