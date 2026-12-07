using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class StartMenuController : MonoBehaviour
{
    void Start()
    {
        MusicManager.Instance?.PlayMenu();
    }
    
    void Update()
    {
        if (Keyboard.current == null) return;
        if (SettingsMenu.IsOpen) return;                            
        if (Keyboard.current.escapeKey.wasPressedThisFrame) return;  

        if (Keyboard.current.anyKey.wasPressedThisFrame)
        {
            StartGame();
        }
    }

    public void StartGame()
    {
        SceneManager.LoadScene("MainGame");
    }

    public void QuitGame()
    {
        Application.Quit();

        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}