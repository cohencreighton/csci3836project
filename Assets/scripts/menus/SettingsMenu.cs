using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SettingsMenu : MonoBehaviour
{
    public static bool IsOpen { get; private set; }

    private static float? musicLevel, sfxLevel;
    public static float MusicVolume => (musicLevel ??= PlayerPrefs.GetFloat("musicVolume", 0.2f));
    public static float SfxVolume   => (sfxLevel   ??= PlayerPrefs.GetFloat("sfxVolume", 0.5f));

    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private Button restartButton;

    [SerializeField] private AudioClip previewClip;   

    private AudioSource previewSource;
    private float previousTimeScale = 1f;
    private float lastPreviewTime;

    private void Start()
    {
        IsOpen = false;
        settingsPanel.SetActive(false);

        previewSource = gameObject.AddComponent<AudioSource>();
        previewSource.playOnAwake = false;
        previewSource.spatialBlend = 0f;
        previewSource.ignoreListenerPause = true;

        if (musicSlider != null)
        {
            musicSlider.SetValueWithoutNotify(MusicVolume);
            musicSlider.onValueChanged.AddListener(v =>
            {
                musicLevel = v;
                PlayerPrefs.SetFloat("musicVolume", v);
            });
        }

        if (sfxSlider != null)
        {
            sfxSlider.SetValueWithoutNotify(SfxVolume);
            sfxSlider.onValueChanged.AddListener(v =>
            {
                sfxLevel = v;
                PlayerPrefs.SetFloat("sfxVolume", v);
                PlayPreview();
            });
        }

        if (resumeButton != null) resumeButton.onClick.AddListener(Close);
        if (quitButton != null) quitButton.onClick.AddListener(QuitGame);
        if (restartButton != null) restartButton.onClick.AddListener(RestartGame);
    }

    private void Update()
    {
    if (IsOpen && Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
    {
        var data = new UnityEngine.EventSystems.PointerEventData(UnityEngine.EventSystems.EventSystem.current)
        {
            position = Mouse.current.position.ReadValue()
        };
        var results = new System.Collections.Generic.List<UnityEngine.EventSystems.RaycastResult>();
        UnityEngine.EventSystems.EventSystem.current.RaycastAll(data, results);

        Debug.Log("Click hit " + results.Count + " objects");
        foreach (var r in results)
            Debug.Log("Under pointer: " + r.gameObject.name);
    }
        if (Keyboard.current == null) return;
        if (!Keyboard.current.escapeKey.wasPressedThisFrame) return;

        Toggle();
    }

    private void PlayPreview()
    {
        if (previewClip == null) return;
        if (Time.unscaledTime - lastPreviewTime < 0.15f) return;
        lastPreviewTime = Time.unscaledTime;
        
        float baseVolume = EnemyHitAudio.Instance != null ? EnemyHitAudio.Instance.BaseVolume : 0.3f;
        previewSource.PlayOneShot(previewClip, baseVolume * SfxVolume);
    }

    public void Toggle()
    {
        if (IsOpen) Close();
        else Open();
    }

    public void Open()
    {
        IsOpen = true;
        settingsPanel.SetActive(true);
        previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;
        AudioListener.pause = true;
        MusicManager.Instance?.PlayMenu();
    }

    public void Close()
    {
        IsOpen = false;
        settingsPanel.SetActive(false);
        Time.timeScale = previousTimeScale;
        AudioListener.pause = false;
        MusicManager.Instance?.Stop();
    }

    public void RestartGame()
    {
        IsOpen = false;
        Time.timeScale = 1f;
        AudioListener.pause = false;

        EnemySpawner.skipTutorial = true;

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        Application.Quit();

        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }

    private void OnDestroy()
    {
        AudioListener.pause = false;
        if (IsOpen) Time.timeScale = 1f;
        IsOpen = false;
    }
}