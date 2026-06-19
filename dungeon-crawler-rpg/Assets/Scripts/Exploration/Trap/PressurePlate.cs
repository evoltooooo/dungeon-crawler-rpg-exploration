using UnityEngine;
using System.Collections;

public class PressurePlate : MonoBehaviour
{
    [SerializeField] private SpikeController spike;
    [SerializeField] private Transform snapPoint;

    private void OnTriggerEnter2D(Collider2D other)
{
    if (other.CompareTag("Box"))
    {
        spike.Open();

        // Langsung pindah ke tengah pressure plate
        other.transform.position = snapPoint.position;

        Vector2Int plateCell =
            GridManager.Instance.WorldToCell(snapPoint.position);

        PushableBox pushableBox =
            other.GetComponent<PushableBox>();

        if (pushableBox != null)
        {
            pushableBox.SetCurrentCell(plateCell);
            pushableBox.LockBox();
        }

        ResettableBox resettableBox =
            other.GetComponent<ResettableBox>();

        if (resettableBox != null)
        {
            resettableBox.LockBox();
        }

        Rigidbody2D rb =
            other.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.bodyType = RigidbodyType2D.Static;
        }
    }
}
}