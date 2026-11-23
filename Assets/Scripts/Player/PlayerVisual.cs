using UnityEngine;

public class PlayerVisual : MonoBehaviour
{
    [Header("SPUM Animator")]
    [SerializeField] private Animator animator;

    [Header("SPUM Equipment Parts (SpriteRenderer)")]
    [SerializeField] private SpriteRenderer weaponRenderer;
    [SerializeField] private SpriteRenderer helmetRenderer;
    [SerializeField] private SpriteRenderer armorBodyRenderer;

    // SPUM v188 실제 애니메이터 파라미터 해시
    private static readonly int AnimMove = Animator.StringToHash("1_Move");
    private static readonly int AnimAttack = Animator.StringToHash("2_Attack");
    private static readonly int AnimDamage = Animator.StringToHash("3_Damage");
    private static readonly int AnimDeath = Animator.StringToHash("4_Death");
    private static readonly int AnimIsDeath = Animator.StringToHash("isDeath");

    public void Idle()
    {
        if (animator == null) return;
        animator.speed = 1f;
        animator.SetBool(AnimMove, false);
    }

    public void Run()
    {
        if (animator == null) return;
        animator.speed = 1f;
        animator.SetBool(AnimMove, true);
    }

    public void Attack(float attackSpeed = 1f)
    {
        if (animator == null) return;
        animator.speed = attackSpeed;
        animator.SetTrigger(AnimAttack);
    }

    public void Hit()
    {
        if (animator == null) return;
        animator.SetTrigger(AnimDamage);
    }

    public void Die()
    {
        if (animator == null) return;
        animator.speed = 1f;
        animator.SetBool(AnimIsDeath, true);
        animator.SetTrigger(AnimDeath);
    }

    public void Revive()
    {
        if (animator == null) return;
        animator.SetBool(AnimIsDeath, false);
        Idle();
    }

    // 장비 외형 변경 메서드
    public void UpdateWeaponVisual(Sprite weaponSprite)
    {
        if (weaponRenderer != null) weaponRenderer.sprite = weaponSprite;
    }

    public void UpdateHelmetVisual(Sprite helmetSprite)
    {
        if (helmetRenderer != null) helmetRenderer.sprite = helmetSprite;
    }

    public void UpdateArmorVisual(Sprite armorSprite)
    {
        if (armorBodyRenderer != null) armorBodyRenderer.sprite = armorSprite;
    }
}