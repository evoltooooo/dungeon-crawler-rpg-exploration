using UnityEngine;

namespace LostMemories.Combat
{
    public class PlayerPositionLoader : MonoBehaviour
    {
        private void Start()
        {
            Invoke(nameof(LoadPosition), 0.2f);
        }

        private void LoadPosition()
        {
            if(PlayerRuntime.Instance == null)
                return;

            if(PlayerRuntime.Instance.HasPosition())
            {
                transform.position =
                    PlayerRuntime.Instance.GetSavedPosition();

                Physics2D.SyncTransforms();

                Debug.Log("RESTORE PLAYER : " + transform.position);
            }
        }
    }
}