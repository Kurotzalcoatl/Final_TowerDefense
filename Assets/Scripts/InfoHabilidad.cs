using UnityEngine;
[CreateAssetMenu(fileName="HabilityName", menuName="HabilityData")]
public class InfoHabilidad : ScriptableObject
{
    public string habilityName;
    public int manaCost;
    public int magicDamage;
    [TextArea(2, 5)]
    public string info;
}
