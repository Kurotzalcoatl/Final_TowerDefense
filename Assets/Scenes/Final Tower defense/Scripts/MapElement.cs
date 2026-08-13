using UnityEngine;

public enum ElementType { Spawner, Trap, Waypoint }

public class MapElement : MonoBehaviour
{
    public ElementType type;

    public float trapDamage = 15f;

    public float delayBetweenSpawns = 2f;
}