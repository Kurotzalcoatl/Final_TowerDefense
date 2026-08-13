using System.Collections;
using UnityEngine;

public class EjemploCorrutinas : MonoBehaviour
{
    Coroutine miCorrutinaEnEjecucion;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        StartCoroutine(CorrutinaDeCaminado());
        miCorrutinaEnEjecucion = StartCoroutine(Nombre());

    }

    // Update is called once per frame
    void Update()
    {
        //MetodoEnParalelo();

    }

    private IEnumerator Nombre()
    {
        for (int i = 0; i < 10; i++)
        {
            Debug.Log(i);
            yield return new WaitForSeconds(2f);
        }
    }

    void MetodoEnParalelo()
    {
        Debug.Log("Este es un metodo en paralelo.");
    }

    IEnumerator CorrutinaDeCaminado()
    {

        float tiempoDeEspera = 10f;
        Debug.Log("Camino dos pasos");
        yield return new WaitForSeconds(tiempoDeEspera);
        Debug.Log($"Pasaron: {tiempoDeEspera} segundos, continuo caminando");
        StopCoroutine(miCorrutinaEnEjecucion);
    }


}
