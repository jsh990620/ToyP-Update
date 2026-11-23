using System.Collections;
using UnityEngine;

// 몬스터 프리팹에 붙이는 연출 전용 컴포넌트.
// HP / 공격력 / 공격 주기 / 사망 판정은 BattleManager가 담당한다.
public class MonsterAnimator : MonoBehaviour
{
    [Header("몬스터 프리팹 연결")]
    [SerializeField] private Animator animator;
    [SerializeField] private SpriteRenderer targetSprite;
    [SerializeField] private Transform effectVisualRoot; // 루트 이동 중 위치 초기화를 피하기 위한 자식 Visual
    [SerializeField] private string movingBool = "isMoving"; // Animator에 없으면 무시됨

    [Header("Animator가 없을 때의 기본 연출")]
    [SerializeField, Min(0f)] private float hitFlashDuration = 0.12f;
    [SerializeField, Min(0f)] private float attackBumpDuration = 0.10f;
    [SerializeField, Min(0f)] private float attackBumpDistance = 0.15f;

    // 사용자가 만든 Animator의 원래 파라미터 이름을 유지한다.
    private static readonly int IdleHash = Animator.StringToHash("isIdle");
    private static readonly int AttackHash = Animator.StringToHash("Attack");
    private static readonly int HitHash = Animator.StringToHash("Hit");
    private static readonly int DeadHash = Animator.StringToHash("Dead");

    private Coroutine effectRoutine;
    private Vector3 originalLocalPosition;
    private Color originalColor;
    private bool dead;

    private void Awake()
    {
        // Animator가 프리팹의 자식에 있어도 동작하도록 한다.
        if (animator == null)
        {
            // Animator가 루트/자식에 여러 개라면 Controller가 지정된 Animator 우선.
            foreach (Animator candidate in GetComponentsInChildren<Animator>(true))
            {
                if (animator == null) animator = candidate;
                if (candidate.runtimeAnimatorController != null)
                {
                    animator = candidate;
                    break;
                }
            }
        }
        if (targetSprite == null) targetSprite = GetComponentInChildren<SpriteRenderer>(true);

        if (effectVisualRoot == null && targetSprite != null && targetSprite.transform != transform)
            effectVisualRoot = targetSprite.transform;
        if (effectVisualRoot != null)
            originalLocalPosition = effectVisualRoot.localPosition;
        if (targetSprite != null) originalColor = targetSprite.color;
    }

    public void Idle(bool isIdle)
    {
        if (dead) return;
        SetBoolIfExists(IdleHash, isIdle);
    }

    public void Moving(bool moving)
    {
        if (dead) return;
        if (!string.IsNullOrWhiteSpace(movingBool))
            SetBoolIfExists(Animator.StringToHash(movingBool), moving);
        SetBoolIfExists(IdleHash, !moving);
    }

    public void Attack()
    {
        if (dead) return;

        // 피격 Trigger가 대기 중이면 해제 (사용자 원본의 처리 유지).
        if (HasParameter(HitHash, AnimatorControllerParameterType.Trigger))
            animator.ResetTrigger(HitHash);

        // 공격 애니메이션이 있으면 재생하고, 없으면 살짝 움찔하는 임시 연출.
        bool animated = SetTriggerIfExists(AttackHash);
        if (!animated) StartEffect(AttackBump());
    }

    public void Hit()
    {
        if (dead) return;

        SetTriggerIfExists(HitHash);
        StartEffect(FlashHit());
    }

    public void Dead()
    {
        if (dead) return;
        dead = true;
        StopEffect();
        RestoreVisual();
        SetBoolIfExists(IdleHash, false);

        bool animated = SetTriggerIfExists(DeadHash);
        if (!animated && targetSprite != null)
        {
            Color faded = originalColor;
            faded.a = 0.35f;
            targetSprite.color = faded;
        }
    }

    private bool HasParameter(int hash, AnimatorControllerParameterType type)
    {
        if (animator == null || animator.runtimeAnimatorController == null) return false;

        foreach (AnimatorControllerParameter p in animator.parameters)
        {
            if (p.nameHash == hash && p.type == type) return true;
        }
        return false;
    }

    private void SetBoolIfExists(int hash, bool value)
    {
        if (HasParameter(hash, AnimatorControllerParameterType.Bool))
            animator.SetBool(hash, value);
    }

    private bool SetTriggerIfExists(int hash)
    {
        if (!HasParameter(hash, AnimatorControllerParameterType.Trigger)) return false;
        animator.SetTrigger(hash);
        return true;
    }

    private void StartEffect(IEnumerator routine)
    {
        StopEffect();
        RestoreVisual();
        effectRoutine = StartCoroutine(routine);
    }

    private void StopEffect()
    {
        if (effectRoutine == null) return;
        StopCoroutine(effectRoutine);
        effectRoutine = null;
    }

    private void RestoreVisual()
    {
        if (effectVisualRoot != null) effectVisualRoot.localPosition = originalLocalPosition;
        if (targetSprite != null) targetSprite.color = originalColor;
    }

    private IEnumerator FlashHit()
    {
        if (targetSprite != null) targetSprite.color = Color.red;
        yield return new WaitForSeconds(hitFlashDuration);
        RestoreVisual();
        effectRoutine = null;
    }

    private IEnumerator AttackBump()
    {
        if (effectVisualRoot != null) effectVisualRoot.localPosition = originalLocalPosition + Vector3.left * attackBumpDistance;
        yield return new WaitForSeconds(attackBumpDuration);
        RestoreVisual();
        effectRoutine = null;
    }
}
