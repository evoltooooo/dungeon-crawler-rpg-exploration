using UnityEngine;

public class PlayerFogReveal : MonoBehaviour
{
    [SerializeField]
    private FogReveal fogReveal;

    private void Update()
    {
        fogReveal.Reveal(
            transform.position);
    }
}