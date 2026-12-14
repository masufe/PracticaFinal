using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// Controla la partida: monedas, vidas, morir y reaparecer, pasar de nivel y game over.
// Hay uno en cada escena. Las monedas y las vidas son "static" para que se conserven
// al pasar de un nivel al siguiente.
public class GameManager : MonoBehaviour
{
    public const int StartingLives = 3;

    public static int Coins;
    public static int Lives = StartingLives;

    [Header("Niveles")]
    [SerializeField] private string firstLevel = "Level1";
    [SerializeField] private string nextLevel = "";          // vacío = es el último nivel
    [SerializeField] private float respawnDelay = 1f;        // segundos entre morir y reaparecer
    [SerializeField] private float nextLevelDelay = 2f;      // segundos entre llegar a la meta y cargar el siguiente

    [Header("Paneles del HUD")]
    [SerializeField] private GameObject levelCompletePanel;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject victoryPanel;

    private PlayerController player;
    private Health playerHealth;

    public bool IsGameOver { get; private set; }
    public bool IsLevelComplete { get; private set; }
    public bool IsVictory { get; private set; }

    void Start()
    {
        player = FindAnyObjectByType<PlayerController>();
        playerHealth = player.GetComponent<Health>();
        playerHealth.Died += OnPlayerDied;

        ShowPanel(levelCompletePanel, false);
        ShowPanel(gameOverPanel, false);
        ShowPanel(victoryPanel, false);
    }

    void OnDestroy()
    {
        if (playerHealth != null)
        {
            playerHealth.Died -= OnPlayerDied;
        }
    }

    void Update()
    {
        // Al acabar la partida (perdiendo o ganando), ENTER para volver a empezar
        if ((IsGameOver || IsVictory) && Input.GetButtonDown("Submit"))
        {
            RestartGame();
        }
    }

    public static void AddCoins(int amount)
    {
        if (amount > 0)
        {
            Coins += amount;
        }
    }

    public static void ResetCoins() // Reseteo de monedas
    {
        Coins = 0;
    }

    private void OnPlayerDied()
    {
        Lives--;
        player.Freeze();

        if (Lives > 0)
        {
            StartCoroutine(RespawnAfterDelay());
        }
        else
        {
            IsGameOver = true;
            ShowPanel(gameOverPanel, true);
        }
    }

    private IEnumerator RespawnAfterDelay()
    {
        yield return new WaitForSeconds(respawnDelay);
        player.Respawn(player.SpawnPosition);
    }

    public void CompleteLevel()
    {
        if (IsLevelComplete || IsGameOver)
        {
            return;
        }

        IsLevelComplete = true;
        player.LockControls();

        if (string.IsNullOrEmpty(nextLevel))
        {
            IsVictory = true;
            ShowPanel(victoryPanel, true);
        }
        else
        {
            ShowPanel(levelCompletePanel, true);
            StartCoroutine(LoadNextLevelAfterDelay());
        }
    }

    private IEnumerator LoadNextLevelAfterDelay()
    {
        yield return new WaitForSeconds(nextLevelDelay);
        SceneManager.LoadScene(nextLevel);
    }

    // Nueva partida desde el primer nivel
    public void RestartGame()
    {
        Lives = StartingLives;
        ResetCoins(); // Reseteo de monedas cuando el jugador pierde

        SceneManager.LoadScene(firstLevel);
    }

    private static void ShowPanel(GameObject panel, bool visible)
    {
        if (panel != null)
        {
            panel.SetActive(visible);
        }
    }
}
