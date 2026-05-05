using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Handles all menu button actions (Restart, Main Menu, etc.)
/// Attach this script to an empty GameObject in your scene or to the GameManager
/// </summary>
public class MenuActions : MonoBehaviour
{
    /// <summary>
    /// Restarts the current game level/scene
    /// Call this from your Restart button's On Click event
    /// </summary>
    public void RestartGame()
    {
        // Resume time before reloading the scene
        Time.timeScale = 1f;

        if (GameManager.instance != null)
        {
            GameManager.ResetGamePlayerPrefs();
        }

        // Reload the current scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    /// <summary>
    /// Returns to the main menu scene
    /// Call this from your Main Menu button's On Click event
    /// </summary>
    public void GoToMainMenu()
    {
        // Resume time before changing scenes
        Time.timeScale = 1f;

        if (GameManager.instance != null)
        {
            GameManager.ResetGamePlayerPrefs();
        }
        
        // Load the main menu scene (update this with your actual main menu scene name)
        SceneManager.LoadScene("MainMenu");
    }

    /// <summary>
    /// Quit the application (only works in built game, not in editor)
    /// Call this from your Quit button's On Click event
    /// </summary>
    public void QuitGame()
    {
        // Resume time before quitting
        Time.timeScale = 1f;
        
        #if UNITY_EDITOR
            // In editor, stop play mode
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            // In built game, quit application
            Application.Quit();
        #endif
    }

    /// <summary>
    /// Resumes the game (for pause menu)
    /// </summary>
    public void ResumeGame()
    {
        Time.timeScale = 1f;
    }
}
