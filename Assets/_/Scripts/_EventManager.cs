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
    public void HitEnemy(Enemy enemy, Bomb bomb)
    {
        enemy.GotHit(bomb.Damage);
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
    public void OnDoubleSplits(Bomb bomb)
    {
        if (!_DataManager.Instance.DoubleSplits) return;

        if (bomb.ExitedDoubleSplits == false)
        {
            bomb.ExitedDoubleSplits = true;
        }
        else
        {
            DoubleSplits(bomb);
        }
    }
    void DoubleSplits(Bomb bomb)
    {
        long tempD = _SceneManager.Instance.GetDamage() * _DataManager.Instance.SplitPercentage < 1? 1:
            (long)(_SceneManager.Instance.GetDamage() * _DataManager.Instance.SplitPercentage);
        float tempR = _SceneManager.Instance.GetBombRange() * _DataManager.Instance.SplitPercentageRange;

        {// Shoots
           BombResult temp = new BombResult(true, 
                Quaternion.Euler(0f, 0f, _SceneManager.Instance.DoubleSplitsAngle)  * bomb.velocity, 
                bomb.acceleration, 
                bomb.transform.position, _DataManager.Instance.Gravity, _DataManager.Instance.Wind,
                tempD, tempR);
            _SceneManager.Instance.Shoot(temp);

            BombResult temp2 = new BombResult(true, 
                Quaternion.Euler(0f, 0f, -_SceneManager.Instance.DoubleSplitsAngle)  * bomb.velocity, 
                bomb.acceleration, 
                bomb.transform.position, _DataManager.Instance.Gravity, _DataManager.Instance.Wind,
                tempD, tempR);
            _SceneManager.Instance.Shoot(temp2); 
        }
        
    }
}
