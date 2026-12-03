using UnityEngine;

 




public enum EnemyType
{
    KillerSnail,
    EnemyBlob
}

public abstract class EnemyBase : MonoBehaviour
{
    [SerializeField] protected EnemyType enemyType;

    protected float enemyHealth;
    protected float enemyMovementSpeed;
    protected float enemyDamagePerSecond;
    protected float enemyAttackDistance;

    protected Transform playerTransform;
    protected PlayerHealth playerHealth;


    protected virtual void Start()
    {
        playerTransform = GameObject.Find("Player").GetComponent<Transform>();
        playerHealth = GameObject.Find("Player").GetComponent<PlayerHealth>();

        if (EnemySpawnManager.enemyDataMap.TryGetValue(enemyType, out EnemyStats stats))
        {

            enemyHealth = stats.EnemyHealth;
            enemyAttackDistance = stats.EnemyAttackDistance;
            enemyDamagePerSecond = stats.EnemyDamage;
            enemyMovementSpeed = stats.EnemySpeed;
        }

    }
}
