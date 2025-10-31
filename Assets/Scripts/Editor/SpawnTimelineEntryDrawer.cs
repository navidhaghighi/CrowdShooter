using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(SpawnTimelineEntry))]
public class SpawnTimelineEntryDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        EditorGUI.BeginProperty(position, label, property);

        var typeProp = property.FindPropertyRelative("type");
        var gateSpawnsProp = property.FindPropertyRelative("gateSpawns");
        var enemySpawnsProp = property.FindPropertyRelative("enemySpawns");
        var spacingZProp = property.FindPropertyRelative("spacingZ");

        Rect typeRect = new Rect(position.x, position.y, position.width, EditorGUIUtility.singleLineHeight);
        EditorGUI.PropertyField(typeRect, typeProp);

        position.y += EditorGUIUtility.singleLineHeight + 2;

        switch ((SpawnTimelineEntry.EntryType)typeProp.enumValueIndex)
        {
            case SpawnTimelineEntry.EntryType.GateGroup:
                EditorGUI.PropertyField(position, gateSpawnsProp, true);
                break;

            case SpawnTimelineEntry.EntryType.EnemyGroup:
                EditorGUI.PropertyField(position, enemySpawnsProp, true);
                break;

            case SpawnTimelineEntry.EntryType.Spacer:
                EditorGUI.PropertyField(position, spacingZProp);
                break;
        }

        EditorGUI.EndProperty();
    }

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        var typeProp = property.FindPropertyRelative("type");
        var gateSpawnsProp = property.FindPropertyRelative("gateSpawns");
        var enemySpawnsProp = property.FindPropertyRelative("enemySpawns");

        float height = EditorGUIUtility.singleLineHeight + 2;

        switch ((SpawnTimelineEntry.EntryType)typeProp.enumValueIndex)
        {
            case SpawnTimelineEntry.EntryType.GateGroup:
                height += EditorGUI.GetPropertyHeight(gateSpawnsProp, true);
                break;

            case SpawnTimelineEntry.EntryType.EnemyGroup:
                height += EditorGUI.GetPropertyHeight(enemySpawnsProp, true);
                break;

            case SpawnTimelineEntry.EntryType.Spacer:
                height += EditorGUIUtility.singleLineHeight;
                break;
        }

        return height;
    }
}
