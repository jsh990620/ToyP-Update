using UnityEngine;

public class SlashAutoDestroy : MonoBehaviour
{
    [SerializeField] private float maxLifeTime = 2.0f;

    private void Start()
    {
        // 시간이 지나면 메모리에서 제거
        Destroy(gameObject, maxLifeTime);
    }
}