using UnityEngine;

public class MinimapFollow : MonoBehaviour
{
    public Transform player;

    private void LateUpdate()
    {
        transform.position = new Vector3(
            player.position.x,
            player.position.y,
            -10
        );
    }
}