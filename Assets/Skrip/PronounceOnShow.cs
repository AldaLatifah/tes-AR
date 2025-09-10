using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class PronounceOnShow : MonoBehaviour
{
    public AudioSource voiceSource;         // speaker
    public AudioClip pronunciationClip;     // file suara (apel.wav, dll)

    private void Reset() { EnsureAudioSource(); }
    private void Awake() { EnsureAudioSource(); }

    private void EnsureAudioSource()
    {
        if (voiceSource == null)
            voiceSource = GetComponent<AudioSource>() ?? gameObject.AddComponent<AudioSource>();

        voiceSource.playOnAwake = false;
        voiceSource.loop = false;
        voiceSource.spatialBlend = 0f; 
    }

    public void PlayPronunciation()
    {
        EnsureAudioSource();
        var clip = pronunciationClip != null ? pronunciationClip : voiceSource.clip;
        if (voiceSource != null && clip != null)
        {
            voiceSource.Stop();
            voiceSource.PlayOneShot(clip);
        }
    }

    public void StopPronunciation()
    {
        if (voiceSource != null) voiceSource.Stop();
    }
}
