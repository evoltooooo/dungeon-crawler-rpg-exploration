using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class NPCController : MonoBehaviour
{
    [SerializeField] private string npcId;

    [Header("Movement")]
    [SerializeField] private float moveDuration = 0.15f;

    private Rigidbody2D rb;
    private Animator animator;

    private bool isMoving;
    private Vector2Int currentCell;

    public string NPCId => npcId;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    private void Start()
    {
        currentCell =
            GridManager.Instance.WorldToCell(
                transform.position);
    }

    public void SetCellPosition(Vector2Int cell)
    {
        currentCell = cell;

        Vector3 worldPos =
            GridManager.Instance.CellToWorld(cell);

        transform.position = worldPos;

        rb.position = worldPos;
    }

    public IEnumerator MoveToCell(Vector2Int targetCell)
    {
        while (currentCell != targetCell)
        {
            Vector2Int direction =
                targetCell - currentCell;

            direction.x = Mathf.Clamp(direction.x, -1, 1);
            direction.y = Mathf.Clamp(direction.y, -1, 1);

            if (Mathf.Abs(direction.x) > 0)
                direction.y = 0;

            UpdateAnimator(direction);

            yield return MoveRoutine(currentCell + direction);
        }
    }

    private IEnumerator MoveRoutine(Vector2Int targetCell)
    {
        isMoving = true;

        if (animator != null)
        {
            animator.SetBool("isWalking", true);
        }

        Vector3 startPosition =
            transform.position;

        Vector3 targetPosition =
            GridManager.Instance.CellToWorld(targetCell);

        float elapsed = 0f;

        while (elapsed < moveDuration)
        {
            elapsed += Time.deltaTime;

            float t =
                Mathf.Clamp01(elapsed / moveDuration);

            rb.MovePosition(
                Vector3.Lerp(
                    startPosition,
                    targetPosition,
                    t));

            yield return null;
        }

        rb.MovePosition(targetPosition);

        currentCell = targetCell;

        if (animator != null)
        {
            animator.SetBool("isWalking", false);
        }

        isMoving = false;
    }

    public void FaceDirection(Vector2 direction)
    {
        animator.SetFloat("LastInputX", direction.x);

        animator.SetFloat("LastInputY", direction.y);
    }
    
    private void UpdateAnimator(Vector2 direction)
    {
        if (animator == null)
            return;

        animator.SetFloat("InputX", direction.x);
        animator.SetFloat("InputY", direction.y);

        animator.SetFloat("LastInputX", direction.x);
        animator.SetFloat("LastInputY", direction.y);
    }
}