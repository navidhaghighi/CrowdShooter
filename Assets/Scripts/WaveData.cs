using System;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "NewWaveData", menuName = "Game/Wave Data")]
public class WaveData : ScriptableObject
{
    public float startDelay = 1f;
    public List<GateEffectInfo> gateWaves = new List<GateEffectInfo>();
    public List<EnemySpawnInfo> EnemyWaves = new List<EnemySpawnInfo>();
    
}


[System.Serializable]
public abstract class SpawnInfo : ScriptableObject
{
    public GateEffectType gateEffectType;
    public string waveName;
    public string sectionName;
    public GameObject prefab;
    public int count = 1;
    public Vector3 spawnOffset;
    public Vector3 spacing = new Vector3(1.5f, 0f, 1.5f);
    public int columns = 5;
    public float delayAfter = 0.5f;
    public float beginningDelay = 0f;
}


public enum GatePlacement
{
    Center,
    LeftSide,
    RightSide,
    BothSides
}




