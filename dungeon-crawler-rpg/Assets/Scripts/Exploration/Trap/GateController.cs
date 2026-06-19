using UnityEngine;

public class GateController : MonoBehaviour
{
    private Animator animator;
    private Collider2D gateCollider;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        gateCollider = GetComponent<Collider2D>();
    }

    public void OpenGate()
    {
        animator.SetBool("Open", true);
    }

    // Animation Event
    public void DisableCollider()
    {
        gateCollider.enabled = false;
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
