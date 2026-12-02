using System.Collections;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class UIFader : MonoBehaviour
{
    CanvasGroup _cg; Coroutine _c;
    void Awake()
    { _cg = GetComponent<CanvasGroup>(); _cg.alpha = 0;
        _cg.blocksRaycasts = false;
    }
    public void Show(float d = 0.3f) => FadeTo(1, d);
    public void Hide(float d = 0.3f) => FadeTo(0, d);
    public void Flash(float hold = 2.5f) { if (_c != null) StopCoroutine(_c); _c = StartCoroutine(FlashRoutine(hold)); }

    void FadeTo(float a, float d) { if (_c != null) StopCoroutine(_c); _c = StartCoroutine(Fade(a, d)); }
    IEnumerator Fade(float a, float d)
    {
        float a0 = _cg.alpha; _cg.blocksRaycasts = a > 0.5f;
        for (float t = 0; t < 1; t += Time.deltaTime / d) { _cg.alpha = Mathf.Lerp(a0, a, t); yield return null; }
        _cg.alpha = a;
    }
    IEnumerator FlashRoutine(float hold) { yield return Fade(1, 0.2f); yield return new WaitForSeconds(hold); yield return Fade(0, 0.4f); }
}