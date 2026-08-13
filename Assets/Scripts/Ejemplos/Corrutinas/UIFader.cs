using System.Collections;
using UnityEngine;

using UnityEngine.UI;

namespace Ejemplos.Corrutinas
{ 
public class UIFader : MonoBehaviour
{
    public CanvasGroup uiGroup;
    public float fadeDuration = 2.0f;

    void Start()
    {
        // Vamos a hacer un "fade in" (aparecer) para que sea más claro.
        // El Canvas Group deberá empezar con Alpha = 0 en el Inspector.
        StartCoroutine(FadeIn());
    }

    // Hecho para "Fade In" (aparecer)
    private IEnumerator FadeIn()
    {
        float elapsedTime = 0f;

        // Nos aseguramos de que el alfa inicial sea 0.
        uiGroup.alpha = 0f;

        while (elapsedTime < fadeDuration)
        {
            uiGroup.alpha = Mathf.Lerp(0f, 1f, elapsedTime / fadeDuration);

            elapsedTime += Time.deltaTime;
            yield return null;
        }

        // Nos aseguramos de que al final el alfa sea exactamente 1.
        uiGroup.alpha = 1f;
        Debug.Log("Fade In completado.");
    }
}
}