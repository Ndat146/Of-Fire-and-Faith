// ControlsManager.cs (Phiên bản cuối cùng - Xử lý chính xác Composite Binding)
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;
using System.Linq;

public class ControlsManager : MonoBehaviour
{
    public InputActionAsset inputActions;
    public GameObject keyBindingPrefab;
    public Transform contentContainer;

    private const string REBINDS_KEY = "rebinds";

    public void LoadBindingOverrides()
    {
        string rebinds = PlayerPrefs.GetString(REBINDS_KEY, string.Empty);
        if (!string.IsNullOrEmpty(rebinds))
        {
            inputActions.LoadBindingOverridesFromJson(rebinds);
        }
        Debug.Log("Control bindings loaded.");
    }

    private void OnEnable()
    {
        if (inputActions != null)
        {
            PopulateBindings();
        }
    }

    public void PopulateBindings()
    {
        foreach (Transform child in contentContainer)
        {
            Destroy(child.gameObject);
        }

        var actionMap = inputActions.FindActionMap("Gameplay");
        if (actionMap == null) return;

        foreach (var action in actionMap.actions)
        {
            // *** LOGIC MỚI ĐỂ XỬ LÝ COMPOSITE BINDING ***
            // Kiểm tra xem gán phím ĐẦU TIÊN của action có phải là composite không.
            if (action.bindings.Count > 0 && action.bindings[0].isComposite)
            {
                // Nếu là composite, lặp qua các "con" của nó (up, down, left, right).
                // Vòng lặp bắt đầu từ 1 để bỏ qua chính cái composite ở index 0.
                for (int i = 1; i < action.bindings.Count; i++)
                {
                    var binding = action.bindings[i];
                    // Tạo tên hiển thị, ví dụ: "Di Chuyen up"
                    string displayName = $"{action.name} {binding.name}";
                    CreateBindingRow(action, i, displayName);
                }
            }
            else // Nếu là binding đơn (Jump, Attack...)
            {
                // Chỉ lấy gán phím chính (ở index 0).
                CreateBindingRow(action, 0, action.name);
            }
        }
    }

    private void CreateBindingRow(InputAction action, int bindingIndex, string displayName)
    {
        // Kiểm tra xem bindingIndex có hợp lệ không
        if (bindingIndex >= action.bindings.Count) return;

        GameObject rowGO = Instantiate(keyBindingPrefab, contentContainer);

        TextMeshProUGUI actionNameText = rowGO.transform.Find("ActionNameText").GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI keyNameText = rowGO.transform.Find("KeyDisplayButton/KeyNameText").GetComponent<TextMeshProUGUI>();
        Button changeButton = rowGO.transform.Find("ChangeButton").GetComponent<Button>();

        if (actionNameText == null || keyNameText == null || changeButton == null)
        {
            Debug.LogError("Prefab is missing required child objects or components.", rowGO);
            return;
        }

        actionNameText.text = displayName;
        keyNameText.text = SanitizeDisplayName(action.GetBindingDisplayString(bindingIndex));

        changeButton.onClick.AddListener(() => StartRebinding(action, bindingIndex, keyNameText, changeButton));
    }

    private void StartRebinding(InputAction actionToRebind, int bindingIndex, TextMeshProUGUI keyNameText, Button changeButton)
    {
        SetAllChangeButtonsInteractable(false);
        keyNameText.text = "Waiting...";

        actionToRebind.PerformInteractiveRebinding(bindingIndex)
            .WithControlsExcluding("Mouse/position").WithControlsExcluding("Mouse/delta")
            .OnComplete(operation => {
                operation.Dispose();
                keyNameText.text = SanitizeDisplayName(actionToRebind.GetBindingDisplayString(bindingIndex));
                SetAllChangeButtonsInteractable(true);
                ApplyAndSaveBindings();
            })
            .OnCancel(operation => {
                operation.Dispose();
                keyNameText.text = SanitizeDisplayName(actionToRebind.GetBindingDisplayString(bindingIndex));
                SetAllChangeButtonsInteractable(true);
            })
            .Start();
    }

    public void ApplyAndSaveBindings()
    {
        string rebinds = inputActions.SaveBindingOverridesAsJson();
        PlayerPrefs.SetString(REBINDS_KEY, rebinds);
        PlayerPrefs.Save();
        Debug.Log("Control Bindings Saved!");
    }

    private void SetAllChangeButtonsInteractable(bool interactable)
    {
        foreach (Transform child in contentContainer)
        {
            var button = child.Find("ChangeButton").GetComponent<Button>();
            if (button != null) button.interactable = interactable;
        }
    }

    private string SanitizeDisplayName(string originalName)
    {
        if (string.IsNullOrEmpty(originalName)) return "W/A/D/S";
        switch (originalName.ToUpper())
        {
            case "MELLEMRUM": return "SPACE";
            case "LEFT BUTTON": return "LMB";
            case "RIGHT BUTTON": return "RMB";
            case "LEFT CTRL": return "L-CTRL";
            case "RIGHT CTRL": return "R-CTRL";
            case "LEFT SHIFT": return "L-SHIFT";
            case "RIGHT SHIFT": return "R-SHIFT";
            default: return originalName.ToUpper();
        }
    }
}
