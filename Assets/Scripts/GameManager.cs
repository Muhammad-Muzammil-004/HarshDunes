using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("UI References")]
    public GameObject winScreenCanvas;
    public TextMeshProUGUI winText;
    public GameObject startScreenCanvas;

    private bool gameStarted = false;
    private bool gameEnded = false;

    private void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);

        // Show only start screen at first
        if (startScreenCanvas != null) startScreenCanvas.SetActive(true);
        if (winScreenCanvas != null) winScreenCanvas.SetActive(false);

        Time.timeScale = 0f; // Pause game until player starts
    }

    private void Update()
    {
        // --- Quit Game (works anytime) ---
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            QuitGame();
        }

        // --- Start Game ---
        if (!gameStarted)
        {
            if (Input.GetKeyDown(KeyCode.Return))
            {
                StartGame();
            }
        }
        // --- Restart Game after Win ---
        else if (gameEnded)
        {
            if (Input.GetKeyDown(KeyCode.Return))
            {
                RestartGame();
            }
        }
    }

    private void StartGame()
    {
        if (startScreenCanvas != null)
            startScreenCanvas.SetActive(false);

        Time.timeScale = 1f;
        gameStarted = true;
    }

    public void PlayerWins(string playerName)
    {
        if (winScreenCanvas != null)
        {
            winScreenCanvas.SetActive(true);
            winText.text = playerName + " Wins!";
        }

        Time.timeScale = 0.2f;
        gameEnded = true;
    }

    private void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void QuitGame()
    {
        Debug.Log("Quit Game pressed");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; // Stop play mode in editor
#else
        Application.Quit(); // Works in build
#endif
    }
}
