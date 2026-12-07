
using UnityEngine;
using System.Collections;

public class ModeIntroUI : MonoBehaviour
{
    [Header("Intro UI")]
    [SerializeField] private CanvasGroup introCanvasGroup;

    [Header("Timing")]
    [SerializeField] private float fadeInDuration = 0.5f;
    [SerializeField] private float displayDuration = 4f;
    [SerializeField] private float fadeOutDuration = 0.5f;

    private IEnumerator Start()
    {
        if (introCanvasGroup == null)
        {
            Debug.LogWarning("[ModeIntroUI] CanvasGroup is missing.");
            yield break;
        }

        // pause dat bish
        Time.timeScale = 0f;

        introCanvasGroup.alpha = 0f;
        introCanvasGroup.gameObject.SetActive(true);

        yield return Fade(0f, 1f, fadeInDuration);

        // hold dat bish
        yield return new WaitForSecondsRealtime(displayDuration);

        yield return Fade(1f, 0f, fadeOutDuration);

        introCanvasGroup.gameObject.SetActive(false);
        Time.timeScale = 1f;
    }

    private IEnumerator Fade(float startAlpha, float endAlpha, float duration)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(elapsed / duration);

            introCanvasGroup.alpha = Mathf.Lerp(
                startAlpha,
                endAlpha,
                progress
            );

            yield return null;
        }

        introCanvasGroup.alpha = endAlpha;
    }
}
