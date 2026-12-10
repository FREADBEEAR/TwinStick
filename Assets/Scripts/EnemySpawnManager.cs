using NUnit.Framework;
using NUnit.Framework.Internal.Commands;
using System.Collections;
using UnityEngine;
using System.Collections.Generic;
using System.IO;

public class EnemySpawnManager : MonoBehaviour
{
    [SerializeField] private GameObject enemy;
    private int totalSpawned;
    public bool spawningFinished;
    public int AliveEnemyCount => enemies.Count;
    [SerializeField] private float SpawnDelay;
    [SerializeField] private GameObject[] spawnpoints;
    private List<GameObject> enemies = new List<GameObject>();
    List<EnemyStats> enemyStats = new List<EnemyStats>();

    
    
    IEnumerator SpawnEnemies()
    {
        
        while (true)
        {
            for (int i = 0; i < spawnpoints.Length; i++)
            {
                if (spawnpoints[i] != null)
                {
                    
                    GameObject newestEnemy = Instantiate(enemy, spawnpoints[i].transform.position, spawnpoints[i].transform.rotation);
                    enemies.Add(newestEnemy);
                    totalSpawned++;

                    if (totalSpawned >= 20)
                    {
                        Debug.Log("Too many enemies in the game! Stopping spawn.");
                        spawningFinished = true;
                        yield break;
                    }
                }

                yield return new WaitForSeconds(SpawnDelay);
            }
        }
    }
    private void Awake()
    {
        Debug.LogWarning("Awake called");
        enemyDataMap.Clear();

        string path = Path.Combine(Application.streamingAssetsPath, "EnemyStats.csv");
        enemyStats = EnemyCsvReader.Read(path);

        for (int i = 0; i < enemyStats.Count; i++)
        {
            enemyDataMap.Add(enemyStats[i].EnemyType, enemyStats[i]);
        }



    }

    void Start()
    {
        

        Debug.Log("EnemySpawner STARTED");
        StartCoroutine(SpawnEnemies());
    }

     void Update()
    {
        Debug.Log("There are currently " + enemies.Count + "enemies in the game.");

        for (int i = enemies.Count - 1; i >= 0; i--)
        {
            if (enemies[i] == null)
            {
                enemies.RemoveAt(i);
            }
            
        }

      
        
    }


    public static Dictionary<EnemyType, EnemyStats> enemyDataMap = new Dictionary<EnemyType, EnemyStats>();

}



