// File: CharacterSelectButton.cs
using UnityEngine;
using UnityEngine.SceneManagement; // Để chuyển scene

public class CharacterSelectButton : MonoBehaviour
{
    // Kéo file ScriptableObject tương ứng vào đây trong Inspector
    // Ví dụ: Nút Knight sẽ kéo file "KnightProgression" vào
    [SerializeField] private CharacterProgressionData characterToSelect;

    public void OnClick()
    {
        if (characterToSelect == null)
        {
            Debug.LogError("Chưa gán CharacterProgressionData cho nút này!");
            return;
        }

        // 1. Báo cho GameSession biết nhân vật nào đã được chọn
        GameSession.Instance.SelectCharacter(characterToSelect);

        // 2. Chuyển sang màn hình chơi game
        SceneManager.LoadScene("Player"); // Thay bằng tên Scene game của bạn
    }
}