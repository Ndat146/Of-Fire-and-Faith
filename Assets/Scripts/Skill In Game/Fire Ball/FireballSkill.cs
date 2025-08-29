using UnityEngine;

public class FireballSkill : MonoBehaviour, ISkillProjectileBehavior
{
    public Transform shootPoint; // Nơi spawn đạn
    private SkillManager skillManager; // Tham chiếu đến SkillManager

    private void Start()
    {
        // Tìm SkillManager trong scene
        skillManager = FindFirstObjectByType<SkillManager>();
        if (skillManager == null)
        {
            Debug.LogError("Không tìm thấy SkillManager trong scene!");
        }
    }

    public void Activate(GameObject owner, SkillData skill)
    {
        // Lấy cấp độ kỹ năng từ PlayerExperience (hoặc có thể từ dữ liệu khác)
        if (owner == null)
        {
            Debug.LogError("Owner is null!");
            return;
        }

        PlayerExperience playerExperience = owner.GetComponent<PlayerExperience>();
        if (playerExperience == null)
        {
            Debug.LogError("PlayerExperience component not found on owner!");
            return;
        }
        int skillLevel = playerExperience.GetSkillLevel(skill.skillName);

        // Lấy SkillData từ SkillManager
        SkillData skillData = skillManager.GetSkillData(skill.skillName);
        if (skillData == null)
        {
            Debug.LogError("SkillData không tồn tại!");
            return;
        }

        switch (skillLevel)
        {
            case 1:
                SpawnSingleBullet(owner, skillData); // Sử dụng skillData đã lấy
                break;
            case 2:
                SpawnDoubleBullet(owner, skillData);
                break;
            case 3:
                SpawnHomingExplodeBullet(owner, skillData);
                break;
            default:
                Debug.LogWarning($"Cấp độ không hợp lệ cho skill: {skill.skillName}");
                break;
        }
    }

    private void SpawnSingleBullet(GameObject owner, SkillData skillData)
    {
        Vector2 direction = Random.value < 0.5f ? Vector2.left : Vector2.right;
        GameObject bullet = ObjectPool.Instance.SpawnFromPool("FireBullet", shootPoint.position, Quaternion.identity);
        FireBullet(bullet, direction, owner, skillData);
    }

    private void SpawnDoubleBullet(GameObject owner, SkillData skillData)
    {
        Vector2[] directions = { Vector2.left, Vector2.right };
        foreach (Vector2 dir in directions)
        {
            GameObject bullet = ObjectPool.Instance.SpawnFromPool("FireBullet1", shootPoint.position, Quaternion.identity);
            FireBullet(bullet, dir, owner, skillData);
        }
    }

    private void SpawnHomingExplodeBullet(GameObject owner, SkillData skillData)
    {
        GameObject target = FindNearestEnemy();
        if (target == null) return;

        Vector2 direction = (target.transform.position - shootPoint.position).normalized;
        GameObject bullet = ObjectPool.Instance.SpawnFromPool("FireExplosion", shootPoint.position, Quaternion.identity);
        FireBullet(bullet, direction, owner, skillData);
    }

    private void FireBullet(GameObject bulletGO, Vector2 direction, GameObject owner, SkillData skillData)
    {
        if (bulletGO == null)
        {
            Debug.LogWarning("BulletGO is null!");
            return;
        }

        Bullet bullet = bulletGO.GetComponent<Bullet>();
        if (bullet == null)
        {
            Debug.LogWarning("Bullet prefab không có component Bullet!");
            return;
        }

        bullet.speed = skillData.projectileSpeed;
        IAttackResponder shooter = owner.GetComponent<IAttackResponder>();
        if (shooter == null)
        {
            Debug.LogWarning("Owner không có component IAttackResponder!");
        }

        bullet.Fire(direction, shooter);
    }

    private GameObject FindNearestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        GameObject nearest = null;
        float minDist = float.MaxValue;

        foreach (GameObject enemy in enemies)
        {
            float dist = Vector2.Distance(enemy.transform.position, transform.position);
            if (dist < minDist)
            {
                minDist = dist;
                nearest = enemy;
            }
        }

        return nearest;
    }
}
