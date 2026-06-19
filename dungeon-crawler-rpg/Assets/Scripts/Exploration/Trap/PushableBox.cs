using UnityEngine;
using System.Collections;

public class PushableBox : MonoBehaviour
{

    [SerializeField] private float moveDuration = 0.20f;

    private bool isMoving;
    private Vector2Int currentCell;
    private bool isLocked;

    public bool IsMoving => isMoving;
    public Vector2Int CurrentCell => currentCell;

    private void Start()
    {
        currentCell =
            GridManager.Instance.WorldToCell(transform.position);

        transform.position =
            GridManager.Instance.CellToWorld(currentCell);
    }

    public void LockBox()
    {
    isLocked = true;
    }

    public void SetCurrentCell(Vector2Int cell)
    {
    currentCell = cell;
    }

    public bool CanPush(Vector2Int direction)
    {
        if (isLocked)
        return false;

    Vector2Int targetCell =
        currentCell + direction;

    return GridManager.Instance.IsWalkable(targetCell);
    }

   public IEnumerator Push(Vector2Int direction)
{
    if (isMoving || isLocked)
        yield break;

    isMoving = true;

    Vector2Int targetCell = currentCell + direction;

    Vector3 startPosition = transform.position;
    Vector3 targetPosition =
        GridManager.Instance.CellToWorld(targetCell);

    float elapsed = 0f;

    while (elapsed < moveDuration)
    {
        elapsed += Time.deltaTime;

        float t =
            Mathf.Clamp01(elapsed / moveDuration);

        transform.position =
            Vector3.Lerp(
                startPosition,
                targetPosition,
                t);

        yield return null;
    }

    transform.position = targetPosition;
    currentCell = targetCell;
    isMoving = false;

    
}

}
