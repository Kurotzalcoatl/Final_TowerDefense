using UnityEngine;

public enum GameState { WaitingToStart, SpawningWave, WaveInProgress, Victory, Defeat }

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Estado del Juego")]
    public GameState currentState = GameState.WaitingToStart;
    public int playerHealth = 10;

    private int activeEnemiesCount = 0;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        if (WaveManager.Instance != null)
        {
            WaveManager.Instance.StartNextWave();
        }
    }

    public void SetState(GameState newState)
    {
        currentState = newState;
        Debug.Log("Estado actual: " + currentState);

        switch (currentState)
        {
            case GameState.Victory:
                Debug.Log("Ganaste");
                break;
            case GameState.Defeat:
                Debug.Log("Intenta de nuevo");
                break;
        }
    }

    public void RegisterEnemySpawned() => activeEnemiesCount++;

    public void OnEnemyKilled()
    {
        activeEnemiesCount--;
        CheckWaveCompletion();
    }

    public void TakeBaseDamage(int damage)
    {
        playerHealth -= damage;
        activeEnemiesCount--;

        if (playerHealth <= 0)
        {
            SetState(GameState.Defeat);
        }
        else
        {
            CheckWaveCompletion();
        }
    }

    private void CheckWaveCompletion()
    {
        if (activeEnemiesCount <= 0 && currentState == GameState.WaveInProgress)
        {
            if (WaveManager.Instance != null)
            {
                WaveManager.Instance.OnWaveCleared();
            }
        }
    }
}