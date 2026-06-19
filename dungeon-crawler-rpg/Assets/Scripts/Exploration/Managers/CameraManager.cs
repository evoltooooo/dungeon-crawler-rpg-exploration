using System.Collections;
using UnityEngine;

public class CameraManager : MonoBehaviour
{
    public static CameraManager Instance;

    [SerializeField]
    private Camera targetCamera;

    [SerializeField]
    private float panDuration = 1f;

    private void Awake()
    {
        Instance = this;
    }

    public IEnumerator PanTo(Transform target)
    {
        Vector3 start =
            targetCamera.transform.position;

        Vector3 end =
            target.position;

        end.z = start.z;

        float elapsed = 0f;

        while (elapsed < panDuration)
        {
            elapsed += Time.deltaTime;

            targetCamera.transform.position =
                Vector3.Lerp(
                    start,
                    end,
                    elapsed / panDuration);

            yield return null;
        }

        targetCamera.transform.position = end;
    }
}