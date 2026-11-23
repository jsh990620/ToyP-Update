using System.Collections;
using UnityEngine;

// 몬스터 프리팹 루트에 붙입니다. Collider/Rigidbody 없이도 연출됩니다.
// Animator는 선택이며, 비워두면 색상 변화/움찔 효과로 표현합니다.
public class EnemyView : MonoBehaviour
{
    [SerializeField] private SpriteRenderer targetSprite;
    [SerializeField] private Animator animator;
    [SerializeField] private string attackTrigger = "";
    [SerializeField] private string hitTrigger = "";
    [SerializeField] private string deathTrigger = "";

    private Color initialColor;
    private Vector3 initialLocalPosition;
    private Coroutine effectRoutine;
    private bool dead;

    private void Awake()
    {
        if (targetSprite == null) targetSprite = GetComponentInChildren<SpriteRenderer>(true);
        if (animator == null) animator = GetComponentInChildren<Animator>(true);
        if (targetSprite != null) initialColor = targetSprite.color;
        initialLocalPosition = transform.localPosition;
    }

    public void PlayHit()
    {
        if (dead) return;
        TrySetTrigger(hitTrigger);
        if (effectRoutine != null) StopCoroutine(effectRoutine);
        transform.localPosition = initialLocalPosition;
        if (targetSprite != null) targetSprite.color = initialColor;
        effectRoutine = StartCoroutine(FlashHit());
    }

    public void PlayAttack()
    {
        if (dead) return;
        TrySetTrigger(attackTrigger);
        if (effectRoutine != null) StopCoroutine(effectRoutine);
        transform.localPosition = initialLocalPosition;
        if (targetSprite != null) targetSprite.color = initialColor;
        effectRoutine = StartCoroutine(BumpAttack());
    }

    public void PlayDeath()
    {
        if (dead) return;
        dead = true;
        if (effectRoutine != null) StopCoroutine(effectRoutine);
        transform.localPosition = initialLocalPosition;
        TrySetTrigger(deathTrigger);
        if (targetSprite != null)
        {
            Color c = initialColor;
            c.a = 0.35f;
            targetSprite.color = c;
        }
    }

    private IEnumerator FlashHit()
    {
        if (targetSprite != null) targetSprite.color = Color.red;
        yield return new WaitForSeconds(0.12f);
        if (targetSprite != null) targetSprite.color = initialColor;
        effectRoutine = null;
    }

    private IEnumerator BumpAttack()
    {
        transform.localPosition = initialLocalPosition + Vector3.left * 0.15f;
        yield return new WaitForSeconds(0.10f);
        transform.localPosition = initialLocalPosition;
        effectRoutine = null;
    }

    private void TrySetTrigger(string parameter)
    {
        if (animator == null || string.IsNullOrWhiteSpace(parameter)) return;
        foreach (AnimatorControllerParameter p in animator.parameters)
        {
            if (p.name == parameter && p.type == AnimatorControllerParameterType.Trigger)
            {
                animator.SetTrigger(parameter);
                return;
            }
        }
    }
}
