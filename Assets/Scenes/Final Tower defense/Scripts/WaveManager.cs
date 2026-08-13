using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    public static WaveManager Instance { get; private set; }

    [Header("Configuración de Oleadas")]
    public List<Sistemadeolas> waves;
    public Transform spawnPoint;
    public Transform targetPoint;

    private int currentWaveIndex = 0;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void StartNextWave()
    {
        if (currentWaveIndex >= waves.Count)
        {
            GameManager.Instance.SetState(GameState.Victory);
            return;
        }

        StartCoroutine(SpawnWaveRoutine(waves[currentWaveIndex]));
    }

    private IEnumerator SpawnWaveRoutine(Sistemadeolas wave)
    {
        GameManager.Instance.SetState(GameState.SpawningWave);

        foreach (Sistemadeolas.SpawnEntry entry in wave.enemies)
        {
            for (int i = 0; i < entry.amount; i++)
            {
                SpawnEnemy(entry.enemy);
                yield return new WaitForSeconds(entry.spawnDelay);
            }
        }

        GameManager.Instance.SetState(GameState.WaveInProgress);
    }

    private void SpawnEnemy(EnemyData enemyData)
    {
        if (enemyData == null || enemyData.prefab == null) return;

        GameObject enemyObj = Instantiate(enemyData.prefab, spawnPoint.position, Quaternion.identity);
        EnemyBase enemyComp = enemyObj.GetComponent<EnemyBase>();

        if (enemyComp != null)
        {
            enemyComp.Setup(enemyData, targetPoint);
            GameManager.Instance.RegisterEnemySpawned();
        }
    }

    public void OnWaveCleared()
    {
        currentWaveIndex++;
        if (currentWaveIndex < waves.Count)
        {
            StartNextWave();
        }
        else
        {
            GameManager.Instance.SetState(GameState.Victory);
        }
    }
}