using System.Collections;
using UnityEngine;

namespace Ejemplos.Corrutinas
{ 
public class DesvanecimientoMagico : MonoBehaviour
{
    // Duración en segundos que tardará el objeto en desvanecerse.
    public float duracionFade = 2.0f;

    private Renderer objetoRenderer;

    void Start()
    {
        // Obtenemos el componente Renderer para poder acceder al material.
        objetoRenderer = GetComponent<Renderer>();
    }

    // Este método se activa cuando hacemos clic sobre el objeto.
    private void OnMouseDown()
    {
        // Iniciamos la corrutina que hará el efecto de desvanecimiento.
        StartCoroutine(EfectoFadeOut());
    }

    private IEnumerator EfectoFadeOut()
    {
        // Desactivamos el collider para no poder volver a clickearlo.
        GetComponent<Collider>().enabled = false;

        float tiempoTranscurrido = 0f;
        Color colorInicial = objetoRenderer.material.color;

        // El bucle se ejecutará hasta que el tiempo transcurrido alcance la duración deseada.
        while (tiempoTranscurrido < duracionFade)
        {
            // Incrementamos el tiempo con el tiempo que pasó desde el último frame.
            tiempoTranscurrido += Time.deltaTime;

            // Calculamos el nuevo valor de alfa (transparencia).
            // Lerp interpola linealmente entre dos valores.
            float nuevoAlfa = Mathf.Lerp(1f, 0f, tiempoTranscurrido / duracionFade);

            // Asignamos el nuevo color con el alfa modificado.
            objetoRenderer.material.color = new Color(colorInicial.r, colorInicial.g, colorInicial.b, nuevoAlfa);

            // Pausamos la corrutina hasta el siguiente frame.
            yield return null;
        }

        // Opcional: Una vez que es invisible, podemos desactivar el objeto.
        gameObject.SetActive(false);
    }
}
}