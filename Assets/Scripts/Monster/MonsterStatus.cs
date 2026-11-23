using UnityEngine;

public class MonsterStatus : MonoBehaviour
{
    [Header("[스테이터스]")]
    [SerializeField] private float maxHp = 100f;
    [SerializeField] private float attackDamage = 15f;
    [SerializeField] private float attackRange = 1.0f;
    [SerializeField] private float attackCooldown = 2f;

    public float CurrentHp { get; private set; }
    public float AttackDamage => attackDamage;
    public float AttackRange => attackRange;
    public float AttackCooldown => attackCooldown;
    public bool isDead => CurrentHp <= 0f;

    public void Initialize()
    {
        CurrentHp = maxHp;
    }

    public void TakeDamage(float damage)
    {
        if (isDead) return;
        CurrentHp = Mathf.Max(0f, CurrentHp - damage);
    }
}