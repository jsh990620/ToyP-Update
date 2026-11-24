using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(AudioSource))]
public class BGMManager : MonoBehaviour
{
    [SerializeField] private AudioClip titleBGM;
    [SerializeField] private AudioClip gameBGM;
    [SerializeField, Range(0f, 1f)] private float volume = 0.35f;

    private AudioSource source;

    private void Awake()
    {
        source = GetComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = true;
        source.spatialBlend = 0f;
        source.volume = volume;
    }

    public void PlayTitleBGM()
    {
        Play(titleBGM);
    }

    public void PlayGameBGM()
    {
        Play(gameBGM);
    }

    private void Play(AudioClip clip)
    {
        if (clip == null) return;
        if (source.clip == clip && source.isPlaying) return;

        source.Stop();
        source.clip = clip;
        source.Play();
    }

    public void SetVolume(float value)
    {
        volume = Mathf.Clamp01(value);
        source.volume = volume;
    }
}
