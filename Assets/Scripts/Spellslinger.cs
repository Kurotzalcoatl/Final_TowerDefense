using UnityEngine;

public class Spellslinger : MonoBehaviour
{
    public InfoHabilidad habilidad;
    private void Start()
    {
        if (habilidad != null)
        {
            Debug.Log($"Habilidad Disparada: {habilidad.habilityName}\n" + $"Coste de Mana: {habilidad.manaCost}\n" + $"Daño : {habilidad.magicDamage}\n" + $"Detalles: {habilidad.info}");

        }
        else
        {
            Debug.Log("No se ha encontrado ningun hechizo"); 
        }
    }   



}
