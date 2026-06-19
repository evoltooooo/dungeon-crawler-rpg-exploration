using System.Collections;
using UnityEngine;

public class FadeManager : MonoBehaviour
{
    public static FadeManager Instance;
    public bool IsFading { get; private set; }

    [SerializeField] private CanvasGroup blackScreen;

    [Header("Settings")]
    [SerializeField] private float fadeDuration = 1f;

    private void Awake()
    {
        Instance = this;
    }

    public IEnumerator FadeBlackIn()
    {
        yield return FadeRoutine(1f);
    }

    public IEnumerator FadeBlackOut()
    {
        yield return FadeRoutine(0f);
    }

    private IEnumerator FadeRoutine(float targetAlpha)
    {
        IsFading = true;

        float startAlpha = blackScreen.alpha;
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;

            blackScreen.alpha =
                Mathf.Lerp(
                    startAlpha,
                    targetAlpha,
                    elapsed / fadeDuration);

            yield return null;
        }

        blackScreen.alpha = targetAlpha;

        IsFading = false;
    }
}