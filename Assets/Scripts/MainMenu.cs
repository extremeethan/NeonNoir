using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    public GameObject mainMenu;
    public GameObject levelSelectScreen;
    public GameObject creditsScreen;
    public GameObject settingsMenu;
    public GameObject loreScreen;

    public GameObject levelTwoLock;
    public GameObject levelThreeLock;
    public GameObject endlessLock;

    public Button levelTwoButton;
    public Button levelThreeButton;
    public Button endlessButton;

    public GameObject levelOneIntroLore;
    public GameObject levelOneOutroLore;
    public GameObject levelTwoIntroLore;
    public GameObject levelTwoOutroLore;
    public GameObject levelThreeIntroLore;
    public GameObject levelThreeOutroLore;

    private static bool hasShownStartScreen = false;
    public GameObject startScreen;
    private bool waitingToStart = false;
    public int lastPlayedLevel = 1;

    private void Awake()
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 60;
    }

    void Start()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        mainMenu.SetActive(true);
        levelSelectScreen.SetActive(false);
        creditsScreen.SetActive(false);
        settingsMenu.SetActive(false);
        loreScreen.SetActive(false);

        UpdateLevelLocks();
        UpdateLoreUnlocks();

        if (!hasShownStartScreen)
        {
            startScreen.SetActive(true);
            waitingToStart = true;
            hasShownStartScreen=true;
        }
        else
        {
            startScreen.SetActive(false);
        }
    }

    void Update()
    {
        if (waitingToStart && (Input.anyKeyDown || Input.touchCount > 0))
        {
            LaunchGame();
        }
    }

    public void LaunchGame()
    {
        waitingToStart = false;
        startScreen.SetActive(false);
    }

    private void OnEnable()
    {
        // Refresh progression whenever this object is enabled
        if (DataManager.Instance != null)
        {
            UpdateLevelLocks();
        }
    }

    public void UpdateLevelLocks()
    {
        if (DataManager.Instance == null)
        {
            Debug.LogError("DataManager not found.");
            return;
        }

        // Locked T or F
        bool levelTwoUnlocked = DataManager.Instance.IsLevelUnlocked(DataManager.LevelIndex.LevelTwo);
        bool levelThreeUnlocked = DataManager.Instance.IsLevelUnlocked(DataManager.LevelIndex.LevelThree);
        bool endlessUnlocked = DataManager.Instance.IsLevelUnlocked(DataManager.LevelIndex.Endless);

        // Show lock icons for locked levels
        levelTwoLock.SetActive(!levelTwoUnlocked);
        levelThreeLock.SetActive(!levelThreeUnlocked);
        endlessLock.SetActive(!endlessUnlocked);

        // Button interaction linked to lock state
        levelTwoButton.interactable = levelTwoUnlocked;
        levelThreeButton.interactable = levelThreeUnlocked;
        endlessButton.interactable = endlessUnlocked;
    }

    public void UpdateLoreUnlocks()
    {
        if (DataManager.Instance == null)
        {
            Debug.LogError("DataManager not found.");
            return;
        }

        levelOneIntroLore.SetActive(DataManager.Instance.HasCollectedLore("Lore_I_LevelOne"));
        levelOneOutroLore.SetActive(DataManager.Instance.HasCollectedLore("Lore_O_LevelOne"));

        levelTwoIntroLore.SetActive(DataManager.Instance.HasCollectedLore("Lore_I_LevelTwo"));
        levelTwoOutroLore.SetActive(DataManager.Instance.HasCollectedLore("Lore_O_LevelTwo"));

        levelThreeIntroLore.SetActive(DataManager.Instance.HasCollectedLore("Lore_I_LevelThree"));
        levelThreeOutroLore.SetActive(DataManager.Instance.HasCollectedLore("Lore_O_LevelThree"));

    }

    // Now Loads the level with the highest unlocked index
    public void PlayGame()
    {
        if (DataManager.Instance == null || DataManager.Instance.saveData == null)
        {
            Debug.LogError("DataManager or SaveData not found");
            return;
        }

        int level;

        if (DataManager.Instance.saveData.highestLevelUnlocked >= 4)
        {
           level = DataManager.Instance.GetLastPlayedLevel();
        }

        else
        {
           level = DataManager.Instance.saveData.highestLevelUnlocked;
        }

        switch (level)
        {
            case 1:
                PlayLevelOne();
                break;
            case 2:
                PlayLevelTwo();
                    break;
            case 3:
                PlayLevelThree();
                    break;
            default:
                PlayLevelOne();
                break;
        }
    }

    private void LoadLevelIfUnlocked(DataManager.LevelIndex level,string sceneName)
    {
        if (DataManager.Instance == null)
        {
            Debug.LogError("DataManager was not found");
            return;
        }

        if (!DataManager.Instance.IsLevelUnlocked(level))
        {
            Debug.Log($"{level} is locked");
            UpdateLevelLocks();
            return;
        }

        if (level != DataManager.LevelIndex.Endless)
        {
            DataManager.Instance.SetLastPlayedLevel(level);
        }

        SceneManager.LoadScene(sceneName);
    }

    public void PlayEndless()
    {
        LoadLevelIfUnlocked(DataManager.LevelIndex.Endless, "Endless");
    }

    public void GoToLevelSelect()
    {
        mainMenu.SetActive(false);
        levelSelectScreen.SetActive(true);
        creditsScreen.SetActive(false);
        settingsMenu.SetActive(false);
        loreScreen.SetActive(false);

        UpdateLevelLocks();
    }

    public void PlayLevelOne()
    {
        LoadLevelIfUnlocked(DataManager.LevelIndex.LevelOne, "Level 1");
    }

    public void PlayLevelTwo()
    {
        LoadLevelIfUnlocked(DataManager.LevelIndex.LevelTwo, "Level 2");
    }

    public void PlayLevelThree()
    {
        LoadLevelIfUnlocked(DataManager.LevelIndex.LevelThree, "Level 3");
    }

    public void GoToCredits()
    {
        mainMenu.SetActive(false);
        levelSelectScreen.SetActive(false);
        creditsScreen.SetActive(true);
        settingsMenu.SetActive(false);
        loreScreen.SetActive(false);
    }

    public void GoToSettings()
    {
        mainMenu.SetActive(false);
        levelSelectScreen.SetActive(false);
        creditsScreen.SetActive(false);
        settingsMenu.SetActive(true);
        loreScreen.SetActive(false);
    }

    public void GoToLore()
    {
        mainMenu.SetActive(false);
        levelSelectScreen.SetActive(false);
        creditsScreen.SetActive(false);
        settingsMenu.SetActive(false);
        loreScreen.SetActive(true);

        UpdateLoreUnlocks();
    }

    public void BackToMainMenu()
    {
        mainMenu.SetActive(true);
        levelSelectScreen.SetActive(false);
        creditsScreen.SetActive(false);
        settingsMenu.SetActive(false);
        loreScreen.SetActive(false);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
