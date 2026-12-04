using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "LevelData", menuName = "ScriptableObjects/Create LevelData", order = 1)]
public class LevelDataScript : ScriptableObject
{



    public List<levelManager> LevelManagers = new List<levelManager>();


}

[System.Serializable]
public class levelManager
{
    public WheelState wheelState;
    [Header("Scene Management")]

    [SerializeField] internal bool shieldBool;

    [SerializeField] internal int FanCount;

    [SerializeField] internal int SupriseCount;

    [Header("shieldBalls")]
    [SerializeField] internal int shieldCount;
    [SerializeField] internal int shieldTwiceCount;
    [SerializeField] internal int shieldindefiniteCount;
    [SerializeField] internal int shieldindefiniteTwiceCount;

    [Header("indefiniteBalls")]
    [SerializeField] internal int indefiniteCount;
    [SerializeField] internal int indefiniteTwiceCount;
    [SerializeField] internal int indefiniteshieldCount;
    [SerializeField] internal int indefiniteshieldTwiceCount;

    [Header("HideAndSeek")]
    [SerializeField] internal int hideAndSeekCounter;

    [SerializeField] internal int moveSpoonCount;

}
