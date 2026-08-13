using System.Collections;
using UnityEngine;

public class CofreDelTesoro : MonoBehaviour
{
   
    public GameObject monedaPrefab;
    public int cantidadMonedas=2;
    private bool yaFueAbierto = false;
    public GameObject zonaDisparo;

    private void OnMouseDown()
    {
        if (yaFueAbierto) { return;}

        yaFueAbierto=true;

        StartCoroutine(AbrirCofre());
       

       
    }

    private IEnumerator AbrirCofre()
    {
        yield return new WaitForSeconds(3);

        for (int i = 0; i < cantidadMonedas; i++)

        {
            GameObject moneda=Instantiate(monedaPrefab, zonaDisparo.transform.position, Quaternion.identity);

            moneda.transform.rotation = Random.rotation;

            Vector3 fuerza = Vector3.up * Random.Range(1f, 4f);

            fuerza += new Vector3(Random.Range(-2.5f,2.5f), 0, Random.Range(-2.5f, 2.5f));

            Rigidbody rb = moneda.GetComponentInChildren<Rigidbody>();

            rb.AddForce(fuerza, ForceMode.Impulse);

            yield return new WaitForSeconds(1);
        
        }

    }
}