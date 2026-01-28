using UnityEngine;

using System.Collections;
using TMPro;

public class UIPopupEffect : MonoBehaviour
{
    private Vector3 originalScale;

    void Awake()
    {
        originalScale = transform.localScale;
    }

    void OnEnable()
    {
        transform.localScale = Vector3.zero;
        StartCoroutine(AnimatePopUp());
    }

    IEnumerator AnimatePopUp()
    {
        float duration = 0.5f;
        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.unscaledDeltaTime; // Use unscaled because game is paused
            float t = timer / duration;
            // Elastic Ease Out effect
            float scale = Mathf.Sin(-13 * (t + 1) * Mathf.PI / 2) * Mathf.Pow(2, -10 * t) + 1;
            
            transform.localScale = originalScale * scale;
            yield return null;
        }

        transform.localScale = originalScale;
    }
}
