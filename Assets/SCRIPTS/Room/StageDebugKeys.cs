using UnityEngine;

// Testing helpers for the stage/portal system. Remove this component (or untick
// "enabled") before shipping.
//   8 (or F1) = show/hide stage, depth, room type and the path taken so far
//   9 (or F2) = kill every enemy in the scene. A boss with an ultimate drops to 10% HP first (and casts it, so
//               you can watch); press again to kill it.
//   0 (or F3) = spawn a TREASURE portal in the middle of the current room
//   7 (or F4) = spawn a SHRINE portal (the Rest & Upgrade Hub) in the middle of the current room
public class StageDebugKeys : MonoBehaviour
{
    public RoomManager roomManager;
    public bool showOverlay = false;

    void Update()
    {
        // Every debug key (8 overlay, 9 kill all, 0 treasure portal, 7 shrine portal) is developer mode only
        // (Room/DevMode, K on the hero select), so players can't skip fights by accident.
        if (!DevMode.On) { showOverlay = false; return; }
        if ((Input.GetKeyDown(KeyCode.Alpha8) || Input.GetKeyDown(KeyCode.F1)))
        {
            showOverlay = !showOverlay;
        }

        if ((Input.GetKeyDown(KeyCode.Alpha0) || Input.GetKeyDown(KeyCode.F3)) && roomManager != null)
        {
            roomManager.DebugSpawnPortal(RoomType.Treasure);
        }

        if ((Input.GetKeyDown(KeyCode.Alpha7) || Input.GetKeyDown(KeyCode.F4)) && roomManager != null && DevMode.On)
        {
            roomManager.DebugSpawnPortal(RoomType.Shop);
        }

        if ((Input.GetKeyDown(KeyCode.Alpha9) || Input.GetKeyDown(KeyCode.F2)))
        {
            foreach (EnemyHealth enemy in FindObjectsByType<EnemyHealth>())
            {
                MonsterSkills skills = enemy.GetComponent<MonsterSkills>();
                if (enemy.IsBoss && skills != null && skills.DebugToLastGate()) continue;
                enemy.hpFloor = 0;   // the ultimate HP floor never stops the debug key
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
            "9 = clear room (boss: 10% HP, then kill), 0 = treasure portal, 7 = shrine portal";

        GUI.Box(new Rect(10, 10, 360, 100), GUIContent.none);
        GUI.Label(new Rect(18, 14, 350, 95), text);
    }
}
