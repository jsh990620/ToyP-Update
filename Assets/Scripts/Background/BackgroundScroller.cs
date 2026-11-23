using UnityEngine;

public class BackgroundScroller : MonoBehaviour
{
    [Header("Scroll Settings")]
    [SerializeField] private float scrollSpeed = 4f;
    [SerializeField] private float loopDistance = 160f;

    private Vector3 startPos;
    private bool isScrolling;

    private void Awake()
    {
        startPos = transform.localPosition;
    }

    // PlayerController에서 호출하는 스크롤 제어 메서드
    public void SetScrolling(bool active)
    {
        isScrolling = active;
    }

    private void Update()
    {
        if (!isScrolling) return;

        // 플레이어가 왼쪽을 보므로 배경은 오른쪽(+X)으로 이동
        transform.localPosition += Vector3.right * scrollSpeed * Time.deltaTime;

        float movedDistance = transform.localPosition.x - startPos.x;
        if (movedDistance >= loopDistance)
        {
            Vector3 pos = transform.localPosition;
            pos.x -= loopDistance;
            transform.localPosition = pos;
        }
    }
}