using System.Threading.Tasks;
using UnityEngine;
using Unity.Cinemachine;

public class TeleportScene : MonoBehaviour
{
    private enum Direction
    {
        Up,
        Down,
        Left,
        Right,
        Teleport
    }

    [Header("Map")]
    [SerializeField] private PolygonCollider2D mapBoundry;

    [Header("Teleport")]
    [SerializeField] private Direction direction;
    [SerializeField] private Transform teleportTargetPosition;
    [SerializeField] private Vector2 teleportOffset;

    [Header("Settings")]
    [SerializeField] private float teleportCooldown = 0.5f;

    private CinemachineConfiner2D confiner;

    private static bool isTransitioning;
    private static float lastTeleportTime;

    private void Awake()
    {
        confiner =
            FindFirstObjectByType<CinemachineConfiner2D>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player"))
            return;

        if (isTransitioning)
            return;

        if (Time.time < lastTeleportTime + teleportCooldown)
            return;

        _ = FadeTransition(collision.gameObject);
    }

    private async Task FadeTransition(GameObject player)
    {
        if (FadeController.Instance == null)
        {
            Debug.LogError(
                "FadeController tidak ditemukan!"
            );
            return;
        }

        isTransitioning = true;

        PlayerMovement movement =
            player.GetComponent<PlayerMovement>();

        if (movement != null)
        {
            movement.enabled = false;
        }

        await FadeController.Instance.FadeOut();

        if (confiner != null && mapBoundry != null)
        {
            confiner.BoundingShape2D = mapBoundry;
            confiner.InvalidateBoundingShapeCache();
        }

        UpdatePlayerPosition(player);

        await Task.Delay(50);

        await FadeController.Instance.FadeIn();

        if (movement != null)
        {
            movement.enabled = true;
        }

        lastTeleportTime = Time.time;
        isTransitioning = false;
    }

    private void UpdatePlayerPosition(GameObject player)
    {
        if (player == null)
            return;

        Rigidbody2D rb =
            player.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }

        if (direction == Direction.Teleport)
        {
            if (teleportTargetPosition == null)
            {
                Debug.LogError(
                    "Teleport Target Position belum diisi!"
                );
                return;
            }

          Vector3 rawTarget =
        teleportTargetPosition.position +
        (Vector3)teleportOffset;

            Vector3 targetPos = rawTarget;

            Vector2Int targetCell = Vector2Int.zero;

            if (GridManager.Instance != null)
            {
                targetCell =
                    GridManager.Instance.WorldToCell(
                        rawTarget
                    );

                targetPos =
                    GridManager.Instance.CellToWorld(
                        targetCell
                    );
            }

            Vector3 oldPos =
                player.transform.position;

            PlayerMovement movement =
                player.GetComponent<PlayerMovement>();

            if (movement != null)
            {
                movement.SetCellPosition(targetCell);
            }
            else
            {
                player.transform.position = targetPos;
            }

            Physics2D.SyncTransforms();

            FadeController.Instance?.ForceCameraPosition(
                player.transform,
                targetPos - oldPos
            );

            return;
        }

        Vector3 pos =
            player.transform.position;

        switch (direction)
        {
            case Direction.Up:
                pos.y += 2f;
                break;

            case Direction.Down:
                pos.y -= 2f;
                break;

            case Direction.Left:
                pos.x -= 2f;
                break;

            case Direction.Right:
                pos.x += 2f;
                break;
        }

        if (rb != null)
        {
            rb.position = pos;
        }
        else
        {
            player.transform.position = pos;
        }

        Physics2D.SyncTransforms();
    }
}