using UnityEngine;

// Testing helpers for the stage/portal system. Remove this component (or untick
// "enabled") before shipping.
//   F1 = show/hide stage, depth, room type and the path taken so far
//   F2 = kill every enemy in the scene (instantly clears the current room)
//   F3 = spawn a TREASURE portal in the middle of the current room
public class StageDebugKeys : MonoBehaviour
{
    public RoomManager roomManager;
    public bool showOverlay = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F1))
        {
            showOverlay = !showOverlay;
        }

        if (Input.GetKeyDown(KeyCode.F3) && roomManager != null)
        {
            roomManager.DebugSpawnPortal(RoomType.Treasure);
        }

        if (Input.GetKeyDown(KeyCode.F2))
        {
            foreach (EnemyHealth enemy in FindObjectsByType<EnemyHealth>())
            {
                enemy.TakeDamage(999999);
            }
        }
    }

    void OnGUI()
    {
        if (!showOverlay || roomManager == null) return;

        string text =
            "Stage " + roomManager.CurrentDungeonNumber + ": " + roomManager.CurrentStageName + "\n" +
            "Depth " + roomManager.CurrentDepth + " / " + roomManager.RoomsBeforeBoss + " (then boss)\n" +
            "Room type: " + roomManager.CurrentRoomType + "\n" +
            "Path: " + roomManager.PathHistoryText + "\n" +
            "F2 = clear room, F3 = treasure portal";

        GUI.Box(new Rect(10, 10, 360, 100), GUIContent.none);
        GUI.Label(new Rect(18, 14, 350, 95), text);
    }
}
