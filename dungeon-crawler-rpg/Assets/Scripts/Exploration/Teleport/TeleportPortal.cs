using UnityEngine;

public class TeleportPortal : MonoBehaviour
{
    [SerializeField] private int teleportId;

    [SerializeField] private string targetScene;

    [SerializeField] private string targetSpawnPoint;

    private bool playerInside;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = false;
        }
    }

    public void Interact()
    {
        if (!playerInside)
            return;

        TeleportManager.Instance.UnlockTeleport(
            teleportId,
            targetScene,
            targetSpawnPoint);

        Debug.Log($"Teleport {teleportId} unlocked");
    }
}