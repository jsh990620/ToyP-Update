using UnityEngine;

public class MonsterCombat : MonoBehaviour
{
    [SerializeField] private Transform target;

    public void Initialize()
    {
        if (target == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
                target = playerObj.transform;
        }
    }

    public bool isTargetInRange(float range)
    {
        if (target == null)
        return false;
        float distance = Vector2.Distance(transform.position, target.position);
        return distance <= range;
    }

    public void DealDamage(float damage)
    {
        if (target == null) return;

        // 대상의 체력/피격 스크립트에 데미지 전달
        // 예: if (target.TryGetComponent(out PlayerHealth health)) health.TakeDamage(damage);
        Debug.Log($"{damage} 데미지!");
    }
}