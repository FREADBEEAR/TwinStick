using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class AbilityFiring : MonoBehaviour
{
    [SerializeField] private Ability ability;
    [SerializeField] private Ability[] abilities;
    public string CurrentWeaponName => ability.name;
    private AudioSource abilitySource;
    private int currentAbilityIndex = 0;
    public int CurrentWeaponIndex => currentAbilityIndex;



    void Update()
    {
        float scroll = Mouse.current.scroll.ReadValue().y;

        if (scroll > 0)
        {
            currentAbilityIndex++;
            if (currentAbilityIndex >= abilities.Length)
            {
                currentAbilityIndex = 0;
            }
            ability = abilities[currentAbilityIndex];
        }
        else if (scroll < 0)
        {
            currentAbilityIndex--;
            if (currentAbilityIndex < 0)
            {
                currentAbilityIndex = abilities.Length - 1;
            }
            ability = abilities[currentAbilityIndex];
        }
        if (currentAbilityIndex > 2)
        {
            currentAbilityIndex = 0;

        }
        if (currentAbilityIndex < 0)
        {
            currentAbilityIndex = abilities.Length - 1;
        }


        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            GameObject projectile = Instantiate(ability.projectile, transform.position, transform.rotation);

            AudioManager.instance.Playclip(ability.shootsound);


            Rigidbody rb = projectile.GetComponent<Rigidbody>();
            rb.AddForce(transform.forward * ability.speed, ForceMode.Impulse);

        }
    }

   
}
