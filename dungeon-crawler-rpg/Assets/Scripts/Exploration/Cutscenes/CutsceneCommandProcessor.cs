using System.Collections;
using UnityEngine;
public class CutsceneCommandProcessor : MonoBehaviour
{
    public static CutsceneCommandProcessor Instance;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public IEnumerator ExecuteMove(
    string actorId,
    string pointId)
    {
        yield return MoveRoutine(
            actorId,
            pointId);
    }

    private IEnumerator MoveRoutine(
    string actorId,
    string pointId)
    {
        Vector2Int targetCell;

        if (pointId == "player")
        {
            targetCell =
                PlayerManager.Instance.Player.CurrentCell;
        }
        else
        {
            Transform point =
                PointManager.Instance.GetPoint(pointId);

            targetCell =
                GridManager.Instance.WorldToCell(point.position);
        }

        if (actorId == "player")
        {
            PlayerMovement player =
                PlayerManager.Instance.Player;

            yield return player.MoveToCell(targetCell);

            yield break;
        }

        NPCController npc =
            NPCManager.Instance.GetNPC(actorId);

        if (npc == null)
            yield break;

        yield return npc.MoveToCell(targetCell);
    }

    public void ExecuteTeleport(
    string actorId,
    string pointId)
    {
        Debug.Log("=== TELEPORT ===");

        Debug.Log("actorId = " + actorId);
        Debug.Log("pointId = " + pointId);

        Debug.Log("PointManager = " + PointManager.Instance);
        Debug.Log("GridManager = " + GridManager.Instance);
        Debug.Log("PlayerManager = " + PlayerManager.Instance);

        Transform point = null;

        if (PointManager.Instance != null)
        {
            point = PointManager.Instance.GetPoint(pointId);
        }

        Debug.Log("point = " + point);

        if (point == null)
        {
            Debug.LogError("POINT NOT FOUND");
            return;
        }

        Vector2Int targetCell =
            GridManager.Instance.WorldToCell(point.position);

        if (actorId == "player")
        {
            Debug.Log("player = " + PlayerManager.Instance.Player);

            if (PlayerManager.Instance.Player == null)
            {
                Debug.LogError("PLAYER NOT FOUND");
                return;
            }

            PlayerManager.Instance.Player.SetCellPosition(targetCell);
            return;
        }
    }

    public void ExecuteFace(
    string actorId,
    string direction)
    {
        Vector2 dir = direction switch
        {
            "up" => Vector2.up,
            "down" => Vector2.down,
            "left" => Vector2.left,
            "right" => Vector2.right,
            _ => Vector2.down
        };

        if (actorId == "player")
        {
            PlayerManager.Instance.Player
                .FaceDirection(dir);

            return;
        }

        NPCManager.Instance
            .GetNPC(actorId)
            .FaceDirection(dir);
    }

    public IEnumerator ExecuteLoadScene(
    string sceneName,
    string spawnPoint)
    {
        yield return SceneLoader.Instance.LoadScene(
            sceneName,
            spawnPoint);
    }

    public void ExecuteSpawnNPC(
    string npcId,
    string pointId)
    {
        Debug.Log($"SPAWN NPC: {npcId} at {pointId}");

        Debug.Log("Database = " + NPCPrefabDatabase.Instance);

        NPCController prefab =
            NPCPrefabDatabase.Instance.GetPrefab(npcId);

        Debug.Log("Prefab = " + prefab);

        Transform point =
            PointManager.Instance.GetPoint(pointId);

        Debug.Log("Point = " + point);

        NPCController npc =
            Instantiate(
                prefab,
                point.position,
                Quaternion.identity);

        Vector2Int cell =
            GridManager.Instance.WorldToCell(point.position);

        npc.SetCellPosition(cell);

        Debug.Log("Spawned NPC = " + npc);

        NPCManager.Instance.RegisterNPC(npc);
    }
}

