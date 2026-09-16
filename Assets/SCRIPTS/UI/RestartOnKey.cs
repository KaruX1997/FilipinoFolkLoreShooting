using UnityEngine;
using UnityEngine.SceneManagement;

// Attach to a panel (GameOverPanel, RunCompletePanel) that starts inactive and is only
// SetActive(true) when that outcome happens. Update() only runs while this GameObject
// is active, so R only restarts the run while one of those panels is actually showing.
public class RestartOnKey : MonoBehaviour
{
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}
