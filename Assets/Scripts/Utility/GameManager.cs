using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Class which manages the game
/// </summary>
public class GameManager : MonoBehaviour
{
    // PlayerPrefs keys constants
    private const string HIGHSCORE_KEY = "highscore";
    private const string SCORE_KEY = "score";
    private const string LIVES_KEY = "lives";
    private const string HEALTH_KEY = "health";

    // The global instance for other scripts to reference
    public static GameManager instance = null;

    [Header("References:")]
    [Tooltip("The player gameobject")]
    public GameObject player = null;

    [Header("Scores")]
    [Tooltip("The player's score")]
    [SerializeField] private int gameManagerScore = 0;

    // Static getter/setter for player score (for convenience)
    public static int score
    {
        get
        {
            return instance != null ? instance.gameManagerScore : 0;
        }
        set
        {
            if (instance != null)
            {
                instance.gameManagerScore = value;
            }
            else
            {
                Debug.LogWarning("GameManager: Attempted to set score before GameManager was initialized!");
            }
        }
    }

    [Tooltip("The highest score acheived on this device")]
    public int highScore = 0;

    [Header("Game Progress / Victory Settings")]
    [Tooltip("Whether the game is winnable or not \nDefault: true")]
    public bool gameIsWinnable = true;
    [Tooltip("Page index in the UIManager to go to on winning the game")]
    public int gameVictoryPageIndex = 0;
    [Tooltip("The effect to create upon winning the game")]
    public GameObject victoryEffect;

    [Header("Player Prefs Settings")]
    public bool resetPlayerPrefsSettings = false;

