using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Cinemachine;
using UnityEngine;

public class ScreenFader : MonoBehaviour
{
    public static ScreenFader Instance;

    [SerializeField] CanvasGroup canvasGroup;
    [SerializeField] float fadeDuration = 0.5f;
    [SerializeField] CinemachineCamera vcam;

    CinemachinePositionComposer composer;
    Vector3 originalDamping;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else
        {
            Destroy(gameObject);
            return;
        }

        if (vcam != null)
        {
            composer = vcam.GetComponent<CinemachinePositionComposer>();

            if (composer != null)
            {
                originalDamping = composer.Damping;
            }
        }
    }

    async Task Fade(float targetTransparency)
    {
        if (canvasGroup == null) return;

        float start = canvasGroup.alpha;
        float t = 0f;

        while (t < fadeDuration)
        {
            t += Time.deltaTime;

            canvasGroup.alpha =
                Mathf.Lerp(start, targetTransparency, t / fadeDuration);

            await Task.Yield();
        }

        canvasGroup.alpha = targetTransparency;
    }

    public async Task FadeOut()
    {
        SetDamping(Vector3.zero);
        await Fade(1f);
    }

    public async Task FadeIn()
    {
        await Fade(0f);
        SetDamping(originalDamping);
    }

    void SetDamping(Vector3 d)
    {
        if (composer == null) return;

        composer.Damping = d;
    }

    public void ForceCameraPosition(Transform player, Vector3 delta)
    {
        if (vcam == null) return;
        if (player == null) return;

        vcam.OnTargetObjectWarped(player, delta);
    }
}