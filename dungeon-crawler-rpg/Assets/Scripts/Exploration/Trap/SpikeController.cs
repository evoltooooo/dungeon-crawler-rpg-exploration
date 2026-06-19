using UnityEngine;

public class SpikeController : MonoBehaviour
{
    private Animator animator;
    private Collider2D col;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        col = GetComponent<Collider2D>();

        // awalnya mati (spike masuk)
        col.enabled = false;
    }

    public void Open()
    {
        animator.SetBool("Active", true);
    }

    public void Close()
    {
        animator.SetBool("Active", false);
    }

    // dipanggil dari Animation Event
    public void EnableCollider()
    {
        col.enabled = true;
    }

    public void DisableCollider()
    {
        col.enabled = false;
    }
}