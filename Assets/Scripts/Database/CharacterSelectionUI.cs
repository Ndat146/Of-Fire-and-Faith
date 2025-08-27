using UnityEngine;

public class CharacterSelectionUI : MonoBehaviour
{
    [Header("UI Prefab & Container")]
    public GameObject characterButtonPrefab;
    public Transform buttonContainer;

    [Header("Navigation")]
    public GameObject characterHubPanel;
    
    public GameObject setUsernamePanel; 


    private void Awake()
    {
        FirebaseDataManager.OnDataLoaded += PopulateSelection;
    }

    private void OnDestroy()
    {
        FirebaseDataManager.OnDataLoaded -= PopulateSelection;
    }

    private void OnEnable()
    {
        if (buttonContainer != null)
        {
            foreach (Transform child in buttonContainer)
                Destroy(child.gameObject);
        }
        
        if (FirebaseDataManager.IsDataLoaded)
        {
            PopulateSelection();
        }
        if (FirebaseDataManager.Instance != null && FirebaseDataManager.IsDataLoaded)
        {
            if (FirebaseDataManager.Instance.LocalPlayerData.username == "Player") // "Player" là tên mặc định
            {
                setUsernamePanel.SetActive(true);
            }
        }
    }

    private void PopulateSelection()
    {
        // === BẮT ĐẦU DEBUG ===
        Debug.Log("--- [SelectionUI] Bắt đầu PopulateSelection() ---");
        // === KẾT THÚC DEBUG ===

        if (buttonContainer == null)
        {
            Debug.LogError("[SelectionUI] Lỗi: Button Container là NULL!", this);
            return;
        }

        if (characterButtonPrefab == null)
        {
            Debug.LogError("[SelectionUI] Lỗi: Character Button Prefab là NULL!", this);
            return;
        }
        
        foreach (Transform child in buttonContainer)
            Destroy(child.gameObject);

        if (CharacterManager.Instance == null || CharacterManager.Instance.AllCharacters == null)
        {
            Debug.LogError("[SelectionUI] Lỗi: CharacterManager hoặc danh sách nhân vật của nó là NULL!", this);
            return;
        }

        foreach (var charInfo in CharacterManager.Instance.AllCharacters)
        {
            GameObject buttonGO = Instantiate(characterButtonPrefab, buttonContainer);
            CharacterButtonUI buttonUI = buttonGO.GetComponent<CharacterButtonUI>();
            
            if (buttonUI != null)
            {
                buttonUI.Setup(charInfo, characterHubPanel);
            }
        }
    }
}