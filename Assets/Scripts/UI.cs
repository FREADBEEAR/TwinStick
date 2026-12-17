using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.InputSystem;


public class UI : MonoBehaviour
{
    private float currentHealth;
    [SerializeField] private TMP_Text healthText;
    [SerializeField] private TMP_Text enemyCount;
    [SerializeField] private EnemySpawnManager spawner;
    [SerializeField] private LevelManager levelManager;
    [SerializeField] private TMP_Text scoreText;
    private TMP_Text currentWeaponText;
    private AbilityFiring abilityFiring;
    private Outline[] slotOutlines;


    [SerializeField]private Score scoreRef;

    void Start()
    {
        abilityFiring = GameObject.Find("Player").GetComponent<AbilityFiring>();
        currentWeaponText = GameObject.Find("CurrentWeapon").GetComponent<TMP_Text>();
        slotOutlines = GameObject.Find("InventoryPanel").GetComponentsInChildren<Outline>();
    }

    
    void Update()
    {
        scoreText.text = $"Collectables: {scoreRef.score}/{levelManager.RequiredCollectables}";
        currentHealth = GameObject.Find("Player").GetComponent<PlayerHealth>().currentHealth;
        enemyCount.text = $"Enemies Alive: {spawner.AliveEnemyCount}";
        
        
        healthText.text = $"Health: {currentHealth}";

        float scroll = Mouse.current.scroll.ReadValue().y;
        if (scroll < 0)
        {
            for (int i = 0; i < slotOutlines.Length; i++)
            {
                if (i == abilityFiring.CurrentWeaponIndex)
                {
                    slotOutlines[i].enabled = true;
                }
                else
                {
                    slotOutlines[i].enabled = false;
                }
            }
        }
        else if (scroll >= 0)
        {
            for (int i = 0; i < slotOutlines.Length; i++)
            {
                if (i == abilityFiring.CurrentWeaponIndex)
                {
                    slotOutlines[i].enabled = true;
                }
                else
                {
                    slotOutlines[i].enabled = false;
                }
            }
        }

    }

}
