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

    [Tooltip("배경 끝에서 암전을 시작할 여유 거리 (부모 좌표 단위)")]
    [SerializeField, Min(0f)] private float endMargin = 2f;
    private BackgroundManager manager;
    private bool hasStartPosition;
    private SpriteRenderer[] tiles;
    private Camera viewCamera;

    public void BindManager(BackgroundManager owner) => manager = owner;

    public void Rewind()
    {
        if (!hasStartPosition) return;
        var pos = transform.localPosition;
        pos.x = startPos.x;
        transform.localPosition = pos;
    }

    private Vector3 startPos;
    private BattleManager battleManager;
    private bool isScrolling;
    private float effectiveLoopDistance;
    private bool hasAutomaticTiles;

    private void Awake()
    {
        startPos = transform.localPosition;
        hasStartPosition = true;
        SetupSingleSpriteLoop();
        tiles = GetComponentsInChildren<SpriteRenderer>(true);
        viewCamera = Camera.main;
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

            float rawSpriteWidth = sr.drawMode == SpriteDrawMode.Simple ? sr.sprite.bounds.size.x : sr.size.x;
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
            hasAutomaticTiles = effectiveLoopDistance > 0.0001f;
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
        cloneSr.drawMode = source.drawMode;
        cloneSr.size = source.size;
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
        if (!isScrolling || (manager && manager.IsTransitioning)) return;
        float step = scrollSpeed * Time.deltaTime;
        if (step == 0f) return;
        if (hasAutomaticTiles)
        {
            // 좌우 복제본이 있으므로 타일 중심에서 반 폭 이내로 유지한다.
            var pos = transform.localPosition;
            float halfWidth = effectiveLoopDistance * 0.5f;
            float offset = pos.x - startPos.x + step;
            pos.x = startPos.x + Mathf.Repeat(offset + halfWidth, effectiveLoopDistance) - halfWidth;
            transform.localPosition = pos;
            return;
        }
        if (!manager)
        {
            // 단독 사용 중인 배경은 기존 타일 반복 방식 유지
            var pos = transform.localPosition;
            pos.x += step;
            if (effectiveLoopDistance > 0f && pos.x - startPos.x >= effectiveLoopDistance)
                pos.x = startPos.x + Mathf.Repeat(pos.x - startPos.x, effectiveLoopDistance);
            transform.localPosition = pos;
            return;
        }

        float distance = Mathf.Abs(transform.localPosition.x - startPos.x);
        float limit = effectiveLoopDistance > 0f ? effectiveLoopDistance : float.PositiveInfinity;
        // 실제 그림 가장자리가 카메라에 먼저 닿으면 그 거리를 사용한다.
        if (viewCamera && viewCamera.orthographic && tiles.Length > 0)
        {
            float left = float.PositiveInfinity, right = float.NegativeInfinity;
            foreach (var tile in tiles)
            {
                if (!tile || !tile.enabled || !tile.gameObject.activeInHierarchy || !tile.sprite) continue;
                left = Mathf.Min(left, tile.bounds.min.x);
                right = Mathf.Max(right, tile.bounds.max.x);
            }
            float axis = transform.parent ? transform.parent.TransformVector(Vector3.right).x : 1f;
            if (left <= right && Mathf.Abs(axis) > 0.0001f)
            {
                float halfView = viewCamera.orthographicSize * viewCamera.aspect;
                float center = viewCamera.transform.position.x;
                float remaining = step * axis > 0 ? center - halfView - left : right - center - halfView;
                limit = Mathf.Min(limit, distance + remaining / Mathf.Abs(axis));
            }
        }

        if (limit <= 0.001f) return;
        float threshold = limit - Mathf.Min(endMargin, limit * 0.5f);
        float advance = Mathf.Clamp(threshold - distance, 0f, Mathf.Abs(step));
        transform.localPosition += Vector3.right * (Mathf.Sign(step) * advance);
        if (distance + Mathf.Abs(step) >= threshold) manager.RequestLoop(this);
    }
}
