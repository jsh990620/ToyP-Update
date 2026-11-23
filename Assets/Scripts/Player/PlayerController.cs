using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerVisual playerVisual;
    [SerializeField] private GameManager gameManager;

    [Header("Movement Settings (다음 적 등장 시 달리기 연출)")]
    [SerializeField] private float runDuration = 0.4f; // 적이 바뀔 때 달리는 모션 유지 시간

    private BattleManager battleManager;
    private Coroutine runRoutine;

    public PlayerVisual Visual => playerVisual;

    private void Start()
    {
        if (gameManager == null)
        {
            Debug.LogWarning("PlayerController: GameManager가 연결되지 않았습니다.");
            return;
        }

        // 1. BattleManager 이벤트 구독
        battleManager = gameManager.Battle;
        if (battleManager != null)
        {
            battleManager.PlayerAttacked += HandlePlayerAttacked;
            battleManager.EnemyAttacked += HandleEnemyAttacked;
            battleManager.EnemySpawned += HandleEnemySpawned;
        }

        // 2. EquipmentManager 장비 변경 시 외형 갱신 구독
        if (gameManager.Equipment != null)
        {
            // 팀원의 EquipmentManager 이벤트 이름에 맞춰 주석 해제 후 연결
            // gameManager.Equipment.Changed += RefreshVisuals;
            RefreshVisuals();
        }
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            playerVisual.Attack();
        }
    }

    private void OnDestroy()
    {
        if (battleManager != null)
        {
            battleManager.PlayerAttacked -= HandlePlayerAttacked;
            battleManager.EnemyAttacked -= HandleEnemyAttacked;
            battleManager.EnemySpawned -= HandleEnemySpawned;
        }
    }

    // BattleManager에서 플레이어가 공격 계산을 수행할 때마다 자동 호출
    private void HandlePlayerAttacked()
    {
        if (playerVisual != null)
        {
            playerVisual.Attack();
        }
    }

    // BattleManager에서 몬스터가 플레이어를 공격할 때마다 자동 호출
    private void HandleEnemyAttacked()
    {
        if (playerVisual == null) return;

        // 피격 애니메이션 재생
        playerVisual.Hit();

        // 체력이 0 이하로 떨어졌을 때 사망 연출 (BattleManager에서 즉시 부활하므로 짧게 표시)
        if (battleManager != null && battleManager.PlayerHp <= 0)
        {
            playerVisual.Die();
        }
    }

    // 새로운 몬스터가 스폰될 때 다음 몬스터로 달려가는 방치형 연출
    private void HandleEnemySpawned(EnemySnapshot newEnemy)
    {
        if (playerVisual == null) return;

        // 사망 상태였다면 부활 처리
        playerVisual.Revive();

        if (runRoutine != null) StopCoroutine(runRoutine);
        runRoutine = StartCoroutine(RunToNextEnemyRoutine());
    }

    private IEnumerator RunToNextEnemyRoutine()
    {
        playerVisual.Run();
        yield return new WaitForSeconds(runDuration);
        playerVisual.Idle();
        runRoutine = null;
    }

    public void RefreshVisuals()
    {
        if (gameManager == null || gameManager.Equipment == null || playerVisual == null) return;
        // 장비 외형 갱신 연결부
    }
}