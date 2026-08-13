using System.Collections;
using UnityEngine;

namespace Ejemplos.Corrutinas
{
    public class MovimientoSexy : MonoBehaviour
    {
        // El punto en el mundo al que se moverá el objeto.
        public Transform puntoDestino;
        // La velocidad a la que se moverá el objeto.
        public float velocidad = 1.0f;

        private bool enMovimiento = false;

        // Detectamos el clic para iniciar el movimiento.
        private void OnMouseDown()
        {
            // Solo iniciamos la corrutina si no está ya en movimiento.
            if (!enMovimiento && puntoDestino != null)
            {
                StartCoroutine(MoverHaciaDestino());
            }
        }

        private IEnumerator MoverHaciaDestino()
        {
            enMovimiento = true;
            Vector3 posicionInicial = transform.position;
            float tiempoTranscurrido = 0f;

            // Calculamos la distancia para determinar la duración del viaje.
            float duracionViaje = Vector3.Distance(posicionInicial, puntoDestino.position) / velocidad;

            while (tiempoTranscurrido < duracionViaje)
            {
                tiempoTranscurrido += Time.deltaTime;

                // Calculamos qué fracción del viaje hemos completado.
                float fraccionDelViaje = tiempoTranscurrido / duracionViaje;

                // Usamos Lerp para encontrar el punto actual en la trayectoria.
                transform.position = Vector3.Lerp(posicionInicial, puntoDestino.position, fraccionDelViaje);

                // Esperamos al siguiente frame antes de continuar el bucle.
                yield return null;
            }

            // Aseguramos que el objeto termine exactamente en el punto de destino.
            transform.position = puntoDestino.position;
            enMovimiento = false;
        }
    }
}