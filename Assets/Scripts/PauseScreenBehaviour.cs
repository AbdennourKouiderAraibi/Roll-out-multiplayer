using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseScreenBehaviour : MainMenuBehaviour
{
    public static bool paused;

    [Tooltip("Reference to the pause menu object")]
    public GameObject pauseMenu;

    [Tooltip("Reference to the on screen controls menu")]
    public GameObject onScreenControls;

    /// <summary>
    /// Reloads the current level and effectively restarting the game
    /// </summary>
    public void Restart()
    {
        NetworkManager.Singleton.SceneManager.LoadScene(SceneManager.GetActiveScene().name, LoadSceneMode.Single);

    }

    /// <summary>
    /// Will turn the pause menu on or off
    /// </summary>
    /// <param name="isPaused"></param>
    public void SetPauseMenu(bool isPaused)
    {
        paused = isPaused;

        Time.timeScale = (isPaused) ? 0 : 1;

        pauseMenu.SetActive(paused);
        onScreenControls.SetActive(!paused);
    }

    // Start is called before the first frame update
    void Start()
    {
        SetPauseMenu(false);
    }
}
