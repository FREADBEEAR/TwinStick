using UnityEngine;
using TMPro;

public class UI : MonoBehaviour
{
    private float currentHealth;
    [SerializeField] private TMP_Text healthText;
    [SerializeField] private TMP_Text enemyCount;
    [SerializeField] private EnemySpawnManager spawner;
    [SerializeField] private LevelManager levelManager;
    [SerializeField] private TMP_Text scoreText;

    [SerializeField]private Score scoreRef;

    void Start()
    {
        
    }

    
    void Update()
    {
        scoreText.text = $"Collectables: {scoreRef.score}/{levelManager.RequiredCollectables}";
        currentHealth = GameObject.Find("Player").GetComponent<PlayerHealth>().currentHealth;
        enemyCount.text = $"Enemies Alive: {spawner.AliveEnemyCount}";

        healthText.text = $"Health: {currentHealth}";
    }
}
