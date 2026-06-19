using UnityEngine;
using UnityEngine.Tilemaps;

public class FogReveal : MonoBehaviour
{
    [SerializeField]
    private Tilemap fogTilemap;

    [SerializeField]
    private int revealRadius;

    public void Reveal(Vector3 worldPos)
    {
        Vector3Int center =
            fogTilemap.WorldToCell(worldPos);

        //     for (int x = -revealRadius; x <= revealRadius; x++)
        //     {
        //     for (int y = -revealRadius; y <= revealRadius; y++)
        //     {
        //         float distance =
        //             Mathf.Sqrt(x * x + y * y);

        //         if (distance > revealRadius)
        //             continue;

        //         Vector3Int pos =
        //             new Vector3Int(
        //                 center.x + x,
        //                 center.y + y,
        //                 0);

        //         fogTilemap.SetTile(pos, null);
        //     }
        // }

        for (int x = -revealRadius; x <= revealRadius; x++)
        {
            for (int y = -revealRadius; y <= revealRadius; y++)
            {
                Vector3Int pos =
                    new Vector3Int(
                        center.x + x,
                        center.y + y,
                        0);

                fogTilemap.SetTile(pos, null);
            }
        }
    }
}