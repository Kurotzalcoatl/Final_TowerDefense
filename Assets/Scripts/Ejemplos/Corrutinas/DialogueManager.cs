using System.Collections;
using UnityEngine;
using TMPro;

namespace Ejemplos.Corrutinas
{
    public class DialogueManager : MonoBehaviour
    {
        public TextMeshProUGUI dialogueText; // El campo de texto para mostrar el diálogo
        private string[] sentences = {
        "¡Hola, aventurero!",
        "Necesito tu ayuda para encontrar un artefacto perdido.",
        "¿Aceptas la misión?"
    };

        void Start()
        {
            StartCoroutine(DisplayDialogue());
        }

        private IEnumerator DisplayDialogue()
        {
            foreach (string sentence in sentences)
            {
                dialogueText.text = sentence;

                // Pausamos la corrutina aquí y solo continuará cuando la función anónima devuelva 'true'.
                // En este caso, cuando el jugador presione la tecla Espacio.
                yield return new WaitUntil(() => Input.GetKeyDown(KeyCode.Space));

                // Pequeña pausa para evitar que un solo toque pase varias líneas
                yield return new WaitForSeconds(0.1f);
            }

            dialogueText.text = "¡Excelente! Buena suerte.";
        }
    }
}
