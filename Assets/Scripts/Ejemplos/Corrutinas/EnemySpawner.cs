using System.Collections;
using UnityEngine;

namespace Ejemplos.Corrutinas
{
    public class EnemySpawner : MonoBehaviour
    {
        public GameObject enemyPrefab; // El prefab del enemigo a instanciar
        public Transform[] spawnPoints; // Puntos donde pueden aparecer los enemigos
        //public Transform[] spawnPointsTwo; // Puntos donde pueden aparecer los enemigos
        public int enemyCount = 10; // Total de enemigos a crear
        public float spawnDelay = 0.5f; // Tiempo entre cada aparición

        void Start()
        {
            // Iniciamos la corrutina para que comience la secuencia
            StartCoroutine(SpawnEnemiesSequentially());

        }

        private IEnumerator SpawnEnemiesSequentially()
        {
            Debug.Log("Iniciando aparición de enemigos...");

            for (int i = 0; i < enemyCount; i++)
            {
                // Elegimos un punto de aparición al azar
                Transform randomSpawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];

                // Creamos una instancia del enemigo
                Instantiate(enemyPrefab, randomSpawnPoint.position, randomSpawnPoint.rotation);

                Debug.Log($"¡Enemigo {i} aparecio en coordenadas: {randomSpawnPoint.position}!");

                // Aquí está la magia: esperamos un tiempo antes de la siguiente iteración del bucle
                yield return new WaitForSeconds(spawnDelay);
            }

            Debug.Log("¡Todos los enemigos han aparecido!");
        }
    }

}