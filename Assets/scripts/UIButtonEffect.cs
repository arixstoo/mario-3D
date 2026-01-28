using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;

public class UIButtonEffect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private Vector3 originalScale;

    void Start()
    {
        originalScale = transform.localScale;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        StopAllCoroutines();
        StartCoroutine(ScaleTo(originalScale * 1.1f));
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        StopAllCoroutines();
        StartCoroutine(ScaleTo(originalScale));
    }

    IEnumerator ScaleTo(Vector3 target)
    {
        float timer = 0f;
        while (timer < 0.1f)
        {
            timer += Time.unscaledDeltaTime;
            transform.localScale = Vector3.Lerp(transform.localScale, target, timer / 0.1f);
            yield return null;
        }
        transform.localScale = target;
    }
}
