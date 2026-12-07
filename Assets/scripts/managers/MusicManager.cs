using System.Collections;
using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance;

    [SerializeField] private AudioClip music;
    [SerializeField] private float fadeTime = 1f;

    private AudioSource source;
    private Coroutine routine;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0f;
        source.volume = 0f;
        source.loop = true;
        source.ignoreListenerPause = true;
    }

    private void Update()
    {
        if (routine == null && source.isPlaying)
            source.volume = SettingsMenu.MusicVolume;
    }

    public void PlayMenu() => Play(music);
    public void PlayGameOver() => Play(music);
    public void Stop() => Play(null);

    private void Play(AudioClip clip)
    {
        if (clip != null && source.clip == clip && source.isPlaying) return;

        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(Crossfade(clip));
    }

    private IEnumerator Crossfade(AudioClip clip)
    {
        float startVolume = source.volume;
        for (float t = 0f; t < fadeTime && source.isPlaying; t += Time.unscaledDeltaTime)
        {
            source.volume = Mathf.Lerp(startVolume, 0f, t / fadeTime);
            yield return null;
        }

        source.Stop();
        source.clip = clip;

        if (clip != null)
        {
            source.volume = 0f;
            source.Play();

            for (float t = 0f; t < fadeTime; t += Time.unscaledDeltaTime)
            {
                source.volume = Mathf.Lerp(0f, SettingsMenu.MusicVolume, t / fadeTime);
                yield return null;
            }
            source.volume = SettingsMenu.MusicVolume;
        }

        routine = null;
    }
}