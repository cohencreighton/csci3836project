using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class TowerHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 10;
    [SerializeField] private float shakeAmount = 2f;
    [SerializeField] private float shakeSpeed = 25f;

    [SerializeField] private Slider healthBar;
    [SerializeField] private Image healthBarFill;
    [SerializeField] private TMP_Text healthText;
    [SerializeField] private Transform groundTarget;
    [SerializeField] private Transform flyingTarget;

    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TMP_Text survivalText;
    [SerializeField] private EnemySpawner enemySpawner;
    [SerializeField] private Toggle replayTutorialToggle;

    private Vector2 originalBarPosition;
    private int currentHealth;

    private bool isGameOver = false;
    private float gameOverTime;

    private void Start()
    {
        Time.timeScale = 1f;

        currentHealth = maxHealth;
        healthBar.maxValue = maxHealth;

        UpdateHealthBar();
        UpdateHealthUI();

        originalBarPosition = healthBar
            .GetComponent<RectTransform>()
            .anchoredPosition;

        gameOverPanel.SetActive(false);

        MusicManager.Instance?.Stop();
    }

    private void Update()
    {
        // Handle restarting after game over.
        if (isGameOver)
        {
            if (Time.unscaledTime - gameOverTime > 1f)
            {
                if (Keyboard.current != null &&
                    Keyboard.current.anyKey.wasPressedThisFrame)
                {
                    RestartGame();
                }
            }

            return;
        }

        // Low-health shaking.
        float healthPercent = (float)currentHealth / maxHealth;

        RectTransform barTransform =
            healthBar.GetComponent<RectTransform>();

        if (healthPercent <= 0.3f && currentHealth > 0)
        {
            float offset = Mathf.Sin(Time.time * shakeSpeed)
                * shakeAmount;

            barTransform.anchoredPosition =
                originalBarPosition + new Vector2(offset, 0f);
        }
        else
        {
            barTransform.anchoredPosition = originalBarPosition;
        }
    }

    public void TakeDamage(int damage)
    {
        if (isGameOver)
            return;

        currentHealth -= damage;
        currentHealth = Mathf.Max(currentHealth, 0);

        UpdateHealthBar();
        UpdateHealthUI();

        if (currentHealth <= 0)
        {
            GameOver();
        }
        else
        {
            TurretAudio.Instance?.PlayDamage();
        }
    }

    private void UpdateHealthUI()
    {
        if (healthText != null)
        {
            healthText.text = "Tower Health: " + currentHealth;
        }
    }

    private void GameOver()
    {
        isGameOver = true;
        gameOverTime = Time.unscaledTime;

        TurretAudio.Instance?.PlayTowerDeath();
        TurretAudio.Instance?.StopAll();

        int rounds = enemySpawner.CompletedRounds;

        survivalText.text = "You survived " + rounds +
            (rounds == 1 ? " round" : " rounds");

        gameOverPanel.SetActive(true);

        Time.timeScale = 0f;

        MusicManager.Instance?.PlayGameOver();
    }

    public void RestartGame()
    {
        EnemySpawner.skipTutorial = replayTutorialToggle == null || !replayTutorialToggle.isOn;

        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    private void UpdateHealthBar()
    {
        healthBar.value = currentHealth;

        float healthPercent = (float)currentHealth / maxHealth;

        if (healthPercent > 0.6f)
        {
            healthBarFill.color =
                new Color32(66, 199, 106, 255);
        }
        else if (healthPercent > 0.3f)
        {
            healthBarFill.color =
                new Color32(245, 161, 66, 255);
        }
        else
        {
            healthBarFill.color =
                new Color32(229, 57, 53, 255);
        }
    }

    public Transform GetTarget(bool isFlying)
    {
        if (isFlying)
            return flyingTarget;

        return groundTarget;
    }
}
