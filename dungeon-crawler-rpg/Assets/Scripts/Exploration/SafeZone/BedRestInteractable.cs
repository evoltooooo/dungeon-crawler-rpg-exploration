using UnityEngine;
using UnityEngine.InputSystem;
using LostMemories.Combat;

public class BedRestInteractable : MonoBehaviour
{
    [Header("Interaction")]
    [SerializeField] private GameObject interactHint;

    private bool playerInRange;

    private void Awake()
    {
        if (interactHint != null)
            interactHint.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerInRange = true;

        if (interactHint != null)
            interactHint.SetActive(true);

        Debug.Log("Player masuk area kasur. Tekan E untuk Rest.");
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerInRange = false;

        if (interactHint != null)
            interactHint.SetActive(false);

        Debug.Log("Player keluar area kasur.");
    }

    private void Update()
    {
        if (!playerInRange)
            return;

        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            Rest();
        }
    }

    private void Rest()
    {
        if (PlayerRuntime.Instance == null)
        {
            Debug.LogWarning("PlayerRuntime.Instance belum ada di scene.");
            return;
        }

        PlayerRuntime.Instance.Rest();

        Debug.Log("Player berhasil Rest dari kasur.");
    }
}