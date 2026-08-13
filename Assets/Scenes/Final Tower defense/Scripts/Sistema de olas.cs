using UnityEngine;
using System;
using System.Collections.Generic;

[CreateAssetMenu(fileName="configuracion de ola", menuName = "Sistema de olas")]

public class Sistemadeolas : ScriptableObject
{
    [Serializable]

    public class SpawnEntry
    {
        public EnemyData enemy;
        public int amount = 5;
        public float spawnDelay = 1f;
    }

    [Header("Wave")]
    public string waveName;

    [Header("Enemies")]
    public List<SpawnEntry> enemies = new List<SpawnEntry>();
}
