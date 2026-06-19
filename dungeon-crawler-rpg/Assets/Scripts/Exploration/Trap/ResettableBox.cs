using UnityEngine;

public class ResettableBox : MonoBehaviour
{
    [SerializeField] private float invisibleTime = 0.1f;

    private float timer;

    private Vector3 startPosition;
    private Rigidbody2D rb;

    private bool locked;

    private void Awake()
    {
        startPosition = transform.position;
        rb = GetComponent<Rigidbody2D>();
    }

    public void LockBox()
    {
        locked = true;
    }

   public void ResetBox()
{
    if (locked)
        return;

    transform.position = startPosition;

    PushableBox pushableBox =
        GetComponent<PushableBox>();

    if (pushableBox != null)
    {
        Vector2Int cell =
            GridManager.Instance.WorldToCell(startPosition);

        pushableBox.SetCurrentCell(cell);
    }

    rb.linearVelocity = Vector2.zero;
    rb.angularVelocity = 0f;
}

    private void OnBecameInvisible()
    {
        timer = invisibleTime;
    }

    private void OnBecameVisible()
    {
        timer = 0f;
    }

    private void Update()
    {
        if (locked)
            return;

        if (timer > 0)
        {
            timer -= Time.deltaTime;

            if (timer <= 0)
            {
                ResetBox();
            }
        }
    }
}