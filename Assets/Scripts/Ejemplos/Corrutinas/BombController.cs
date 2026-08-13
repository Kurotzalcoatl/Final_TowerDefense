using System.Collections;
using UnityEngine;

namespace Ejemplos.Corrutinas
{


    public class BombController : MonoBehaviour
    {
        public float tiempoParaExplotar = 10.0f;
        private Coroutine corrutinaDeDesactivacion;
        private bool bombaDesactivada = false;

        void Start()
        {
            // Iniciamos la corrutina principal que controla la explosión.
            StartCoroutine(CuentaRegresiva());
        }

        private IEnumerator CuentaRegresiva()
        {
            Debug.Log("¡La bomba ha sido activada! Tienes " + tiempoParaExplotar + " segundos para desactivarla...");

            // Iniciamos la corrutina que escucha la entrada del jugador Y guardamos la referencia.
            corrutinaDeDesactivacion = StartCoroutine(EsperarDesactivacion());

            // La cuenta regresiva principal espera el tiempo límite.
            yield return new WaitForSeconds(tiempoParaExplotar);

            // Si al pasar el tiempo, la bomba no ha sido desactivada...
            if (!bombaDesactivada)
            {
                Debug.LogWarning("¡Tiempo agotado!");

                // ¡Detenemos la corrutina que escuchaba al jugador! Ya no puede desactivarla.
                StopCoroutine(corrutinaDeDesactivacion);

                // Simulamos la explosión.
                Explotar();
            }
        }

        private IEnumerator EsperarDesactivacion()
        {
            Debug.Log("Presiona la tecla [E] para desactivar la bomba.");

            // La corrutina se congela aquí hasta que el jugador presione la tecla 'E'.
            yield return new WaitUntil(() => Input.GetKeyDown(KeyCode.E));

            // Si el jugador presiona la tecla a tiempo, el código continúa aquí.
            bombaDesactivada = true;
            Debug.Log("¡BOMBA DESACTIVADA! Buen trabajo.");
        }

        private void Explotar()
        {
            // Aquí iría el código de la explosión (efectos de partículas, sonido, etc.)
            Debug.LogError("💥 ¡BOOOOOOM! 💥");
            // Desactivamos el objeto para que parezca que fue destruido.
            gameObject.SetActive(false);
        }
    }
}