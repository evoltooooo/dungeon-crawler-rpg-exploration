using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    public static PlayerManager Instance;

    private PlayerMovement player;


    private void Awake()
    {
        Instance = this;

        player = FindFirstObjectByType<PlayerMovement>();
    }

    public void Register(PlayerMovement playerRef)
    {
        player = playerRef;
    }

    public PlayerMovement Player
    {
        get
        {
            if (player == null)
            {
                player = FindFirstObjectByType<PlayerMovement>();

                Debug.Log("RE-FETCH PLAYER = " + player);
            }

            return player;
        }
    }
}