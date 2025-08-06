using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuBehaviour : MonoBehaviour
{
    /// <summary>
    /// Will load a new scene once called
    /// </summary>
    /// <param name="levelName">The name of the level to reload</param>
    public void LoadLevel(string levelName)
    {
        NetworkManager.Singleton.SceneManager.LoadScene(levelName, LoadSceneMode.Single);

    }
}
