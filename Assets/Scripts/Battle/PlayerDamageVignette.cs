using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

[DisallowMultipleComponent]
[RequireComponent(typeof(Camera))]
public class PlayerDamageVignette : MonoBehaviour
{
    [SerializeField] private BattleManager battle;
    [SerializeField] private Color tint = new Color(0.68f, 0.04f, 0.05f);
    [SerializeField, Range(0f, 1f)] private float peakIntensity = 0.38f;
    [SerializeField, Min(0.01f)] private float duration = 0.28f;

    private Volume volume;
    private VolumeProfile profile;
    private Vignette vignette;
    private float timeRemaining;

    private void Awake()
    {
        profile = ScriptableObject.CreateInstance<VolumeProfile>();
        vignette = profile.Add<Vignette>();
        vignette.color.Override(tint);
        vignette.intensity.Override(peakIntensity);
        vignette.smoothness.Override(0.45f);

        volume = gameObject.AddComponent<Volume>();
        volume.isGlobal = true;
        volume.priority = 10f;
        volume.weight = 0f;
        volume.sharedProfile = profile;
    }

    private void OnEnable()
    {
        if (battle != null) battle.PlayerDamaged += OnPlayerDamaged;
    }

    private void OnDisable()
    {
        if (battle != null) battle.PlayerDamaged -= OnPlayerDamaged;
        timeRemaining = 0f;
        if (volume != null) volume.weight = 0f;
    }

    private void OnPlayerDamaged(int _)
    {
        timeRemaining = duration;
        volume.weight = 1f;
    }

    private void Update()
    {
        if (timeRemaining <= 0f) return;

        timeRemaining = Mathf.Max(0f, timeRemaining - Time.unscaledDeltaTime);
        volume.weight = Mathf.SmoothStep(0f, 1f, timeRemaining / duration);
    }

    private void OnDestroy()
    {
        if (volume != null)
        {
            volume.sharedProfile = null;
            Destroy(volume);
        }

        if (vignette != null) Destroy(vignette);
        if (profile != null) Destroy(profile);
    }
}
