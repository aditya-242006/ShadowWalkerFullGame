using UnityEngine;
using UnityEngine.SceneManagement;

public class WinZone : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // 1. Free the cursor so it can move anywhere
            Cursor.lockState = CursorLockMode.None;

            // 2. Make the cursor visible
            Cursor.visible = true;

            // 3. Load the win scene
            SceneManager.LoadScene("win");
        }
    }
}