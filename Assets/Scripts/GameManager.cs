using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public bool isGameActive = true;
    public GameObject gameOverScreen;
    public GameObject winScreen;
    public GameObject HUD;

    private void Awake()
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 60;
    }

    void Start()
    {
        gameOverScreen.SetActive(false);
        winScreen.SetActive(false);

        if (FindFirstObjectByType<VideoManager>() == null || FindFirstObjectByType<VideoManager>().cutsceneType != VideoManager.CutsceneType.Intro)
         {
            HUD.SetActive(true);
         }

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {

    }

    public void GameOver()
    {
        isGameActive = false;
        Time.timeScale = 0f;
        gameOverScreen.SetActive(true);
        HUD.SetActive(false);

        ScoreManager scoreManager = FindFirstObjectByType<ScoreManager>();
        if (scoreManager != null)
        {
            scoreManager.SaveHighestScore();
        }

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public void LevelComplete()
    {
        isGameActive = false;
        Time.timeScale = 0f;
        winScreen.SetActive(true);
        HUD.SetActive(false);

        ScoreManager scoreManager = FindFirstObjectByType<ScoreManager>();
        if (scoreManager != null)
        {
            scoreManager.SaveHighestScore();
        }

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Main Menu");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
