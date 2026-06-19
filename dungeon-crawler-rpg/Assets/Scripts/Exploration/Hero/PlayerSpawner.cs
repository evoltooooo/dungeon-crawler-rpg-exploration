using UnityEngine;

public class PlayerSpawner : MonoBehaviour
{
    private void Start()
    {
        if (string.IsNullOrEmpty(
            SpawnData.PendingSpawnPoint))
            return;

        Transform point =
            PointManager.Instance.GetPoint(
                SpawnData.PendingSpawnPoint);

        if (point == null)
            return;

        PlayerMovement player =
            FindFirstObjectByType<PlayerMovement>();

        if (player == null)
            return;

        Vector2Int cell =
            GridManager.Instance.WorldToCell(
                point.position);

        player.SetCellPosition(cell);

        SpawnData.PendingSpawnPoint = null;
    }
}