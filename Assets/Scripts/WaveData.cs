using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEditorInternal;


[CreateAssetMenu(fileName = "NewWaveData", menuName = "Game/Wave Data")]
public class WaveData : ScriptableObject
{
    public float startDelay = 1f;

    public List<SpawnTimelineEntry> timeline = new();

    public float GetTotalStrength()
    {
        float total = 0f;

        if (timeline == null) return total;

        foreach (var entry in timeline)
        {
            if (entry.type != SpawnTimelineEntry.EntryType.EnemyGroup) continue;

            foreach (var enemy in entry.enemySpawns)
            {
                if (enemy != null)
                {
                    total += enemy.GetStrength() * enemy.count;
                }
            }
        }

        return total;
    }

}



[CustomEditor(typeof(WaveData))]
public class WaveDataEditor : Editor
{
    SerializedProperty startDelayProp;
    SerializedProperty timelineProp;

    ReorderableList timelineList;
    Dictionary<int, ReorderableList> spawnLists = new();

    void OnEnable()
    {
        startDelayProp = serializedObject.FindProperty("startDelay");
        timelineProp = serializedObject.FindProperty("timeline");

        timelineList = new ReorderableList(serializedObject, timelineProp, true, true, true, true);
        timelineList.drawHeaderCallback = rect => EditorGUI.LabelField(rect, "Timeline Entries");
        timelineList.drawElementCallback = DrawTimelineEntry;
        timelineList.elementHeightCallback = GetTimelineEntryHeight;
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        EditorGUILayout.PropertyField(startDelayProp);
        timelineList.DoLayoutList();

        if (GUILayout.Button("Auto-assign sections by index (0=L, 1=C, 2=R)"))
        {
            AutoAssignSectionsByIndex();
        }

        serializedObject.ApplyModifiedProperties();
    }

    void DrawTimelineEntry(Rect rect, int index, bool isActive, bool isFocused)
    {
        var entryProp = timelineProp.GetArrayElementAtIndex(index);
        var typeProp = entryProp.FindPropertyRelative("type");

        float y = rect.y + 2;
        float line = EditorGUIUtility.singleLineHeight;
        float pad = 4;

        EditorGUI.PropertyField(new Rect(rect.x, y, rect.width, line), typeProp);
        y += line + pad;

        var entryType = (SpawnTimelineEntry.EntryType)typeProp.enumValueIndex;

        switch (entryType)
        {
            case SpawnTimelineEntry.EntryType.Spacer:
                var spacingZProp = entryProp.FindPropertyRelative("spacingZ");
                EditorGUI.PropertyField(new Rect(rect.x, y, rect.width, line), spacingZProp);
                break;

            case SpawnTimelineEntry.EntryType.GateGroup:
                DrawSpawnReorderableList(entryProp.FindPropertyRelative("gateSpawns"), index, rect.x, y, "Gate", typeof(GateEffectInfo));
                break;

            case SpawnTimelineEntry.EntryType.EnemyGroup:
                DrawSpawnReorderableList(entryProp.FindPropertyRelative("enemySpawns"), index, rect.x, y, "Enemy", typeof(EnemySpawnInfo));
                break;
        }
    }

    void DrawSpawnReorderableList(SerializedProperty listProp, int timelineIndex, float x, float y, string labelPrefix, System.Type expectedType)
    {
        if (!spawnLists.ContainsKey(timelineIndex))
        {
            var spawnList = new ReorderableList(listProp.serializedObject, listProp, true, true, true, true);
            spawnList.drawHeaderCallback = rect => EditorGUI.LabelField(rect, $"{labelPrefix} Spawns");

            spawnList.drawElementCallback = (rect, i, isActive, isFocused) =>
            {
                var spawnRefProp = listProp.GetArrayElementAtIndex(i);
                var obj = spawnRefProp.objectReferenceValue;

                float line = EditorGUIUtility.singleLineHeight;
                float pad = 4;

                // Asset picker
                var objRect = new Rect(rect.x, rect.y + 2, rect.width * 0.45f, line);
                UnityEngine.Object newObj = EditorGUI.ObjectField(objRect, GUIContent.none, obj, expectedType, false);
                if (newObj != obj)
                    spawnRefProp.objectReferenceValue = newObj;

                // Section label based on index
                string sectionLabel = i switch
                {
                    0 => "Left",
                    1 => "Center",
                    2 => "Right",
                    _ => $"Section {i}"
                };
                var secRect = new Rect(rect.x + rect.width * 0.47f, rect.y + 2, rect.width * 0.18f, line);
                EditorGUI.LabelField(secRect, sectionLabel);

                // Wave name
                if (newObj != null)
                {
                    var spawnSO = new SerializedObject(newObj);
                    var waveNameProp = spawnSO.FindProperty("waveName");

                    spawnSO.Update();

                    string label = newObj.name;
                    if (waveNameProp != null && !string.IsNullOrEmpty(waveNameProp.stringValue))
                        label = waveNameProp.stringValue;

                    var labelRect = new Rect(rect.x + rect.width * 0.67f, rect.y + 2, rect.width * 0.25f, line);
                    EditorGUI.LabelField(labelRect, $"→ {label}");

                    spawnSO.ApplyModifiedProperties();
                }
            };

            spawnList.elementHeight = EditorGUIUtility.singleLineHeight + 6;
            spawnLists[timelineIndex] = spawnList;
        }

        var list = spawnLists[timelineIndex];
        var listRect = new Rect(x, y, EditorGUIUtility.currentViewWidth - 40, list.GetHeight());
        list.DoList(listRect);
    }