    /// <summary>
    /// Description:
    /// Standard Unity function called when this instance is first loaded (before start)
    /// Input: 
    /// none
    /// Return: 
    /// void (no return)
    /// </summary>
    private void Awake()
    {
        // When this component is first added or activated, setup the global reference
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destructable.DoDestroy(this.gameObject);
        }
    }

    /// <summary>
    /// Description:
    /// Standard Unity function called once before the first update
    /// Input: 
    /// none
    /// Return: 
    /// void (no return)
    /// </summary>
    private void Start()
    {
        // Less urgent startup behaviors, like loading highscores
        if (PlayerPrefs.HasKey(HIGHSCORE_KEY))
        {
            highScore = PlayerPrefs.GetInt(HIGHSCORE_KEY);
        }
        if (PlayerPrefs.HasKey(SCORE_KEY))
        {
            score = PlayerPrefs.GetInt(SCORE_KEY);
        }
        if (player == null)
        {
            PlayerController playerController = FindFirstObjectByType<PlayerController>();
            if (playerController != null)
            {
                player = playerController.gameObject;
            }
            else
            {
                Debug.LogWarning("GameManager: PlayerController not found in scene!");
            }
        }

        // Make sure the player's rigidbody does not use gravity
        if (player != null)
        {
            Rigidbody playerRigidbody = player.GetComponent<Rigidbody>();
            if (playerRigidbody != null)
            {
                playerRigidbody.useGravity = false;
            }
            else
            {
                Debug.LogWarning("GameManager: Player does not have a Rigidbody component!");
            }
        }
        InitializeGamePlayerPrefs();
    }

    /// <summary>
    /// Description:
    /// Standard Unity function called once per frame
    /// Inputs:
    /// none
    /// Retuns:
    /// void
    /// </summary>
    private void Update()
    {
        UpdateUIElements();
    }

    /// <summary>
    /// Description:
    /// Sets up the game player prefs of the player's health and lives
    /// Input:
    /// none
    /// Return:
    /// void (no return)
    /// </summary>
    private void InitializeGamePlayerPrefs()
    {
        if (player != null)
        {
            Health playerHealth = player.GetComponent<Health>();
            if (playerHealth == null)
            {
                Debug.LogWarning("GameManager: Player does not have a Health component!");
                return;
            }

            int defaultLives = Mathf.Clamp(playerHealth.currentLives, 1, playerHealth.maximumLives);
            int defaultHealth = Mathf.Clamp(playerHealth.defaultHealth, 1, playerHealth.maximumHealth);

            // Set lives accordingly
            if (!PlayerPrefs.HasKey(LIVES_KEY) || resetPlayerPrefsSettings)
            {
                PlayerPrefs.SetInt(LIVES_KEY, defaultLives);
            }

            int savedLives = PlayerPrefs.GetInt(LIVES_KEY);
            if (savedLives <= 0)
            {
                savedLives = defaultLives;
                PlayerPrefs.SetInt(LIVES_KEY, savedLives);
            }
            playerHealth.currentLives = Mathf.Clamp(savedLives, 1, playerHealth.maximumLives);

            // Set health accordingly
            if (!PlayerPrefs.HasKey(HEALTH_KEY) || resetPlayerPrefsSettings)
            {
                PlayerPrefs.SetInt(HEALTH_KEY, defaultHealth);
            }

            int savedHealth = PlayerPrefs.GetInt(HEALTH_KEY);
            if (savedHealth <= 0)
            {
                savedHealth = defaultHealth;
                PlayerPrefs.SetInt(HEALTH_KEY, savedHealth);
            }
            playerHealth.currentHealth = Mathf.Clamp(savedHealth, 1, playerHealth.maximumHealth);

            if (resetPlayerPrefsSettings)
            {
                PlayerPrefs.SetInt(SCORE_KEY, 0);
            }
        }
        KeyRing.ClearKeyRing();
    }

    /// <summary>
    /// Description:
    /// Sets the lives and health of the player prefs to the player's lives and health
    /// Input:
    /// none
    /// Return:
    /// void (no return)
    /// </summary>
    private void SetGamePlayerPrefs()
    {
        if (player != null)
        {
            Health playerHealth = player.GetComponent<Health>();
            if (playerHealth != null)
            {
                PlayerPrefs.SetInt(LIVES_KEY, playerHealth.currentLives);
                PlayerPrefs.SetInt(HEALTH_KEY, playerHealth.currentHealth);
            }
        }
    }

    /// <summary>
    /// Description:
    /// Standard Unity function that gets called when the application (or playmode) ends
    /// Input:
    /// none
    /// Return:
    /// void (no return)
    /// </summary>
    private void OnApplicationQuit()
    {
        SaveHighScore();
        ResetScore();
    }

    /// <summary>
    /// Description:
    /// Sends out a message to UI elements to update
    /// Input:
    /// none
    /// Return: 
    /// void (no return)
    /// </summary>
    public static void UpdateUIElements()
    {
        if (UIManager.instance != null)
        {
            UIManager.instance.UpdateUI();
        }
    }

    /// <summary>
    /// Description:
    /// Saves the current score, player health, and player lives so they can persist across scene changes.
    /// Input:
    /// none
    /// Return:
    /// void (no return)
    /// </summary>
    public static void SaveCurrentProgress()
    {
        if (instance == null)
        {
            Debug.LogWarning("GameManager: Attempted to save game progress before GameManager was initialized!");
            return;
        }

        PlayerPrefs.SetInt(SCORE_KEY, score);
        instance.SetGamePlayerPrefs();
        SaveHighScore();
        PlayerPrefs.Save();
    }

    /// <summary>
    /// Description:
    /// Ends the level, meant to be called when the level is complete (End of level reached)
    /// Input: 
    /// none
    /// Return: 
    /// void (no return)
    /// </summary>
    public void LevelCleared()
    {
        SaveCurrentProgress();
        if (UIManager.instance != null)
        {
            // pause the game without brining up the pause screen
            Time.timeScale = 0;
            if (CursorManager.instance != null)
            {
                CursorManager.instance.ChangeCursorMode(CursorManager.CursorState.Menu);
            }
            UIManager.instance.allowPause = false;
            UIManager.instance.GoToPage(gameVictoryPageIndex);
            if (victoryEffect != null)
            {
                Instantiate(victoryEffect, transform.position, transform.rotation, null);
            }
        }
    }

    [Header("Game Over Settings:")]
    [Tooltip("The index in the UI manager of the game over page")]
    public int gameOverPageIndex = 0;
    [Tooltip("The game over effect to create when the game is lost")]
    public GameObject gameOverEffect;

    // Whether or not the game is over
    [HideInInspector]
    public bool gameIsOver = false;

    /// <summary>
    /// Description:
    /// Displays game over screen
    /// Input:
    /// none
    /// Return:
    /// void (no return)
    /// </summary>
    public void GameOver()
    {
        gameIsOver = true;
        if (gameOverEffect != null)
        {
            Instantiate(gameOverEffect, transform.position, transform.rotation, null);
        }
        if (UIManager.instance != null)
        {
            // pause the game without brining up the pause screen
            Time.timeScale = 0;
            if (CursorManager.instance != null)
            {
                CursorManager.instance.ChangeCursorMode(CursorManager.CursorState.Menu);
            }
            UIManager.instance.allowPause = false;
            UIManager.instance.GoToPage(gameOverPageIndex);
        }
    }

    /// <summary>
    /// Description:
    /// Adds a number to the player's score stored in the gameManager
    /// Input: 
    /// int scoreAmount
    /// Return: 
    /// void (no return)
    /// </summary>
    /// <param name="scoreAmount">The amount to add to the score</param>
    public static void AddScore(int scoreAmount)
    {
        if (instance == null)
        {
            Debug.LogWarning("GameManager: Attempted to add score before GameManager was initialized!");
            return;
        }

        if (scoreAmount < 0)
        {
            Debug.LogWarning($"GameManager: Attempted to add negative score: {scoreAmount}");
            return;
        }

        score += scoreAmount;
        if (score > instance.highScore)
        {
            SaveHighScore();
        }
        UpdateUIElements();
    }

    /// <summary>
    /// Description:
    /// Resets the current player score
    /// Input: 
    /// none
    /// Return: 
    /// void (no return)
    /// </summary>
    public static void ResetScore()
    {
        if (instance == null)
        {
            Debug.LogWarning("GameManager: Attempted to reset score before GameManager was initialized!");
            return;
        }

        PlayerPrefs.SetInt(SCORE_KEY, 0);
        score = 0;
        PlayerPrefs.Save();
    }

    /// <summary>
    /// Description:
    /// Resets the game player prefs of the lives, health, and score
    /// Input:
    /// none
    /// Return:
    /// void (no return)
    /// </summary>
    public static void ResetGamePlayerPrefs()
    {
        if (instance == null)
        {
            Debug.LogWarning("GameManager: Attempted to reset player prefs before GameManager was initialized!");
            return;
        }

        PlayerPrefs.SetInt(SCORE_KEY, 0);
        score = 0;
        PlayerPrefs.SetInt(LIVES_KEY, 0);
        PlayerPrefs.SetInt(HEALTH_KEY, 0);
        PlayerPrefs.Save();
    }

    /// <summary>
    /// Description:
    /// Saves the player's highscore
    /// Input:
    /// none
    /// Return: 
    /// void (no return)
    /// </summary>
    public static void SaveHighScore()
    {
        if (instance == null)
        {
            Debug.LogWarning("GameManager: Attempted to save high score before GameManager was initialized!");
            return;
        }

        if (score > instance.highScore)
        {
            PlayerPrefs.SetInt(HIGHSCORE_KEY, score);
            instance.highScore = score;
        }
        PlayerPrefs.Save();
        UpdateUIElements();
    }

    /// <summary>
    /// Description:
    /// Resets the high score in player preferences
    /// Input:
    /// none
    /// Returns: 
    /// void (no return)
    /// </summary>
    public static void ResetHighScore()
    {
        PlayerPrefs.SetInt(HIGHSCORE_KEY, 0);
        if (instance != null)
        {
            instance.highScore = 0;
        }
        else
        {
            Debug.LogWarning("GameManager: Attempted to reset high score before GameManager was initialized!");
            return;
        }
        PlayerPrefs.Save();
        UpdateUIElements();
    }
}
