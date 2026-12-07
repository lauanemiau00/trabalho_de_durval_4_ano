using UnityEngine;
using System.Collections;

public class TutorialPopup : MonoBehaviour
{
    public float tempoAntesDeSumir = 4f;
    public float duracaoFade = 1.5f;

    private CanvasGroup canvasGroup;

    void Start()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        StartCoroutine(FadeOut());
    }

    IEnumerator FadeOut()
    {
        yield return new WaitForSeconds(tempoAntesDeSumir);

        float tempo = 0f;
        float alphaInicial = canvasGroup.alpha;

        while (tempo < duracaoFade)
        {
            tempo += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(alphaInicial, 0f, tempo / duracaoFade);
            yield return null;
        }

        canvasGroup.alpha = 0f;
        gameObject.SetActive(false);
    }
}
