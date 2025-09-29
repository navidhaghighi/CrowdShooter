using System;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "NewWaveData", menuName = "Game/Wave Data")]
public class WaveData : ScriptableObject
{
    public float startDelay = 1f;
    public List<SpawnInfo> spawns = new List<SpawnInfo>();
}



[System.Serializable]
public class SpawnInfo
{
    public enum SpawnType { Enemy, Gate, GunUpgrade }
    public SpawnType type;
    public GameObject prefab;
    public int count = 1;
    public Vector3 spawnOffset;
    public Vector3 spacing = new Vector3(1.5f, 0f, 1.5f);
    public int columns = 5;
    public float delayAfter = 0.5f;
}

