using UnityEngine;

public class EnemyHitAudio : MonoBehaviour
{
    public static EnemyHitAudio Instance;

    [SerializeField] private AudioClip[] enemyHitClips;
    [SerializeField, Range(0f, 1f)] private float enemyHitVolume = 0.3f;
    [SerializeField] private Vector2 enemyPitchRange = new Vector2(1.0f, 1.05f);
    [SerializeField] private float enemyMinInterval = 0.04f;

    private AudioSource enemyHitAudioSource;
    private float lastEnemyPlayTime;
    
    public float BaseVolume => enemyHitVolume;

    private void Awake()
    {
        Instance = this;
        enemyHitAudioSource = MakeSource();
    }

    private AudioSource MakeSource()
    {
        var s = gameObject.AddComponent<AudioSource>();
        s.playOnAwake = false;
        s.spatialBlend = 0f;
        return s;
    }

    public void PlayEnemyHit()
    {
        if (enemyHitClips == null || enemyHitClips.Length == 0) return;
        if (Time.time - lastEnemyPlayTime < enemyMinInterval) return;
        lastEnemyPlayTime = Time.time;

        enemyHitAudioSource.pitch = Random.Range(enemyPitchRange.x, enemyPitchRange.y);
        enemyHitAudioSource.PlayOneShot(
            enemyHitClips[Random.Range(0, enemyHitClips.Length)], enemyHitVolume * SettingsMenu.SfxVolume);
    }

}