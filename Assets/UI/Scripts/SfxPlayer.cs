using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class SfxPlayer : MonoBehaviour
{
    static SfxPlayer instance;
    private AudioSource source;

    void Awake()
    {
        instance = this;
        source = GetComponent<AudioSource>();
    }

    public static void Play(AudioClip clip, float volume = 1f)
    {
        if (instance == null || clip == null) return;
        instance.source.PlayOneShot(clip, volume);
    }
}
