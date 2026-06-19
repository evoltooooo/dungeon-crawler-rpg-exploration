using UnityEngine;

public class PlayerInteract : MonoBehaviour
{
    private InteractionDetector detector;

    private void Awake()
    {
        detector = GetComponentInChildren<InteractionDetector>();
    }

    private void OnEnable()
    {
          Debug.Log("PLAYER INTERACT ENABLE");
         if (InputManager.Instance != null)
    {
        InputManager.Instance.OnInteract += Interact;
    }
    }

    private void OnDisable()
    {
        if (InputManager.Instance != null)
        {
            InputManager.Instance.OnInteract -= Interact;
        }
    }

    private void Interact()
    {
          if (detector == null)
        return;

    if (detector.CurrentChest != null)
    {
        detector.CurrentChest.Open();
        return;
    }

    if (detector.CurrentTeleportPortal != null)
    {
        detector.CurrentTeleportPortal.Interact();
        return;
    }
    }
}