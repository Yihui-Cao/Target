using System;
using UnityEngine;

// Datas Need to Save
public class _DataManager: MonoBehaviour
{
    [Header("Tree Data")]
    public Transform NodesParent;
    [Header("Global Data")]
    public int EnemyKilledGlobal;
    [Range(1, 3)]
    public int WorldSpeed;
    [Header("In-Game Data")]
    public bool DoubleSplits;
    public float SplitPercentage = 0.1f;
    public float SplitPercentageRange = 0.2f;
    public int CurrentBomb;
    public long Damage = 1;
    public int DamageAdd;
    public float BombRange = 1;
    public float BombRangeAdd;
    public long Gold = 0;
    public float timerTotal = 12;
    public int EnemyAmount = 5; // 这一把生成多少敌人
    public int EnemySize = 1;
    public float AttackGap = 1;
    public float AttackGapAdd;
    public int EnemyKilledGInGame;
    public Vector3 Wind;
    public Vector3 Gravity = new Vector3(0, -9.8f, 0); // acceletation: m/s2
    public static _DataManager Instance;
    void Awake() => Instance = this;
}