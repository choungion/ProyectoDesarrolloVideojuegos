using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOverUI : MonoBehaviour
{
    [Header("Comportamiento")]
    [SerializeField] private bool showOnDeath = true;

    [Header("UI de Muerte")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button mainMenuButton;

    [Header("Escenas")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    private PlayerHealth playerHealth;
    private bool subscribed;

    private void Awake()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        if (restartButton != null)
        {
            restartButton.onClick.RemoveAllListeners();
            restartButton.onClick.AddListener(RestartLevel);
        }

        if (mainMenuButton != null)
        {
            mainMenuButton.onClick.RemoveAllListeners();
            mainMenuButton.onClick.AddListener(GoToMainMenu);
        }

        playerHealth = FindFirstObjectByType<PlayerHealth>();
    }

    private void OnEnable()
    {
        if (!showOnDeath) return;

        if (playerHealth == null)
            playerHealth = FindFirstObjectByType<PlayerHealth>();

        if (playerHealth != null)
        {
            playerHealth.OnDeath += ShowGameOver;
            subscribed = true;
        }
    }

    private void OnDisable()
    {
        if (subscribed && playerHealth != null)
        {
            playerHealth.OnDeath -= ShowGameOver;
            subscribed = false;
        }
    }

    public void ShowGameOver()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            gameOverPanel.transform.SetAsLastSibling();
        }
        else
        {
            Debug.LogWarning("GameOverUI: gameOverPanel no está asignado en el Inspector.");
        }
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        PlayerRespawn.ResetCheckpointState();
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.name);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        PlayerRespawn.ResetCheckpointState();

        if (!string.IsNullOrEmpty(mainMenuSceneName))
        {
            SceneManager.LoadScene(mainMenuSceneName);
        }
        else
        {
            Debug.LogWarning("GameOverUI: No se ha configurado mainMenuSceneName.");
        }
    }
}