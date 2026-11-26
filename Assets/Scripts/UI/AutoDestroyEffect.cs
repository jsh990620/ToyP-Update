using UnityEngine;
using System.Collections;

// 파티클 시스템이 붙어 있는 오브젝트에 추가하여, 
// 재생이 끝난 후 일정 시간 뒤에 자동으로 오브젝트를 파괴합니다.
[RequireComponent(typeof(ParticleSystem))]
public class AutoDestroyEffect : MonoBehaviour
{
    [Header("설정")]
    [SerializeField, Tooltip("파티클 시스템 재생이 완전히 멈춘 후 몇 초 뒤에 오브젝트를 파괴할지 결정합니다.")]
    private float destroyDelay = 0.5f; // 파티클 Duration(0.25s)보다 약간 길게 설정

    private ParticleSystem ps;
    private bool isShuttingDown;

    private void Awake()
    {
        // 컴포넌트 참조 캐싱
        ps = GetComponent<ParticleSystem>();
    }

    private void Update()
    {
        // 파티클 시스템이 멈췄는지 확인합니다.
        // 파티클이 살아있거나 아직 재생 중이면 아무것도 하지 않습니다.
        if (ps == null || ps.IsAlive(true) || isShuttingDown)
        {
            return;
        }

        // 파티클 시스템이 더 이상 입자를 생성하지 않고, 모든 입자가 사라졌다면 파괴 코루틴을 시작합니다.
        isShuttingDown = true;
        StartCoroutine(DestroyAfterDelayRoutine());
    }

    private IEnumerator DestroyAfterDelayRoutine()
    {
        // 남은 잔여 시간(destroyDelay) 동안 기다립니다.
        // 이렇게 하면 파티클이 완전히 사라진 직후가 아니라 약간의 여유를 두고 오브젝트가 파괴되어 더 자연스럽습니다.
        yield return new WaitForSecondsRealtime(destroyDelay);

        // 게임 오브젝트를 씬에서 제거합니다.
        Destroy(gameObject);
    }
}