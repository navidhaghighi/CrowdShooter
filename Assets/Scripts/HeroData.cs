using UnityEditor;
using UnityEngine;

[CreateAssetMenu(fileName = "HeroData", menuName = "Game/Hero Data")]
public class HeroData : ScriptableObject
{
    public string heroName;
    public int level;
    public int basePower;
    public float attackPower;
    public float health;
    public float passiveBonus;
    public float synergyMultiplier;
    public float shield;
    public string iconTexture;
    public string heroPrebabPath;
    public string heroDataPath;
    public int cost;
    public GunController.GunType gunType;

    [HideInInspector]
    public float calculatedStrength;

    public float GetStrength()
    {
        int upgradeAttack = PlayerPrefs.GetInt($"{heroName}_Upgrade_Attack", 0);
        int upgradeHealth = PlayerPrefs.GetInt($"{heroName}_Upgrade_Health", 0);
        float upgradePassive = PlayerPrefs.GetFloat($"{heroName}_Upgrade_Passive", 0f);
        float upgradeSynergy = PlayerPrefs.GetFloat($"{heroName}_Upgrade_Synergy", 0f);

        float totalAttack = attackPower + upgradeAttack;
        float totalHealth = health + upgradeHealth;
        float totalPassive = passiveBonus + upgradePassive;
        float totalSynergy = synergyMultiplier + upgradeSynergy;

        return totalAttack * 1.2f + totalHealth * 0.5f + totalPassive + totalSynergy;
    }

#if UNITY_EDITOR
    [ContextMenu("Recalculate Hero Strength")]
    public void RecalculateStrength()
    {
        calculatedStrength = GetStrength();
        UnityEditor.EditorUtility.SetDirty(this);
    }
#endif
}
#if UNITY_EDITOR
[CustomEditor(typeof(HeroData))]
public class HeroDataEditor : Editor
{
    public override void OnInspectorGUI()
    {
        HeroData hero = (HeroData)target;

        // Draw default inspector
        DrawDefaultInspector();

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Calculated Strength", hero.calculatedStrength.ToString("F1"));

        if (GUILayout.Button("Recalculate Strength"))
        {
            hero.RecalculateStrength();
        }
    }
}
#endif
