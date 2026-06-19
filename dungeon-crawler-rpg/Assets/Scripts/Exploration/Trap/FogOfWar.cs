using UnityEngine;
using UnityEngine.Tilemaps;

public class FogOfWar : MonoBehaviour
{
    public Tilemap fogTilemap;
    public Transform player;

    public int revealRadius = 2;

    private void Update()
    {
        RevealArea();
    }

    void RevealArea()
    {
        Vector3Int playerCell =
            fogTilemap.WorldToCell(player.position);

        for(int x = -revealRadius; x <= revealRadius; x++)
        {
            for(int y = -revealRadius; y <= revealRadius; y++)
            {
                Vector3Int cell =
                    new Vector3Int(
                        playerCell.x + x,
                        playerCell.y + y,
                        0
                    );

                fogTilemap.SetTile(cell, null);
            }
        }
    }
}