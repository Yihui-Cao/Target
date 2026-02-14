using UnityEngine;

public class _EventManager : MonoBehaviour
{
    public static _EventManager Instance;
    void Awake()
    {
        Instance = this;
    }

    void Update()
    {
        
    }
    public void HitEnemy(Enemy enemy)
    {
        enemy.GotHit(_SceneManager.Instance.Damage);
    }
    public  void EnemyDeath(Enemy enemy)
    {
        _DataManager.Instance.EnemyKilledGInGame += 1;
        _DataManager.Instance.EnemyKilledGlobal += 1;
    }
}
