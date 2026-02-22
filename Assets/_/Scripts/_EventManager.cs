using System.Collections.Generic;
using UnityEngine;

public class _EventManager : MonoBehaviour
{
    [Tooltip("Prices According To Sizes")]
    public List<int> prices;
    [Tooltip("hps According To Sizes")]
    public List<int> hps;
    public static _EventManager Instance;
    void Awake()
    {
        Instance = this;
    }

    void Update()
    {
        if(_SceneManager.Instance.CurrentState == CurrentState.InGame)
        {// Check if game should transite
            _SceneManager.Instance.timeLeft -= Time.deltaTime;
            if(_SceneManager.Instance.timeLeft <= 0 || _SceneManager.Instance.EnemyAmount <= 0)
            {
                _SceneManager.Instance.timeLeft = 0;
                _SceneManager.Instance.ChangeState(CurrentState.InGame_End);
            }
        }
    }
    public void HitEnemy(Enemy enemy)
    {
        enemy.GotHit(_SceneManager.Instance.GetDamage());
    }
    public void EnemyDeath(Enemy enemy)
    {
        _DataManager.Instance.EnemyKilledGInGame += 1;
        _DataManager.Instance.EnemyKilledGlobal += 1;
        _SceneManager.Instance.GenerateGold(enemy.transform.position, prices[enemy.size]);
    }
    public void OnInGame()
    {
        _SceneManager.Instance.timeLeft = _DataManager.Instance.timerTotal;
        StartCoroutine(_EnemyManager.Instance.GenerateEnemy());
    }
    public void OnInGame_End()
    {
    }
}
