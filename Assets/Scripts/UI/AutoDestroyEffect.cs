using UnityEngine;
using UnityEngine.Pool;

// 기존 CritHitEffect 프리팹의 스크립트 참조와 지연 시간 설정을 유지한다.
[RequireComponent(typeof(ParticleSystem))]
public class AutoDestroyEffect : MonoBehaviour
{
    [SerializeField, Min(0f)] private float destroyDelay = 0.5f;

    private ParticleSystem particles;
    private float stoppedTime;
    private IObjectPool<AutoDestroyEffect> pool;

    internal void BindPool(IObjectPool<AutoDestroyEffect> owner)
    {
        pool = owner;
        particles = GetComponent<ParticleSystem>();
        foreach (ParticleSystem system in GetComponentsInChildren<ParticleSystem>(true))
        {
            ParticleSystem.MainModule main = system.main;
            main.playOnAwake = false;
            main.stopAction = ParticleSystemStopAction.None;
        }
    }

    internal void ResetForReuse()
    {
        stoppedTime = 0f;
        particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }

    internal void Play(Vector3 position)
    {
        transform.SetPositionAndRotation(position, Quaternion.identity);
        gameObject.SetActive(true);
        particles.Play(true);
    }

    private void Update()
    {
        if (pool == null || particles.IsAlive(true)) return;

        stoppedTime += Time.unscaledDeltaTime;
        if (stoppedTime >= destroyDelay)
            pool.Release(this);
    }
}
