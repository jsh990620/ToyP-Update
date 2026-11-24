using UnityEngine;

/// <summary>
/// 지정한 맵 오브젝트가 켜져 있을 때만 눈 오브젝트를 켭니다.
/// 항상 켜져 있는 오브젝트(예: Main Camera 아래의 빈 오브젝트)에 붙이세요.
/// </summary>
public class SnowMapToggle : MonoBehaviour
{
    [Tooltip("눈이 내릴 맵 오브젝트 (눈맵 Background)")]
    public GameObject snowMap;

    [Tooltip("켜고 끌 눈 오브젝트 (SnowScroller가 붙은 오브젝트)")]
    public GameObject snow;

    void Update()
    {
        if (snowMap == null || snow == null) return;

        bool shouldShow = snowMap.activeInHierarchy;
        if (snow.activeSelf != shouldShow)
            snow.SetActive(shouldShow);
    }
}
