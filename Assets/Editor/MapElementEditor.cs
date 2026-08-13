using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(MapElement))]
public class MapElementEditor : Editor
{
    public override void OnInspectorGUI()
    {
        MapElement element = (MapElement)target;

        element.type = (ElementType)EditorGUILayout.EnumPopup("Tipo de Elemento", element.type);

        EditorGUILayout.Space(10);

        switch (element.type)
        {
            case ElementType.Trap:
                element.trapDamage = EditorGUILayout.FloatField("Daño de Trampa", element.trapDamage);
                break;

            case ElementType.Spawner:
                element.delayBetweenSpawns = EditorGUILayout.FloatField("Retardo de Spawn", element.delayBetweenSpawns);
                break;

            case ElementType.Waypoint:
                EditorGUILayout.HelpBox("Este objeto servirá como punto de ruta para el camino.", MessageType.Info);
                break;
        }

        if (GUI.changed)
        {
            EditorUtility.SetDirty(target);
        }

        EditorGUILayout.Space(10);

        if (GUILayout.Button("Probar Configuración (Debug)"))
        {
            Debug.Log($"Elemento depurado correctamente como: {element.type}");
        }
    }
}