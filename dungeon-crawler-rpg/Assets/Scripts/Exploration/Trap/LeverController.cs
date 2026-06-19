using UnityEngine;
using Unity.Cinemachine;
using System.Collections;

public class LeverController : MonoBehaviour
{
    [SerializeField] private GateController gate;
    [SerializeField] private GameObject interactIcon;

    [Header("Camera")]
    [SerializeField] private bool useCameraCutscene;
    [SerializeField] private CinemachineCamera playerCam;
    [SerializeField] private CinemachineCamera gateCam;

    private Animator animator;
    private bool activated;

    private void Awake()
    {
        animator = GetComponent<Animator>();

        if (interactIcon != null)
            interactIcon.SetActive(false);
    }

    public void ShowIcon()
    {
        if (activated) return;

        if (interactIcon != null)
            interactIcon.SetActive(true);
    }

    public void HideIcon()
    {
        if (interactIcon != null)
            interactIcon.SetActive(false);
    }

    public void Interact()
    {
        if (activated) return;

        if (useCameraCutscene)
        {
            StartCoroutine(LeverSequence());
        }
        else
        {
            ActivateNormally();
        }
    }

    private void ActivateNormally()
    {
        activated = true;

        animator.SetBool("Activated", true);
        gate.OpenGate();

        HideIcon();

        Debug.Log("LEVER ACTIVATED");
    }

    private IEnumerator LeverSequence()
    {
        activated = true;

        animator.SetBool("Activated", true);
        HideIcon();

        yield return new WaitForSeconds(0f);

        gateCam.Priority = 20;
        playerCam.Priority = 10;

        yield return new WaitForSeconds(1f);

        gate.OpenGate();

        yield return new WaitForSeconds(1.5f);

        playerCam.Priority = 20;
        gateCam.Priority = 10;

        Debug.Log("LEVER ACTIVATED");
    }
}