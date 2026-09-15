using System.Collections;
using UnityEngine;

/// <summary>Short, unscaled presentation transitions; scene loading stays in MainMenuUI.</summary>
public sealed class MainMenuPresentation : MonoBehaviour
{
    public CanvasGroup logo;
    public CanvasGroup navigation;
    public CanvasGroup loading;

    private void OnEnable()
    {
        logo.alpha = 0;
        navigation.alpha = 0;
        navigation.interactable = navigation.blocksRaycasts = true;
        loading.alpha = 0;
        loading.blocksRaycasts = false;
        loading.gameObject.SetActive(false);
        StartCoroutine(Reveal());
    }

    private IEnumerator Reveal()
    {
        for (float t = 0; t < .3f; t += Time.unscaledDeltaTime)
        {
            logo.alpha = Mathf.SmoothStep(0, 1, t / .3f);
            navigation.alpha = logo.alpha;
            yield return null;
        }
        logo.alpha = navigation.alpha = 1;
    }

    public void BeginLoading()
    {
        StopAllCoroutines();
        logo.alpha = 1;
        navigation.interactable = navigation.blocksRaycasts = false;
        loading.gameObject.SetActive(true);
        StartCoroutine(ShowLoading());
    }

    private IEnumerator ShowLoading()
    {
        float initialAlpha = navigation.alpha;
        for (float t = 0; t < .18f; t += Time.unscaledDeltaTime)
        {
            float blend = Mathf.SmoothStep(0, 1, t / .18f);
            navigation.alpha = initialAlpha * (1 - blend);
            loading.alpha = blend;
            yield return null;
        }
        navigation.alpha = 0;
        loading.alpha = 1;
    }
}