    float GetTimelineEntryHeight(int index)
    {
        var entryProp = timelineProp.GetArrayElementAtIndex(index);
        var typeProp = entryProp.FindPropertyRelative("type");
        var entryType = (SpawnTimelineEntry.EntryType)typeProp.enumValueIndex;

        float line = EditorGUIUtility.singleLineHeight;
        float pad = 4;
        float height = line + pad + 2;

        switch (entryType)
        {
            case SpawnTimelineEntry.EntryType.Spacer:
                height += line + pad;
                break;

            case SpawnTimelineEntry.EntryType.GateGroup:
                height += GetSpawnListHeight(entryProp.FindPropertyRelative("gateSpawns"));
                break;

            case SpawnTimelineEntry.EntryType.EnemyGroup:
                height += GetSpawnListHeight(entryProp.FindPropertyRelative("enemySpawns"));
                break;
        }

        return height;
    }

    float GetSpawnListHeight(SerializedProperty listProp)
    {
        return Mathf.Max(1, listProp.arraySize) * (EditorGUIUtility.singleLineHeight + 4) + 40;
    }

    void AutoAssignSectionsByIndex()
    {
        for (int i = 0; i < timelineProp.arraySize; i++)
        {
            var entryProp = timelineProp.GetArrayElementAtIndex(i);
            var typeProp = entryProp.FindPropertyRelative("type");
            var entryType = (SpawnTimelineEntry.EntryType)typeProp.enumValueIndex;

            if (entryType == SpawnTimelineEntry.EntryType.Spacer) continue;

            var listProp = entryType == SpawnTimelineEntry.EntryType.GateGroup
                ? entryProp.FindPropertyRelative("gateSpawns")
                : entryProp.FindPropertyRelative("enemySpawns");

            for (int j = 0; j < listProp.arraySize; j++)
            {
                var spawnRefProp = listProp.GetArrayElementAtIndex(j);
                if (spawnRefProp.objectReferenceValue == null) continue;

                var spawnSO = new SerializedObject(spawnRefProp.objectReferenceValue);
                var sectionProp = spawnSO.FindProperty("section");
                if (sectionProp != null)
                {
                    sectionProp.enumValueIndex = Mathf.Clamp(j, 0, 2);
                    spawnSO.ApplyModifiedProperties();
                }
            }
        }
    }
}


[System.Serializable]
public class SpawnTimelineEntry
{
    public enum EntryType { GateGroup, EnemyGroup, Spacer }
    public EntryType type;

    [Tooltip("Used for GateGroup only")]
    public List<GateEffectInfo> gateSpawns = new();

    [Tooltip("Used for EnemyGroup only")]
    public List<EnemySpawnInfo> enemySpawns = new();

    [Tooltip("Used for Spacer only")]
    public float spacingZ = 5f;
}



public enum SpawnSectionType { Left, Center, Right }
[System.Serializable]
public abstract class SpawnInfo : ScriptableObject
{
    public string waveName;

    // Migrate from string to enum, keep old serialized values
    [FormerlySerializedAs("sectionName")]
    public SpawnSectionType section = SpawnSectionType.Center;

    public GameObject prefab;
    public int count = 1;
    public Vector3 spawnOffset;
    public Vector3 spacing = new Vector3(1.5f, 0f, 1.5f);
    public int columns = 5;
}





