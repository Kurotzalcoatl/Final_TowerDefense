using UnityEngine;

[CreateAssetMenu(fileName="Enemigo",menuName="PerfilEnemigo")]

public class EnemyData : ScriptableObject
{
    [Header("Tipo")]
    public string enemyName;

    [Header("Stadisticas")]
    public float maxHealth = 20f;
    public float moveSpeed = 5f;
    public int damage = 1;

    [Header("Prefab")]
    public GameObject prefab;
}
