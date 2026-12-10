using UnityEngine;
using TMPro;

public class LevelManager : MonoBehaviour
{
    [SerializeField] private int TotalEnemies;
    private Score scoreRef;
    [SerializeField] private int TotalCollectables;
    public int RequiredCollectables => TotalCollectables;
    [SerializeField] private EnemySpawnManager spawner;
    [SerializeField] private GameObject winPanel;
    private bool levelCompleted;
     


    void Start()
    {
        scoreRef = GameObject.Find("ScoreManager").GetComponent<Score>();
        
    }

    void Update()
    {
        

        if (!levelCompleted && scoreRef.score >= TotalCollectables && spawner.spawningFinished && spawner.AliveEnemyCount == 0)
        {
            levelCompleted = true;
            winPanel.SetActive(true);
            Debug.Log("LevelCompleted");
            Time.timeScale = 0f;
        }
        else if(scoreRef.score < TotalCollectables || spawner.spawningFinished && spawner.AliveEnemyCount != 0)
        {
            Debug.Log("you need to collect all the collectables and kill all the enemies to complete the level");

        }
        
    }
}
