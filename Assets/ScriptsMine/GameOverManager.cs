using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    public GameObject player;                 // Your Vehicle
    public float fallThreshold = -10f;        // Y-position to trigger Game Over
    public GameObject gameOverText;           // UI Text object
    public GameObject restartButton;          // UI Button

    private bool isGameOver = false;

    void Start()
    {
        gameOverText.SetActive(false);
        restartButton.SetActive(false);
    }

    void Update()
    {
        // Check if player has fallen off
        if (!isGameOver && player.transform.position.y < fallThreshold)
        {
            TriggerGameOver();
        }
    }

    // This method can be called when we want to trigger game over
    public void TriggerGameOver()
    {
        isGameOver = true;

        // Pause game
        Time.timeScale = 0f;

        // Disable player movement
        player.GetComponent<PlayerController>().enabled = false;

        // Show UI
        gameOverText.SetActive(true);
        restartButton.SetActive(true);
    }

    // Called by UI Button
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
