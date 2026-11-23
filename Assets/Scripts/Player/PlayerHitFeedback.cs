using System.Collections;
using TMPro;
using UnityEngine;

// 몬스터 공격 시 SPUM 파츠 점멸과 데미지 텍스트만 담당한다.
// 플레이어 HP를 직접 바꾸지 않는다. PlayerController와 동시에 사용해도 된다.
[DisallowMultipleComponent]
public class PlayerHitFeedback : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameManager gameManager;
    [SerializeField] private Transform spumVisualRoot;
    [SerializeField] private TextMeshProUGUI damageText; // 선택: Canvas의 텍스트를 연결

    [Header("Hit Effect")]
    [SerializeField] private Color flashColor = new Color(1f, 0.25f, 0.25f, 1f);
    [SerializeField, Min(0f)] private float flashDuration = 0.15f;
    [SerializeField, Min(0f)] private float damageTextDuration = 0.6f;

    private BattleManager battle;
    private SpriteRenderer[] sprites;
    private Color[] originalColors;
    private Coroutine flashCoroutine;
    private Coroutine damageTextCoroutine;
    private int previousHp;

    private void Start()
    {
        if (gameManager == null || gameManager.Battle == null || spumVisualRoot == null)
        {
            Debug.LogError("PlayerHitFeedback: GameManager와 SPUM Visual Root를 연결하세요.", this);
            enabled = false;
            return;
        }

        battle = gameManager.Battle;
        sprites = spumVisualRoot.GetComponentsInChildren<SpriteRenderer>(true);
        originalColors = new Color[sprites.Length];
        for (int i = 0; i < sprites.Length; i++)
            originalColors[i] = sprites[i].color;

        previousHp = battle.PlayerHp;
        if (damageText != null) damageText.gameObject.SetActive(false);

        battle.EnemyAttacked += OnEnemyAttacked;
        battle.EnemySpawned += OnEnemySpawned;
    }

    private void OnEnemyAttacked()
    {
        int hpNow = battle.PlayerHp;
        int damageTaken = Mathf.Max(0, previousHp - hpNow);
        previousHp = hpNow;
        if (damageTaken <= 0) return;

        if (flashCoroutine != null) StopCoroutine(flashCoroutine);
        RestoreSprites();
        flashCoroutine = StartCoroutine(FlashRoutine());

        if (damageText != null)
        {
            if (damageTextCoroutine != null) StopCoroutine(damageTextCoroutine);
            damageTextCoroutine = StartCoroutine(DamageTextRoutine(damageTaken));
        }
    }

    private void OnEnemySpawned(EnemySnapshot enemy)
    {
        // BattleManager가 사망 후 HP를 회복한 상태와 일치시키기 위해 갱신한다.
        previousHp = battle.PlayerHp;
        if (flashCoroutine != null)
        {
            StopCoroutine(flashCoroutine);
            flashCoroutine = null;
        }
        RestoreSprites();
    }

    private IEnumerator FlashRoutine()
    {
        for (int i = 0; i < sprites.Length; i++)
            if (sprites[i] != null) sprites[i].color = flashColor;

        yield return new WaitForSeconds(flashDuration);
        RestoreSprites();
        flashCoroutine = null;
    }

    private IEnumerator DamageTextRoutine(int damageTaken)
    {
        damageText.text = $"-{damageTaken:N0}";
        damageText.gameObject.SetActive(true);
        yield return new WaitForSeconds(damageTextDuration);
        damageText.gameObject.SetActive(false);
        damageTextCoroutine = null;
    }

    private void RestoreSprites()
    {
        if (sprites == null || originalColors == null) return;
        for (int i = 0; i < sprites.Length; i++)
            if (sprites[i] != null) sprites[i].color = originalColors[i];
    }

    private void OnDestroy()
    {
        if (battle != null)
        {
            battle.EnemyAttacked -= OnEnemyAttacked;
            battle.EnemySpawned -= OnEnemySpawned;
        }
        if (flashCoroutine != null) StopCoroutine(flashCoroutine);
        if (damageTextCoroutine != null) StopCoroutine(damageTextCoroutine);
        RestoreSprites();
    }
}
