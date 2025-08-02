using UnityEngine;

[CreateAssetMenu(fileName = "NewAttackData", menuName = "GameData/Attack Data")]
public class AttackData : ScriptableObject
{
    [Tooltip("Hệ số nhân với sát thương cơ bản. 1 = 100%, 1.5 = 150%")]
    public float damageMultiplier = 0f;
}