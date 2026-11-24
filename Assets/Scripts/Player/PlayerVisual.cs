using UnityEngine;

public class PlayerVisual : MonoBehaviour
{
    [Header("SPUM Animator")]
    [SerializeField] private Animator animator;

    [Header("SPUM Equipment Parts (SpriteRenderer)")]
    [SerializeField] private SpriteRenderer weaponRenderer;
    [SerializeField] private SpriteRenderer helmetRenderer;
    [SerializeField] private SpriteRenderer armorBodyRenderer;

    [SerializeField] private SpriteRenderer armorLeftArmRenderer;
    [SerializeField] private SpriteRenderer armorRightArmRenderer;

    [SerializeField] private SpriteRenderer shieldRenderer;
    [SerializeField] private SpriteRenderer capeRenderer;

    private EquipmentManager equipment;
    private SPUMEquipmentVisual weapon;
    private SPUMEquipmentVisual armor;
    private SPUMEquipmentVisual shield;
    private SPUMEquipmentVisual helmet;
    private SPUMEquipmentVisual shoulders;
    private SPUMEquipmentVisual cape;
    private Sprite baseShield, baseCape;
    private Sprite baseWeapon, baseHelmet, baseBody, baseLeftArm, baseRightArm;

    public void InitializeEquipment(EquipmentManager manager)
    {
        if (equipment == null)
        {
            baseShield = shieldRenderer != null ? shieldRenderer.sprite : null;
            baseCape = capeRenderer != null ? capeRenderer.sprite : null;
            baseWeapon = weaponRenderer != null ? weaponRenderer.sprite : null;
            baseHelmet = helmetRenderer != null ? helmetRenderer.sprite : null;
            baseBody = armorBodyRenderer != null ? armorBodyRenderer.sprite : null;
            baseLeftArm = armorLeftArmRenderer != null ? armorLeftArmRenderer.sprite : null;
            baseRightArm = armorRightArmRenderer != null ? armorRightArmRenderer.sprite : null;
        }
        else equipment.Changed -= RefreshEquipment;

        equipment = manager;
        equipment.Changed += RefreshEquipment;
        RefreshEquipment();
    }

    private void OnDestroy()
    {
        if (equipment != null) equipment.Changed -= RefreshEquipment;
    }

    private SPUMEquipmentVisual GetVisual(EquipmentSlot slot)
    {
        var definition = equipment.GetDefinition(equipment.GetEquipped(slot));
        return definition != null ? definition.visual : null;
    }

    private void RefreshEquipment()
    {
        weapon = GetVisual(EquipmentSlot.Weapon);
        armor = GetVisual(EquipmentSlot.Armor);
        shield = GetVisual(EquipmentSlot.Shield);
        cape = GetVisual(EquipmentSlot.Cape);
        // 단독 장비가 없는 부위는 기존 세트 갑옷의 외형을 사용한다.
        var helmetItem = equipment.GetEquipped(EquipmentSlot.Helmet);
        var shoulderItem = equipment.GetEquipped(EquipmentSlot.Shoulders);
        helmet = helmetItem == null ? armor : equipment.GetDefinition(helmetItem).visual;
        shoulders = shoulderItem == null ? armor : equipment.GetDefinition(shoulderItem).visual;
        ApplyEquipment();
    }

    // SPUM 애니메이션 또는 부활 시 Rebind가 덮어쓴 장비 스프라이트를 복원한다.
    private void LateUpdate()
    {
        if (equipment != null) ApplyEquipment();
    }

    private void ApplyEquipment()
    {
        SetPart(shieldRenderer, shield != null ? shield.shieldSprite : null, baseShield);
        SetPart(capeRenderer, cape != null ? cape.capeSprite : null, baseCape);
        SetPart(weaponRenderer, weapon != null ? weapon.weaponSprite : null, baseWeapon);
        SetPart(helmetRenderer, helmet != null ? helmet.helmetSprite : null, baseHelmet);
        SetPart(armorBodyRenderer, armor != null ? armor.bodySprite : null, baseBody);
        SetPart(armorLeftArmRenderer, shoulders != null ? shoulders.leftArmSprite : null, baseLeftArm);
        SetPart(armorRightArmRenderer, shoulders != null ? shoulders.rightArmSprite : null, baseRightArm);
    }

    private static void SetPart(SpriteRenderer part, Sprite sprite, Sprite original)
    {
        Sprite desired = sprite != null ? sprite : original;
        if (part != null && part.sprite != desired) part.sprite = desired;
    }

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