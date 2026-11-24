using UnityEngine;

[DisallowMultipleComponent]
public class BackgroundScroller : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameManager gameManager;

    [Header("Scroll Settings")]
    [SerializeField] private float scrollSpeed = 4f;
    [SerializeField] private float loopDistance = 160f;

    [Header("단일 스프라이트 자동 루프 (눈 맵 등 1장짜리 배경용)")]
    [SerializeField] private bool autoTileSingleSprite = true;

    [Tooltip("카메라를 못 찾을 때 좌우에 만들 복제본 개수")]
    [SerializeField] private int fallbackCloneCount = 2;

    // 예전 코드 호환용(인스펙터 값 유지). 지금은 사용하지 않음.
    public float width = 20.48f;

    private Vector3 startPos;
    private BattleManager battleManager;
    private bool isScrolling;
    private float effectiveLoopDistance;

    private void Awake()
    {
        startPos = transform.localPosition;
        SetupSingleSpriteLoop();
    }

    private void SetupSingleSpriteLoop()
    {
        effectiveLoopDistance = loopDistance;

        if (!autoTileSingleSprite) return;

        SpriteRenderer[] renderers = GetComponentsInChildren<SpriteRenderer>(true);
        if (renderers.Length == 0) return;

        // 1) 이미지가 1장만 있는 경우: 좌우에 복제본을 붙여서 화면을 빈틈없이 채움
        if (renderers.Length == 1)
        {
            SpriteRenderer sr = renderers[0];
            if (sr.sprite == null) return;

            float rawSpriteWidth = sr.sprite.bounds.size.x;
            if (rawSpriteWidth <= 0.01f) return;

            bool isOnRoot = (sr.transform == transform);
            float widthInThisLocal = isOnRoot
                ? rawSpriteWidth
                : rawSpriteWidth * Mathf.Abs(sr.transform.localScale.x);

            // 화면 폭(월드 유닛) 기준으로 필요한 복제본 수 계산
            float tileWorldWidth = widthInThisLocal * Mathf.Abs(transform.lossyScale.x);
            int cloneCount = fallbackCloneCount;
            Camera cam = Camera.main;
            if (cam != null && cam.orthographic && tileWorldWidth > 0.01f)
            {
                float viewWidth = cam.orthographicSize * 2f * cam.aspect;
                cloneCount = Mathf.CeilToInt(viewWidth / (tileWorldWidth * 2f) + 0.5f);
            }
            cloneCount = Mathf.Max(1, cloneCount);

            for (int i = 1; i <= cloneCount; i++)
            {
                CreateClone(sr, isOnRoot, -i * widthInThisLocal, "_LeftClone" + i);
                CreateClone(sr, isOnRoot, +i * widthInThisLocal, "_RightClone" + i);
            }

            // 실제 이동(transform.localPosition)은 부모 기준이므로 transform.localScale.x 반영
            effectiveLoopDistance = widthInThisLocal * Mathf.Abs(transform.localScale.x);
        }
        // 2) 수동으로 2장을 이미 이어 붙여둔 경우: 두 이미지 간격만큼 자동 루프
        else if (renderers.Length == 2)
        {
            float gap = Mathf.Abs(renderers[1].transform.localPosition.x - renderers[0].transform.localPosition.x);
            if (gap > 0.1f)
            {
                effectiveLoopDistance = gap * Mathf.Abs(transform.localScale.x);
            }
        }
    }

    private void CreateClone(SpriteRenderer source, bool isOnRoot, float offsetX, string suffix)
    {
        GameObject clone = new GameObject(source.gameObject.name + suffix);
        clone.transform.SetParent(transform, false);

        if (isOnRoot)
        {
            clone.transform.localPosition = new Vector3(offsetX, 0f, 0f);
            clone.transform.localRotation = Quaternion.identity;
            clone.transform.localScale = Vector3.one;
        }
        else
        {
            clone.transform.localPosition = source.transform.localPosition + new Vector3(offsetX, 0f, 0f);
            clone.transform.localRotation = source.transform.localRotation;
            clone.transform.localScale = source.transform.localScale;
        }

        SpriteRenderer cloneSr = clone.AddComponent<SpriteRenderer>();
        cloneSr.sprite = source.sprite;
        cloneSr.color = source.color;
        cloneSr.sharedMaterial = source.sharedMaterial;
        cloneSr.sortingLayerID = source.sortingLayerID;
        cloneSr.sortingOrder = source.sortingOrder;
        cloneSr.flipX = source.flipX;
        cloneSr.flipY = source.flipY;
    }

    private void Start()
    {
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

    private void OnEnemySpawned(EnemySnapshot enemy)
    {
        SetScrolling(enemy != null);
    }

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

        transform.localPosition +=
            Vector3.right * scrollSpeed * Time.deltaTime;

        float movedDistance =
            transform.localPosition.x - startPos.x;

        if (effectiveLoopDistance > 0f &&
            movedDistance >= effectiveLoopDistance)
        {
            Vector3 pos = transform.localPosition;
            pos.x = startPos.x +
                Mathf.Repeat(movedDistance, effectiveLoopDistance);

            transform.localPosition = pos;
        }
    }
}
