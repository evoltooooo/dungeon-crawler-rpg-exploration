using UnityEngine;

[RequireComponent(typeof(PolygonCollider2D))]
public class CameraBoundArea : MonoBehaviour
{
    public PolygonCollider2D Bound { get; private set; }

    private void Awake()
    {
        Bound = GetComponent<PolygonCollider2D>();
    }

    public bool Contains(Vector3 worldPosition)
    {
        return Bound.OverlapPoint(worldPosition);
    }
}