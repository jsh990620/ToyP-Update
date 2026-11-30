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
    [Header("장비 해제 시 표시할 기본 몸통과 팔 (장비 전용 레이어면 None)")]
    [SerializeField] private Sprite unequippedBody;
    [SerializeField] private Sprite unequippedLeftArm;
    [SerializeField] private Sprite unequippedRightArm;

    [Header("기본 오른손 검 (비워 두면 프리팹의 무기 스프라이트 사용)")]
    [SerializeField] private Sprite defaultWeaponSprite;

    private void Awake()
    {
        if (defaultWeaponSprite == null && weaponRenderer != null)
            defaultWeaponSprite = weaponRenderer.sprite;
    }

    public void InitializeEquipment(EquipmentManager manager)
    {
        if (equipment != null) equipment.Changed -= RefreshEquipment;
        equipment = manager;
        if (equipment == null) return;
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
        helmet = GetVisual(EquipmentSlot.Helmet);
        shoulders = GetVisual(EquipmentSlot.Shoulders);
        ApplyEquipment();
    }

    // SPUM 애니메이션 또는 부활 시 Rebind가 덮어쓴 장비 스프라이트를 복원한다.
    private void LateUpdate()
    {
        if (equipment != null) ApplyEquipment();
    }

    private void ApplyEquipment()
    {
        SetPart(shieldRenderer, shield != null ? shield.shieldSprite : null);
        SetPart(capeRenderer, cape != null ? cape.capeSprite : null);
        SetPart(weaponRenderer, weapon != null ? weapon.weaponSprite : null, defaultWeaponSprite);
        SetPart(helmetRenderer, helmet != null ? helmet.helmetSprite : null);
        SetPart(armorBodyRenderer, armor != null ? armor.bodySprite : null, unequippedBody);
        SetPart(armorLeftArmRenderer, shoulders != null ? shoulders.leftArmSprite : null, unequippedLeftArm);
        SetPart(armorRightArmRenderer, shoulders != null ? shoulders.rightArmSprite : null, unequippedRightArm);
    }

    private static void SetPart(SpriteRenderer part, Sprite sprite, Sprite original = null)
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