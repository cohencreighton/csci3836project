using UnityEngine;

public class TurretAudio : MonoBehaviour
{
    public static TurretAudio Instance;

    public AudioClip fireLoop;
    public AudioClip rotateLoop;
    public AudioClip fireTail;

    [Range(0f, 1f)] public float fireVolume = 0.5f;
    [Range(0f, 1f)] public float whirrVolume = 0.35f;
    [Range(0f, 1f)] public float tailVolume = 0.5f;

    public float spinUpTime = 0.4f;
    public float spinDownTime = 0.8f;
    public Vector2 whirrPitchRange = new Vector2(0.8f, 1.3f);

    [Range(0f, 1f)] public float panAmount = 0.4f;

    public AudioClip[] damageClips;
    [Range(0f, 1f)] public float damageVolume = 0.5f;
    public Vector2 damagePitchRange = new Vector2(0.95f, 1.05f);
    public float damageMinInterval = 0.1f;

    public AudioClip towerDeathClip;
    [Range(0f, 1f)] public float towerDeathVolume = 0.6f;

    AudioSource fireSource, whirrSource, tailSource, damageSource, deathSource;
    bool leftFiring, rightFiring, wasFiring;
    float spin, lastDamageTime;

    void Awake()
    {
        Instance = this;
        fireSource = MakeSource(fireLoop, true, fireVolume);
        whirrSource = MakeSource(rotateLoop, true, 0f);
        tailSource = MakeSource(fireTail, false, tailVolume);
        damageSource = MakeSource(null, false, 1f);
        deathSource = MakeSource(null, false, 1f);
    }

    AudioSource MakeSource(AudioClip clip, bool loop, float volume)
    {
        var s = gameObject.AddComponent<AudioSource>();
        s.clip = clip;
        s.loop = loop;
        s.volume = volume;
        s.playOnAwake = false;
        s.spatialBlend = 0f;
        return s;
    }


    public void SetLeftFiring(bool on)  { leftFiring = on;  Refresh(); }
    public void SetRightFiring(bool on) { rightFiring = on; Refresh(); }

    public void StopAll()
    {
        leftFiring = false;
        rightFiring = false;
        Refresh();
    }

    void Refresh()
    {
        bool firing = leftFiring || rightFiring;
        if (firing == wasFiring) return;
        wasFiring = firing;

        if (firing)
        {
            fireSource.volume = fireVolume * SettingsMenu.SfxVolume;
            fireSource.Play();
            if (!whirrSource.isPlaying) whirrSource.Play();
        }
        else
        {
            fireSource.Stop();
            tailSource.volume = tailVolume * SettingsMenu.SfxVolume;
            tailSource.Play();
        }
    }

    void Update()
    {
        float target = wasFiring ? 1f : 0f;
        float time = wasFiring ? spinUpTime : spinDownTime;
        spin = Mathf.MoveTowards(spin, target, Time.unscaledDeltaTime / time);

        whirrSource.pitch = Mathf.Lerp(whirrPitchRange.x, whirrPitchRange.y, spin);

        if (wasFiring) fireSource.volume = fireVolume * SettingsMenu.SfxVolume;   
        whirrSource.volume = spin * whirrVolume * SettingsMenu.SfxVolume;         

        // Lean left or right when only one turret is firing; centered when both are.
        float targetPan = ((rightFiring ? 1f : 0f) - (leftFiring ? 1f : 0f)) * panAmount;
        float newPan = Mathf.MoveTowards(fireSource.panStereo, targetPan, 4f * Time.unscaledDeltaTime);
        fireSource.panStereo = newPan;
        whirrSource.panStereo = newPan;

        if (!wasFiring && spin <= 0f && whirrSource.isPlaying)
            whirrSource.Stop();
    }

    public void PlayDamage()
    {
        if (damageClips == null || damageClips.Length == 0) return;
        if (Time.unscaledTime - lastDamageTime < damageMinInterval) return;
        lastDamageTime = Time.unscaledTime;

        damageSource.pitch = Random.Range(damagePitchRange.x, damagePitchRange.y);
        damageSource.PlayOneShot(damageClips[Random.Range(0, damageClips.Length)], damageVolume * SettingsMenu.SfxVolume);
    }

    public void PlayTowerDeath()
    {
    if (towerDeathClip == null) return;

    deathSource.pitch = 1f;
    deathSource.PlayOneShot(towerDeathClip, towerDeathVolume * SettingsMenu.SfxVolume);
    }
}