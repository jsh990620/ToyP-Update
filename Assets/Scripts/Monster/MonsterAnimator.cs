using UnityEngine;

[RequireComponent(typeof(Animator))]
public class MonsterAnimator : MonoBehaviour
{
    private Animator animator;

    private static readonly int IdleHash = Animator.StringToHash("isIdle");
    private static readonly int AttackHash = Animator.StringToHash("Attack");
    private static readonly int HitHash = Animator.StringToHash("Hit");
    private static readonly int DeadHash = Animator.StringToHash("Dead");

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    public void Idle(bool isIdle)
    {
        animator.SetBool(IdleHash, isIdle);
    }

    public void Attack()
    {
        animator.ResetTrigger(HitHash);
        animator.SetTrigger(AttackHash);
    }

    public void Hit()
    {
        animator.SetTrigger(HitHash);
    }

    public void Dead()
    {
        animator.SetBool(IdleHash, false);
        animator.SetTrigger(DeadHash);
    }
}