using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float Hp = 3;
    void Start()
    {
        tag = "Enemy";
    }

    public void Init()
    {
        gameObject.SetActive(true);
        tag = "Enemy";
    }
    public void Deactive()
    {
        gameObject.SetActive(false);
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
