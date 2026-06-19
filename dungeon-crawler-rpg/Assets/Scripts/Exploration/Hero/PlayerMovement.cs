using System.Collections;
using UnityEngine;
using LostMemories.Combat;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveDuration = 0.15f;

    private Rigidbody2D rb;
    private Animator animator;
    private bool isControlLocked;

    private bool isMoving;

    private Vector2 facingDirection = Vector2.down;
    private Vector2Int currentCell;

    public bool IsMoving => isMoving;
    public Vector2 FacingDirection => facingDirection;
    public Vector2Int CurrentCell => currentCell;


    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        if (PlayerManager.Instance != null)
        {
            PlayerManager.Instance.Register(this);
        }
    }

    private void Start()
    {
        currentCell = GridManager.Instance.WorldToCell(transform.position);

        transform.position =
            GridManager.Instance.CellToWorld(currentCell);
    }

    private void Update()
    {

        if (InputManager.Instance == null)
            return;

        if (isControlLocked)
        {
            animator.SetBool("isWalking", false);
            return;
        }

        if (GameManager.Instance.CurrentState != GameState.Exploration)
        {
            animator.SetBool("isWalking", false);
            return;
        }

        if (isMoving)
            return;

        Vector2 input = GetMoveInput();

        if (input == Vector2.zero)
        {
            animator.SetBool("isWalking", false);
            return;
        }

        TryMove(input);
    }

    private Vector2 GetMoveInput()
    {
        Vector2 raw = InputManager.Instance.Move;

        if (Mathf.Abs(raw.x) > Mathf.Abs(raw.y))
        {
            return new Vector2(
                Mathf.Sign(raw.x),
                0f);
        }

        if (Mathf.Abs(raw.y) > 0f)
        {
            return new Vector2(
                0f,
                Mathf.Sign(raw.y));
        }

        return Vector2.zero;
    }

    private void TryMove(Vector2 direction)
    {
        facingDirection = direction;

        UpdateAnimator(direction);

        Vector2Int moveDirection =
            Vector2Int.RoundToInt(direction);

        Vector2Int targetCell =
            currentCell + moveDirection;

        PushableBox box =
        GetBoxAtCell(targetCell);

        if (box != null)
        {
            if (!box.CanPush(moveDirection))
            {
                animator.SetBool("isWalking", false);
                return;
            }

            StartCoroutine(
                PushAndMove(
                    box,
                    moveDirection,
                    targetCell));

            return;
        }

        if (!GridManager.Instance.IsWalkable(targetCell))
        {
            animator.SetBool("isWalking", false);
            return;
        }

        animator.SetBool("isWalking", true);

        StartCoroutine(MoveRoutine(targetCell));
    }


    public IEnumerator MoveToCell(Vector2Int targetCell)
    {
        yield return MoveRoutine(targetCell);
    }

    private IEnumerator MoveRoutine(Vector2Int targetCell)
    {
        isMoving = true;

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

        Debug.Log("Player Berhasil Pindah Grid");

        if (EncounterManager.Instance != null)
        {
            if (EncounterManager.Instance.AddStep())
            {
                Debug.Log("Battle Start!");

                UnityEngine.SceneManagement.SceneManager
                    .LoadScene("Battle");
            }
        }

        isMoving = false;


        animator.SetBool(
            "isWalking",
            GetMoveInput() != Vector2.zero);
    }

    private IEnumerator PushAndMove(
     PushableBox box,
    Vector2Int direction,
    Vector2Int playerTargetCell)
    {
        isMoving = true;

        StartCoroutine(box.Push(direction));

        yield return StartCoroutine(
            MoveRoutine(playerTargetCell));

        isMoving = false;
    }

    private void UpdateAnimator(Vector2 direction)
    {
        animator.SetFloat("InputX", direction.x);
        animator.SetFloat("InputY", direction.y);

        animator.SetFloat("LastInputX", direction.x);
        animator.SetFloat("LastInputY", direction.y);
    }

    public void SetCellPosition(Vector2Int targetCell)
    {
        currentCell = targetCell;

        Vector3 worldPos =
            GridManager.Instance.CellToWorld(targetCell);

        transform.position = worldPos;

        rb.position = worldPos;

        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;

        isMoving = false;
    }

    public void FaceDirection(Vector2 direction)
    {
        facingDirection = direction;

        animator.SetFloat("LastInputX", direction.x);
        animator.SetFloat("LastInputY", direction.y);

        animator.SetFloat("InputX", 0f);
        animator.SetFloat("InputY", 0f);
    }

    private PushableBox GetBoxAtCell(Vector2Int cell)
    {
        PushableBox[] boxes =
            FindObjectsByType<PushableBox>(
                FindObjectsSortMode.None);

        foreach (PushableBox box in boxes)
        {
            if (box.CurrentCell == cell)
                return box;
        }

        return null;
    }

    public void SetControlLock(bool locked)
    {
        isControlLocked = locked;

        if (locked)
        {
            isMoving = false;
            animator.SetBool("isWalking", false);
        }
    }

}