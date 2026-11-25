using UnityEngine;

public class SlashProjectile : MonoBehaviour
{
    [Header("이동 및 방향 설정")]
    [SerializeField] private float moveSpeed = 12f;                  // 날아가는 속도
    [SerializeField] private Vector2 moveDirection = Vector2.left;   // 왼쪽(몬스터 방향)으로 이동
    [SerializeField] private bool flipDirectionX = true;             // 기본 이미지가 오른쪽을 볼 때 체크
    [SerializeField] private Vector3 spawnOffset = new Vector3(-0.6f, 0.3f, 0f); // 캐릭터 앞쪽 시작 위치 보정

    private void Start()
    {
        // 1. 캐릭터 몸통 정중앙이 아니라 칼 앞쪽에서 나가도록 위치 보정
        transform.position += spawnOffset;

        // 2. 좌우 반전 (오른쪽 보던 검기를 왼쪽 몬스터 방향으로 뒤집음)
        if (flipDirectionX)
        {
            Vector3 scale = transform.localScale;
            scale.x = -Mathf.Abs(scale.x);
            transform.localScale = scale;
        }
    }

    private void Update()
    {
        // 매 프레임 왼쪽(몬스터 방향)으로 전진
        transform.Translate(moveDirection.normalized * moveSpeed * Time.deltaTime, Space.World);
    }
}