using System;
using System.Collections.Generic;
#if UNITY_EDITOR
using UnityEditor;
using UnityEditorInternal;
#endif
using UnityEngine;
using UnityEngine.Serialization;
using static GunController;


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

            foreach (var enemy in entry.inlineEnemies)
            {
                if (enemy != null)
                {
                }
            }
        }

        return total;
    }

}


#if UNITY_EDITOR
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

    void AddSubEffect(SerializedProperty compositeProp, Type effectType)
    {
        var subEffectsProp = compositeProp.FindPropertyRelative("subEffects");
        if (subEffectsProp == null) return;

        subEffectsProp.serializedObject.Update();
        subEffectsProp.InsertArrayElementAtIndex(subEffectsProp.arraySize);
        var newElement = subEffectsProp.GetArrayElementAtIndex(subEffectsProp.arraySize - 1);
        newElement.managedReferenceValue = Activator.CreateInstance(effectType);

        // Set label to type name
        var labelProp = newElement.FindPropertyRelative("label");
        if (labelProp != null)
            labelProp.stringValue = effectType.Name;

        subEffectsProp.serializedObject.ApplyModifiedProperties();
        EditorUtility.SetDirty(target);
        serializedObject.Update();
    }

    void AddGate(SerializedProperty entryProp, Type gateType)
    {
        var gatesProp = entryProp.FindPropertyRelative("inlineGates");
        if (gatesProp == null) return;

        gatesProp.serializedObject.Update();
        gatesProp.InsertArrayElementAtIndex(gatesProp.arraySize);
        var newElement = gatesProp.GetArrayElementAtIndex(gatesProp.arraySize - 1);
        newElement.managedReferenceValue = Activator.CreateInstance(gateType);

        // Set label to type name
        var labelProp = newElement.FindPropertyRelative("label");
        if (labelProp != null)
            labelProp.stringValue = gateType.Name;

        gatesProp.serializedObject.ApplyModifiedProperties();
        EditorUtility.SetDirty(target);
        serializedObject.Update();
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
                y += line + pad;
                break;

            case SpawnTimelineEntry.EntryType.GateGroup:
                var inlineGatesProp = entryProp.FindPropertyRelative("inlineGates");
                if (inlineGatesProp != null)
                {
                    EditorGUI.LabelField(new Rect(rect.x, y, rect.width, line), "Inline Gates");
                    y += line + pad;

                    float gatesHeight = EditorGUI.GetPropertyHeight(inlineGatesProp, true);
                    EditorGUI.PropertyField(new Rect(rect.x, y, rect.width, gatesHeight), inlineGatesProp, true);
                    y += gatesHeight + pad;

                    // Check for composite gates and draw subEffect dropdowns
                    for (int i = 0; i < inlineGatesProp.arraySize; i++)
                    {
                        var gateProp = inlineGatesProp.GetArrayElementAtIndex(i);
                        if (gateProp.managedReferenceValue == null) continue;

                        if (gateProp.managedReferenceValue.GetType() == typeof(InlineCompositeGate))
                        {
                            var compositeProp = gateProp;
                            var subEffectsProp = compositeProp.FindPropertyRelative("subEffects");

                            EditorGUI.LabelField(new Rect(rect.x, y, rect.width, line), "Sub Effects");
                            y += line + pad;

                            float subHeight = EditorGUI.GetPropertyHeight(subEffectsProp, true);
                            EditorGUI.PropertyField(new Rect(rect.x, y, rect.width, subHeight), subEffectsProp, true);
                            y += subHeight + pad;

                            if (GUI.Button(new Rect(rect.x, y, 140, line), "Add Sub Effect"))
                            {
                                GenericMenu subMenu = new GenericMenu();
                                subMenu.AddItem(new GUIContent("AddLimitedSoldiers"), false, () => AddSubEffect(compositeProp, typeof(AddLimitedSoldiersGate)));
                                subMenu.AddItem(new GUIContent("ChangeGun"), false, () => AddSubEffect(compositeProp, typeof(ChangeGunGateEffect)));
                                subMenu.AddItem(new GUIContent("ExpandingGate"), false, () => AddSubEffect(compositeProp, typeof(ExpandingGateEffect)));
                                subMenu.AddItem(new GUIContent("HitCounter"), false, () => AddSubEffect(compositeProp, typeof(InlineHitCounterGate)));
                                subMenu.AddItem(new GUIContent("CoinReward"), false, () => AddSubEffect(compositeProp, typeof(GateCoinRewardGate)));
                                subMenu.AddItem(new GUIContent("ObstacleGate"), false, () => AddSubEffect(compositeProp, typeof(InlineObstaclesGate)));
                                subMenu.ShowAsContext();
                            }

                            y += line + pad;
                        }
                    }
                }

                if (GUI.Button(new Rect(rect.x, y, 120, line), "Add Gate"))
                {
                    GenericMenu menu = new GenericMenu();
                    menu.AddItem(new GUIContent("AddLimitedSoldiers"), false, () => AddGate(entryProp, typeof(AddLimitedSoldiersGate)));
                    menu.AddItem(new GUIContent("ChangeGun"), false, () => AddGate(entryProp, typeof(ChangeGunGateEffect)));
                    menu.AddItem(new GUIContent("ExpandingGate"), false, () => AddGate(entryProp, typeof(ExpandingGateEffect)));
                    menu.AddItem(new GUIContent("HitCounter"), false, () => AddGate(entryProp, typeof(InlineHitCounterGate)));
                    menu.AddItem(new GUIContent("CoinReward"), false, () => AddGate(entryProp, typeof(GateCoinRewardGate)));
                    menu.AddItem(new GUIContent("Composite"), false, () => AddGate(entryProp, typeof(InlineCompositeGate)));
                    menu.AddItem(new GUIContent("ObstacleGate"), false, () => AddGate(entryProp, typeof(InlineObstaclesGate)));
                    menu.ShowAsContext();
                }

                y += line + pad;
                break;

            case SpawnTimelineEntry.EntryType.EnemyGroup:
                var inlineEnemiesProp = entryProp.FindPropertyRelative("inlineEnemies");
                EditorGUI.LabelField(new Rect(rect.x, y, rect.width, line), "Inline Enemies");
                y += line + pad;

                float enemiesHeight = EditorGUI.GetPropertyHeight(inlineEnemiesProp, true);
                EditorGUI.PropertyField(new Rect(rect.x, y, rect.width, enemiesHeight), inlineEnemiesProp, true);
                y += enemiesHeight + pad;
                break;
        }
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
                var inlineGatesProp = entryProp.FindPropertyRelative("inlineGates");
                if (inlineGatesProp != null)
                {
                    height += EditorGUI.GetPropertyHeight(inlineGatesProp, true) + pad;

                    // Check each gate for composite subEffects
                    for (int i = 0; i < inlineGatesProp.arraySize; i++)
                    {
                        var gateProp = inlineGatesProp.GetArrayElementAtIndex(i);
                        if (gateProp.managedReferenceValue == null) continue;

                        if (gateProp.managedReferenceValue.GetType() == typeof(InlineCompositeGate))
                        {
                            var subEffectsProp = gateProp.FindPropertyRelative("subEffects");
                            if (subEffectsProp != null)
                            {
                                height += line + pad; // "Sub Effects" label
                                height += EditorGUI.GetPropertyHeight(subEffectsProp, true) + pad;
                                height += line + pad; // "Add Sub Effect" button
                            }
                        }
                    }
                }

                height += line + pad; // "Add Gate" button
                break;

            case SpawnTimelineEntry.EntryType.EnemyGroup:
                var inlineEnemiesProp = entryProp.FindPropertyRelative("inlineEnemies");
                if (inlineEnemiesProp != null)
                    height += EditorGUI.GetPropertyHeight(inlineEnemiesProp, true) + pad;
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
                ? entryProp.FindPropertyRelative("inlineGates")
                : entryProp.FindPropertyRelative("inlineEnemies");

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
#endif

