using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

[System.Serializable]
public struct SceneMusic
{
    public int sceneIndex;
    public AudioClip clip;
}
public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance { get; private set; }

    [SerializeField] AudioClip defaultMusic;
    [SerializeField, Range(0f, 1f)] float musicVolume = 0.6f;
    [SerializeField, Range(0f, 1f)] float sfxVolume = 1f;
    [SerializeField] float fadeTime = 1.5f;

    [SerializeField] public AudioClip starSound;
    public float MusicVolume => musicVolume;
    public float SfxVolume => sfxVolume;
    public void SetSfxVolume(float v) => sfxVolume = Mathf.Clamp01(v);

    AudioSource a, b, sfx;      // two sources so tracks can crossfade
    AudioSource active;
    Coroutine fade;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }

        musicVolume = PlayerPrefs.GetFloat("musicVol", musicVolume);
        sfxVolume = PlayerPrefs.GetFloat("sfxVol", sfxVolume);

        Instance = this;
        DontDestroyOnLoad(gameObject);

        a = NewSource(true);
        b = NewSource(true);
        sfx = NewSource(false);
        sfx.volume = 1f;
        active = a;
    }

    void Start()
    {
        if (defaultMusic != null) Play(defaultMusic);
    }

    AudioSource NewSource(bool loop)
    {
        var s = gameObject.AddComponent<AudioSource>();
        s.playOnAwake = false;
        s.loop = loop;
        s.volume = 0f;
        return s;
    }

    public void Play(AudioClip clip)
    {
        if (clip == null || (active.clip == clip && active.isPlaying)) return;

        var from = active;
        var to = (active == a) ? b : a;
        to.clip = clip;
        to.volume = 0f;
        to.Play();
        active = to;

        if (fade != null) StopCoroutine(fade);
        fade = StartCoroutine(Crossfade(from, to));
    }

    public void Stop()
    {
        if (fade != null) StopCoroutine(fade);
        fade = StartCoroutine(Crossfade(active, null));
    }

    public void SetMusicVolume(float v)
    {
        musicVolume = Mathf.Clamp01(v);
        if (active.isPlaying) active.volume = musicVolume;
    }

    public void PlaySFX(AudioClip clip, float volume = 1f, float pitch = 1f)
    {
        if (clip == null) return;
        sfx.pitch = pitch;
        sfx.PlayOneShot(clip, volume * sfxVolume);
    }

    IEnumerator Crossfade(AudioSource from, AudioSource to)
    {
        float fromStart = from != null ? from.volume : 0f;
        for (float t = 0; t < fadeTime; t += Time.unscaledDeltaTime)
        {
            float k = t / fadeTime;
            if (from != null) from.volume = Mathf.Lerp(fromStart, 0f, k);
            if (to != null) to.volume = Mathf.Lerp(0f, musicVolume, k);
            yield return null;
        }
        if (from != null) { from.volume = 0f; from.Stop(); }
        if (to != null) to.volume = musicVolume;
    }

}