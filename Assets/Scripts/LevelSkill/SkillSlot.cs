//using TMPro;
//using UnityEngine;
//using UnityEngine.UI;

//public class SkillSlot : MonoBehaviour
//{
//    public string skillName;
//    public TextMeshProUGUI skillText;
//    public Button button;

//    public void SetSkill(string name)
//    {
//        skillName = name;
//        skillText.text = name;
//    }

//    public void OnClick()
//    {
//        Debug.Log("Chọn kỹ năng: " + skillName);
//        ApplySkillEffect(skillName);
//        GameUIManager.Instance.OnSkillSelected();
//    }

//    private void ApplySkillEffect(string skill)
//    {
//        PlayerStats player = FindObjectOfType<PlayerStats>();

//        if (player == null)
//        {
//            Debug.LogWarning("Không tìm thấy PlayerStats để áp dụng kỹ năng.");
//            return;
//        }

//        switch (skill)
//        {
//            case "Tăng Tốc":
//                player.moveSpeed *= 1.5f;
//                break;
//            case "Thêm Máu":
//                player.maxHealth += player.maxHealth * 0.05f;
//                break;
//            case "Sát Thương X2":
//                player.damage *= 2f;
//                break;
//            case "Hồi Máu":
//                player.currentHealth = player.maxHealth;
//                break;
//            case "Hồi Chiêu":
//                player.ResetCooldowns();
//                break;
//            default:
//                Debug.Log("Kỹ năng không xác định: " + skill);
//                break;
//        }
//    }
//}
