using UnityEngine;

public class GridManager : MonoBehaviour
{
    public static GridManager Instance { get; private set; }

    [Header("Grid")]
    [SerializeField] private Grid grid;

    [Header("Collision")]
    [SerializeField] private LayerMask blockingLayers;
    [SerializeField] private Vector2 collisionCheckSize = new(0.8f, 0.8f);

    public Grid Grid => grid;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (grid == null)
        {
            Debug.LogError(
                $"{nameof(GridManager)}: Grid reference is missing!",
                this);
        }
    }

    public Vector2Int WorldToCell(Vector3 worldPosition)
    {
        Vector3Int cell = grid.WorldToCell(worldPosition);

        return new Vector2Int(
            cell.x,
            cell.y);
    }

    public Vector3 CellToWorld(Vector2Int cell)
    {
        return grid.GetCellCenterWorld(
            new Vector3Int(
                cell.x,
                cell.y,
                0));
    }

    public bool IsWalkable(Vector2Int cell)
    {
        Vector3 worldPosition = CellToWorld(cell);

        return !Physics2D.OverlapBox(
            worldPosition,
            collisionCheckSize,
            0f,
            blockingLayers);
    }

    public bool IsOccupied(Vector2Int cell)
    {
        return !IsWalkable(cell);
    }
}