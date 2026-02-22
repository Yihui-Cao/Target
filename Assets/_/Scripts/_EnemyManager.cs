using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class _EnemyManager : MonoBehaviour
{
    [Header("Others")]
    public Transform Enemy_Pool;
    public Enemy EnemyPrefab;
    public Transform SpawnPositionsParent;
    List<Transform> SpawnPositions = new List<Transform>();
    public static _EnemyManager Instance;
    void Awake()
    {
        Instance = this;
        foreach(Transform child in SpawnPositionsParent)
            SpawnPositions.Add(child);
    }
    void Start()
    {
        
    }

    void Update()
    {
        
    }
    public IEnumerator GenerateEnemy()
    {
        {// 在SpawnPositions这里所有的位置里随机生成，然后不会重叠，如果就是所有的位置都占有了的话就不生成了
            // 拷贝一份可用出生点
            List<Transform> available = new List<Transform>(SpawnPositions);
            _SceneManager.Instance.EnemyAmount = 0;

            // Fisher–Yates 洗牌（真正随机）
            for (int i = available.Count - 1; i > 0; i--)
            {
                int r = Random.Range(0, i + 1);
                (available[i], available[r]) = (available[r], available[i]);
            }

            int spawnCount = Mathf.Min(
                _SceneManager.Instance.GetEnemyAmount(),
                available.Count
            );

            for (int i = 0; i < spawnCount; i++)
            {
                SpawnEnemy(available[i].position);
            }
        }
        yield return null;
    }

    public void SpawnEnemy(Vector3 SpawnPoint)
    {
        foreach(Transform child in Enemy_Pool)
            if(child.GetComponent<Enemy>().enabled == false)
            {
                child.GetComponent<Enemy>().Init();
                child.position = SpawnPoint;
                _SceneManager.Instance.EnemyAmount += 1;
                return;
            }

        Instantiate(
            EnemyPrefab,
            SpawnPoint,
            Quaternion.identity
        );
        _SceneManager.Instance.EnemyAmount += 1;
    }
}
