
using UnityEngine;

[DisallowMultipleComponent]
public class BackgroundScroller : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameManager gameManager;

    [Header("Scroll Settings")]
    [SerializeField] private float scrollSpeed = 4f;
    [SerializeField] private float loopDistance = 160f;

    private Vector3 startPos;
    private BattleManager battleManager;
    private bool isScrolling;

    private void Awake()
    {
        startPos = transform.localPosition;
    }

    private void Start()
    {
        // 프리팹에서 GameManager를 연결하지 않아도
        // 씬에서 한 번 찾아서 사용
        if (gameManager == null)
            gameManager = FindFirstObjectByType<GameManager>();

        if (gameManager == null || gameManager.Battle == null)
        {
            Debug.LogError(
                "BackgroundScroller: GameManager 또는 BattleManager가 없습니다.",
                this
            );
            enabled = false;
            return;
        }

        battleManager = gameManager.Battle;

        Subscribe();

        // 게임 시작 시 첫 몬스터는 이미 생성되어 있을 수 있음
        RefreshScrolling();
    }

    private void OnEnable()
    {
        if (battleManager == null) return;

        Subscribe();
        RefreshScrolling();
    }

    private void OnDisable()
    {
        Unsubscribe();
        isScrolling = false;
    }

    private void Subscribe()
    {
        if (battleManager == null) return;

        Unsubscribe();

        battleManager.EnemySpawned += OnEnemySpawned;
        battleManager.CombatStarted += OnCombatStarted;
    }

    private void Unsubscribe()
    {
        if (battleManager == null) return;

        battleManager.EnemySpawned -= OnEnemySpawned;
        battleManager.CombatStarted -= OnCombatStarted;
    }

    // 몬스터가 등장하면 배경 이동 시작
    private void OnEnemySpawned(EnemySnapshot enemy)
    {
        SetScrolling(enemy != null);
    }

    // 몬스터가 플레이어 앞에 도착하면 배경 정지
    private void OnCombatStarted()
    {
        SetScrolling(false);
    }

    private void RefreshScrolling()
    {
        if (battleManager == null) return;

        bool approaching =
            battleManager.CurrentEnemy != null &&
            !battleManager.IsCombatActive;

        SetScrolling(approaching);
    }

    public void SetScrolling(bool active)
    {
        isScrolling = active;
    }

    private void Update()
    {
        if (!isScrolling) return;

        // 배경을 왼쪽 → 오른쪽으로 이동
        transform.localPosition +=
            Vector3.right * scrollSpeed * Time.deltaTime;

        float movedDistance =
            transform.localPosition.x - startPos.x;

        // 기존 반복 이동 기능 유지
        if (loopDistance > 0f &&
            movedDistance >= loopDistance)
        {
            Vector3 pos = transform.localPosition;
            pos.x = startPos.x +
                Mathf.Repeat(movedDistance, loopDistance);

            transform.localPosition = pos;
        }
    }
}
