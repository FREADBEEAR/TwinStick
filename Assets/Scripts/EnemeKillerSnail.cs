using UnityEngine;
using UnityEngine.AI;


public class EnemeKillerSnale : EnemyBase
{
    NavMeshAgent agent;

    
    
    private bool isIndomitable;

    protected override void Start()
    {
        base.Start();
        agent = GetComponent<NavMeshAgent>();
        agent.speed = enemyMovementSpeed;
        
        isIndomitable = GameObject.Find("Player").GetComponent<PlayerHealth>().isIndomitable;

    }

    private float DistanceToTarget()
    {
        float distanceToPlayer = Vector3.Distance(playerTransform.position, this.transform.position);

        return distanceToPlayer;



    }
    
    void Update()
    {
        agent.SetDestination(playerTransform.position);
        float distanceToPlayer = DistanceToTarget();

        if (distanceToPlayer <= enemyAttackDistance && isIndomitable == false)
        {
           agent.isStopped = true;
            playerHealth.currentHealth = 0;


        }
        else
        {
            agent.isStopped = false;
            
        }

    }
}
