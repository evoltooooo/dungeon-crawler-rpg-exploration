using System.Threading.Tasks;
using UnityEngine;
using Unity.Cinemachine;

public class FadeController : MonoBehaviour
{
    public static FadeController Instance;

    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private float fadeDuration = 0.5f;
    [SerializeField] private CinemachineCamera virtualCamera;
    [SerializeField] private GameObject minimapUI;

    private CinemachinePositionComposer composer;
    private Vector3 originalDamping;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        if (virtualCamera != null)
        {
            composer =
                virtualCamera.GetComponent<CinemachinePositionComposer>();

            if (composer != null)
            {
                originalDamping = composer.Damping;
            }
        }
    }

    private async Task Fade(float targetAlpha)
    {
        float startAlpha = canvasGroup.alpha;
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;

            canvasGroup.alpha =
                Mathf.Lerp(
                    startAlpha,
                    targetAlpha,
                    elapsed / fadeDuration);

            await Task.Yield();
        }

        canvasGroup.alpha = targetAlpha;
    }

    public async Task FadeOut()
    {
       if (minimapUI != null)
        minimapUI.SetActive(false);

    await Fade(1f);

    SetDamping(Vector3.zero);
    }

    public async Task FadeIn()
    {
         await Fade(0f);

    if (minimapUI != null)
        minimapUI.SetActive(true);

    SetDamping(originalDamping);
    }

    private void SetDamping(Vector3 damping)
    {
        if (composer == null)
            return;

        composer.Damping = damping;
    }

    public void ForceCameraPosition(
        Transform player,
        Vector3 delta)
    {
        if (virtualCamera != null)
        {
            virtualCamera.OnTargetObjectWarped(
                player,
                delta);
        }
    }
}