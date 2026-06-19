using System.Collections;
using UnityEngine;
using Unity.Cinemachine;

public class MapTransition : MonoBehaviour
{
    [SerializeField] PolygonCollider2D mapBoundry;
    [SerializeField] Direction direction;
    [SerializeField] Transform teleportTargetPosition;

    CinemachineConfiner2D confiner;

    private bool isTransitioning;

    enum Direction { Up, Down, Left, Right, Teleport }

    private void Awake()
    {
        confiner = FindFirstObjectByType<CinemachineConfiner2D>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isTransitioning) return;

        if (collision.gameObject.CompareTag("Player"))
        {
            FadeTransition(collision.gameObject);

            // MapController_Manual.Instance?.HighlightArea(mapBoundry.name);
            // MapController_Dynamic.Instance?.UpdateCurrentArea(mapBoundry.name);
        }
    }

    async void FadeTransition(GameObject player)
    {
        isTransitioning = true;

        await ScreenFader.Instance.FadeOut();

        Vector3 oldPosition = player.transform.position;

        UpdatePlayerPosition(player);

        Vector3 delta = player.transform.position - oldPosition;

        if (confiner != null)
        {
            confiner.BoundingShape2D = mapBoundry;
            confiner.InvalidateBoundingShapeCache();
        }

        if (ScreenFader.Instance != null)
        {
            ScreenFader.Instance.ForceCameraPosition(player.transform, delta);
        }

        await ScreenFader.Instance.FadeIn();

        isTransitioning = false;
    }

    void UpdatePlayerPosition(GameObject player)
    {
        PlayerMovement movement = player.GetComponent<PlayerMovement>();

        if (movement == null)
        {
            Debug.LogError("PlayerMovement tidak ditemukan di Player!");
            return;
        }

        if (direction == Direction.Teleport)
        {
            Vector2Int teleportCell =
                GridManager.Instance.WorldToCell(teleportTargetPosition.position);

            movement.SetCellPosition(teleportCell);

            return;
        }

        Vector2Int moveDirection = Vector2Int.zero;

        switch (direction)
        {
            case Direction.Up:
                moveDirection = Vector2Int.up * 2;
                break;

            case Direction.Down:
                moveDirection = Vector2Int.down * 2;
                break;

            case Direction.Left:
                moveDirection = Vector2Int.left * 2;
                break;

            case Direction.Right:
                moveDirection = Vector2Int.right * 2;
                break;
        }

        Vector2Int targetCell = movement.CurrentCell + moveDirection;

        movement.SetCellPosition(targetCell);
    }
}