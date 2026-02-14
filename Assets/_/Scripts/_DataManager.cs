using System;
using UnityEngine;

// Datas Need to Save
public class _DataManager: MonoBehaviour
{
    [Header("Global Data")]
    public int EnemyKilledGlobal;
    [Range(1, 3)]
    public int WorldSpeed;
    [Header("In-Game Data")]
    public int EnemyKilledGInGame;
    public Vector3 Wind;
    public Vector3 Gravity = new Vector3(0, -9.8f, 0); // acceletation: m/s2
    public static _DataManager Instance;
    void Awake() => Instance = this;
}