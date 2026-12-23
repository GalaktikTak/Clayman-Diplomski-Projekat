using System.Collections;
using UnityEngine;
using TMPro;

[RequireComponent(typeof(CanvasGroup))]
public class TutorialUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI instructionText;

    [Header("Animation Settings")]
    [SerializeField] private float fadeDuration = 0.25f;

    private CanvasGroup canvasGroup;
    private Coroutine currentFadeRoutine;

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();

        // Ensure panel starts fully invisible
        canvasGroup.alpha = 0f;
        canvasGroup.blocksRaycasts = false;
        gameObject.SetActive(false);
    }

    public void Show(string message)
    {
        if (instructionText != null)
        {
            instructionText.text = message;
        }

        gameObject.SetActive(true);

        if (currentFadeRoutine != null) StopCoroutine(currentFadeRoutine);
        currentFadeRoutine = StartCoroutine(FadeCanvasGroup(canvasGroup.alpha, 1f));
    }

    public void Hide()
    {
        /*if (currentFadeRoutine != null) StopCoroutine(currentFadeRoutine);
        currentFadeRoutine = StartCoroutine(FadeAndDisable());*/
            if (currentFadeRoutine != null) StopCoroutine(currentFadeRoutine);

            // SAFETY FIX: Only start the coroutine if the GameObject is active in the scene.
            // If it was already deactivated or interrupted, we reset it instantly instead of throwing an error.
            if (gameObject.activeInHierarchy)
            {
                currentFadeRoutine = StartCoroutine(FadeAndDisable());
            }
            else
            {
                canvasGroup.alpha = 0f;
                canvasGroup.blocksRaycasts = false;
            }
    }

    private IEnumerator FadeCanvasGroup(float startAlpha, float targetAlpha)
    {
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, elapsed / fadeDuration);
            yield return null;
        }

        canvasGroup.alpha = targetAlpha;
    }

    private IEnumerator FadeAndDisable()
    {
        yield return FadeCanvasGroup(canvasGroup.alpha, 0f);
        gameObject.SetActive(false);
    }
}