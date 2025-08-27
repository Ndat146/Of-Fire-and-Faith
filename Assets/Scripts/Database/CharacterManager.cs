// File: CharacterManager.cs
using UnityEngine;
using System.Collections.Generic;
using System.Linq; // Cần cho .FirstOrDefault
using System; // Cần cho Action

public class CharacterManager : MonoBehaviour
{
    public static CharacterManager Instance { get; private set; }

    [Tooltip("Kéo tất cả các ScriptableObject CharacterInfo vào đây")]
    public List<CharacterInfo> AllCharacters;

    public CharacterInfo SelectedCharacter { get; private set; }

    // Event này sẽ được phát đi mỗi khi một nhân vật được chọn
    public static event Action<CharacterInfo> OnCharacterSelected;
    public void ResetInstance()
    {
        Instance = null;
    }
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            // Chọn nhân vật mặc định khi game bắt đầu
            if (AllCharacters.Count > 0)
            {
                SelectCharacter(AllCharacters[0].CharacterID);
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SelectCharacter(string characterID)
    {
        CharacterInfo newSelection = AllCharacters.FirstOrDefault(c => c.CharacterID == characterID);
        
        if (newSelection != null && newSelection != SelectedCharacter)
        {
            SelectedCharacter = newSelection;
            Debug.Log($"<color=cyan>Character Selected: {SelectedCharacter.CharacterName}</color>");
            
            // Phát tín hiệu cho toàn bộ game biết!
            OnCharacterSelected?.Invoke(SelectedCharacter);
        }
    }
}