[System.Serializable]
public class SpawnTimelineEntry
{
    public enum EntryType { GateGroup, EnemyGroup, Spacer }
    public EntryType type;

    [SerializeReference]
    public List<InlineGateEffect> inlineGates = new();   // must exist

    public List<InlineEnemySpawn> inlineEnemies = new(); // must exist

    public float spacingZ = 5f;
}

[System.Serializable]
public class InlineGateSpawn
{
    public string gateName;
    public int reward;
    public SpawnSectionType section = SpawnSectionType.Center;
}

[System.Serializable]
public abstract class InlineGateEffect
{
    public string label;
    public SpawnSectionType section = SpawnSectionType.Center;

    // Layout info (replaces GateLayoutType)
    public GateLayoutType layoutType = GateLayoutType.Auto;
    public float calculatedLaneWidth;

    // Prefab reference
    public GameObject gatePrefab;
}

public enum GateLayoutType
{
    Auto,
    FullWidth
}

public enum GateType
{
    AddLimitedSoldiers,
    ChangeGun,
    ExpandingGate,
    Obstacle,
    // Add more types here
}

[System.Serializable]
public class InlineObstaclesGate : InlineGateEffect
{
    public int rows = 3;
    public int columns = 5;
    public float columnSpacing = 2f;

    public int baseRequiredHits = 10;
    public float rowMultiplier = 1.2f;
}

[System.Serializable]
public class InlineHitCounterGate : InlineGateEffect
{
    public int maxmimumNumber = 15;
    public int startHits = 10;   // starting value
    public bool countUpAfterZero = false; // optional flag
}

[System.Serializable]
public class InlineCompositeGate : InlineGateEffect
{
    [SerializeReference]
    public List<InlineGateEffect> subEffects = new();
}

[System.Serializable]
public class GateCoinRewardGate : InlineGateEffect
{
    public int coinRewardPerHit = 5;
}

[System.Serializable]
public class AddLimitedSoldiersGate : InlineGateEffect
{
    public int shotsRequired = 30;
    public int rewardCount = 1;
}

[System.Serializable]
public class ChangeGunGateEffect : InlineGateEffect
{
    public GunType newGunType;
    public int requiredHits = 1;
}

[System.Serializable]
public class ExpandingGateEffect : InlineGateEffect
{
    public int shieldAmount;
    public int requiredHits=1;
    public int positiveSoldiers;
    public int negativeSoldiers;
    public float growthFactor = 0.1f;
}

[System.Serializable]
public class InlineEnemySpawn : ISerializationCallbackReceiver
{
    public GameObject prefab;
    public int count = 1;
    public SpawnSectionType section = SpawnSectionType.Center;
    public Vector3 spawnOffset = Vector3.zero;
    public Vector3 spacing = new Vector3(1.5f, 0f, 1.5f);
    public int columns = 5;
    public string label;

    public void OnBeforeSerialize() { }

    public void OnAfterDeserialize()
    {
        if (count <= 0) count = 10;
        if (columns <= 0) columns = 5;
        if (spacing.x <= 0f) spacing.x = 1f;
        if (spacing.z <= 0f) spacing.z = 1f;
    }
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
