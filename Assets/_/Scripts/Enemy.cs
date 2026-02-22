using System;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public List<SpriteRenderer> Graphics;
    [Header("Do Not Configure")]
    public float Hp = 3;
    public int size;
    void Awake()
    {
        foreach(SpriteRenderer sr in Graphics)
            sr.enabled = false;
        GetComponent<Collider>().enabled = false;
    }
    public void Init()
    {
        tag = "Enemy";
        size = UnityEngine.Random.Range(Math.Max(_DataManager.Instance.EnemySize - 3, 0), _DataManager.Instance.EnemySize);
        Hp = _EventManager.Instance.hps[size];

        foreach(SpriteRenderer sr in Graphics)
            sr.enabled = false;
        Graphics[size].enabled = true;
        
        enabled = true;
        GetComponent<Collider>().enabled = true;
        tag = "Enemy";
    }
    public void Deactive()
    {
        foreach(SpriteRenderer sr in Graphics)
            sr.enabled = false;

        enabled = false;
        GetComponent<Collider>().enabled = false;
    }
    public void GotHit(float damage)
    {
        Hp -= damage;
        if (Hp <= 0)
        {
            Deactive();
            _EventManager.Instance.EnemyDeath(this);
        }
    }
    void Update()
    {
        
    }
}
