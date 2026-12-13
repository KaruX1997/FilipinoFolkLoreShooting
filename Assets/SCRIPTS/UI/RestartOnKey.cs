using UnityEngine;
using UnityEngine.SceneManagement;

// Attach to a panel (GameOverPanel, RunCompletePanel) that starts inactive and is only
// SetActive(true) when that outcome happens. Update() only runs while this GameObject
// is active, so the keys only work while one of those panels is actually showing.
// On the YOU DIED panel (it has a GameOverScreen): B = retry this stage's boss, R = retry this stage from its camp
// (Room/StageRetry), N = new run.
// On any other panel: R = new run.
public class RestartOnKey : MonoBehaviour
{
    void Update()
    {
        bool deathScreen = GetComponent<GameOverScreen>() != null;

        if (Input.GetKeyDown(KeyCode.R))
        {
            if (deathScreen && StageRetry.HasSnapshot) StageRetry.Pending = true;
            else StageRetry.Clear();
            Reload();
        }
        else if (deathScreen && Input.GetKeyDown(KeyCode.B) && StageRetry.HasSnapshot && BossRetryAllowed)
        {
            RetryBoss();
        }
        else if (deathScreen && Input.GetKeyDown(KeyCode.N))
        {
            NewRun();
        }
    }

    // Also used by the YOU DIED screen's buttons.
    public static void Retry() { if (StageRetry.HasSnapshot) StageRetry.Pending = true; else StageRetry.Clear(); Reload(); }
    public static void NewRun() { StageRetry.Clear(); StageRetry.DeleteDisk(); Reload(); }

    // Pause menu MAIN MENU: keep what you carry (like a death), save it, and go back to the title screen.
    // CONTINUE there brings you back to this stage's camp.
    public static void MainMenu()
    {
        RoomManager rooms = Object.FindAnyObjectByType<RoomManager>();
        if (rooms != null) rooms.KeepLootForRetry();
        StageRetry.Pending = false;
        TitleScreen.ShowAgain();
        Reload();
    }
    // Set by the YOU DIED screen: true only when the hero died in the stage's boss room.
    public static bool BossRetryAllowed;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetOnPlay() { BossRetryAllowed = false; }

    public static void RetryBoss() { if (!StageRetry.HasSnapshot) { NewRun(); return; } StageRetry.Pending = true; StageRetry.ToBoss = true; Reload(); }

    private static void Reload()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
