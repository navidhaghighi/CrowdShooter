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

        // new inline lists
        var inlineGatesProp = property.FindPropertyRelative("inlineGates");
        var inlineEnemiesProp = property.FindPropertyRelative("inlineEnemies");

        Rect typeRect = new Rect(position.x, position.y, position.width, EditorGUIUtility.singleLineHeight);
        EditorGUI.PropertyField(typeRect, typeProp);

        position.y += EditorGUIUtility.singleLineHeight + 2;

        switch ((SpawnTimelineEntry.EntryType)typeProp.enumValueIndex)
        {
            case SpawnTimelineEntry.EntryType.GateGroup:
                EditorGUI.LabelField(new Rect(position.x, position.y, position.width, EditorGUIUtility.singleLineHeight), "Inline Gates");
                position.y += EditorGUIUtility.singleLineHeight + 2;
                EditorGUI.PropertyField(new Rect(position.x, position.y, position.width, EditorGUI.GetPropertyHeight(inlineGatesProp, true)), inlineGatesProp, true);
                position.y += EditorGUI.GetPropertyHeight(inlineGatesProp, true) + 4;

                EditorGUI.LabelField(new Rect(position.x, position.y, position.width, EditorGUIUtility.singleLineHeight), "Reusable Gate Assets");
                position.y += EditorGUIUtility.singleLineHeight + 2;
                EditorGUI.PropertyField(new Rect(position.x, position.y, position.width, EditorGUI.GetPropertyHeight(gateSpawnsProp, true)), gateSpawnsProp, true);
                break;

            case SpawnTimelineEntry.EntryType.EnemyGroup:
                EditorGUI.LabelField(new Rect(position.x, position.y, position.width, EditorGUIUtility.singleLineHeight), "Inline Enemies");
                position.y += EditorGUIUtility.singleLineHeight + 2;
                EditorGUI.PropertyField(new Rect(position.x, position.y, position.width, EditorGUI.GetPropertyHeight(inlineEnemiesProp, true)), inlineEnemiesProp, true);
                position.y += EditorGUI.GetPropertyHeight(inlineEnemiesProp, true) + 4;

                EditorGUI.LabelField(new Rect(position.x, position.y, position.width, EditorGUIUtility.singleLineHeight), "Reusable Enemy Assets");
                position.y += EditorGUIUtility.singleLineHeight + 2;
                EditorGUI.PropertyField(new Rect(position.x, position.y, position.width, EditorGUI.GetPropertyHeight(enemySpawnsProp, true)), enemySpawnsProp, true);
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
        var inlineGatesProp = property.FindPropertyRelative("inlineGates");
        var inlineEnemiesProp = property.FindPropertyRelative("inlineEnemies");

        float height = EditorGUIUtility.singleLineHeight + 2;

        switch ((SpawnTimelineEntry.EntryType)typeProp.enumValueIndex)
        {
            case SpawnTimelineEntry.EntryType.GateGroup:
                height += EditorGUIUtility.singleLineHeight + 2; // label
                height += EditorGUI.GetPropertyHeight(inlineGatesProp, true) + 4;
                height += EditorGUIUtility.singleLineHeight + 2; // label
                height += EditorGUI.GetPropertyHeight(gateSpawnsProp, true);
                break;

            case SpawnTimelineEntry.EntryType.EnemyGroup:
                height += EditorGUIUtility.singleLineHeight + 2; // label
                height += EditorGUI.GetPropertyHeight(inlineEnemiesProp, true) + 4;
                height += EditorGUIUtility.singleLineHeight + 2; // label
                height += EditorGUI.GetPropertyHeight(enemySpawnsProp, true);
                break;

            case SpawnTimelineEntry.EntryType.Spacer:
                height += EditorGUIUtility.singleLineHeight;
                break;
        }

        return height;
    }
}