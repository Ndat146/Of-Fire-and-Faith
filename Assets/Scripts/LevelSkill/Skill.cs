using UnityEngine;

[CreateAssetMenu(fileName = "NewSkill", menuName = "Skills/Skill")]
public class Skill : ScriptableObject
{
    public string skillName = "Skill Name";
    public string description = "Skill Description";
    public Sprite icon; // Icon của skill (sẽ hiển thị trên thẻ)
}