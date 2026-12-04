using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "LevelMapData", menuName = "ScriptableObjects/Create LevelMapData", order = 1)]
public class LevelMapDataScript : ScriptableObject
{
    public List<LevelMapData> LevelMapData = new List<LevelMapData>();
}

[System.Serializable]
public class LevelMapData
{
    public Vector2 pos;
}