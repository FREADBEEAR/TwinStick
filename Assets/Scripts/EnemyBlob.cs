using System;
using UnityEngine;
using UnityEngine.UIElements;

public class EnemyBlob : EnemyBase
{
     
     Transform enemytransform;

    float damage = 2f;
    float distanceToPlayer;
    [ SerializeField]  private float minimumDamageDistance = 5;
    public PlayerHealth healthRef;
    [SerializeField] private GameObject explosionEffect;


    protected override void Start()
    {
        base.Start();
        
        enemytransform = this.gameObject.GetComponent<Transform>();
        healthRef = GameObject.Find("Player").GetComponent<PlayerHealth>();



    }

    void Update()
    {
        distanceToPlayer = Vector3.Distance(playerTransform.position, enemytransform.position);


        if (distanceToPlayer <= minimumDamageDistance )


        {
            explosionEffect.transform.parent = null;
            explosionEffect.SetActive(true);
            GameObject.Destroy(enemytransform.gameObject);
            healthRef.TakeDamage(damage);

        }

        
    }

    public void TakeDamage(float damageAmount)
    {
        enemyHealth -= damageAmount;

        if (enemyHealth <= 0)
        {
            GameObject.Destroy(enemytransform.gameObject);
        }
    }
}
