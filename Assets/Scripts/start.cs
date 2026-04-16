using UnityEngine;
using UnityEngine.SceneManagement; // Required for switching scenes

public class SceneSwitcher : MonoBehaviour
{
    public void LoadGameScene()
    {
        // Make sure the scene name matches exactly what is in your Build Settings
        SceneManager.LoadScene("game");
    }
}