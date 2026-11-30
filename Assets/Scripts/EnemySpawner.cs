using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public float spawnInterval = 5f; // 默认改为5秒刷一次
    public int maxEnemies = 5;       // 场上最多同时存在5只怪

    void Start()
    {
        // 2秒后开始，每隔 spawnInterval 秒调用一次
        InvokeRepeating("SpawnEnemy", 2f, spawnInterval);
    }

    void SpawnEnemy()
    {
        // 如果场上现有的敌人数量 大于等于 上限，就不刷了
        GameObject[] currentEnemies = GameObject.FindGameObjectsWithTag("Enemy");
        if (currentEnemies.Length >= maxEnemies)
        {
            return;
        }

        // 随机位置生成敌人
        Vector3 randomPos = new Vector3(Random.Range(-8f, 8f), 1f, Random.Range(-8f, 8f));
        Instantiate(enemyPrefab, randomPos, Quaternion.identity);
    }
}