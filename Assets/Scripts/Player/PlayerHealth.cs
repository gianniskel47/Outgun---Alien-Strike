using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int CurrentHealth {  get; private set; }

    [Header("Config")]
    [SerializeField] private int maxHealth = 5;

    [Header("Broadcasting to")]
    [SerializeField] SO_Event takeDamageEvent;
    [SerializeField] SO_Event deathEvent;

    private void Start()
    {
        CurrentHealth = maxHealth;

        // invoke the event on start so the UI is updated with the right values when game starts
        takeDamageEvent.RaiseEvent((float)maxHealth, (float)CurrentHealth);
    }

    /// <summary>
    /// Function for the player to be damaged
    /// </summary>
    /// <param name="damage"> damage amount has to be a positive number </param>
    public void TakeDamage(int damage)
    {
        CurrentHealth -= damage;

        // play some kind of particle...

        if(CurrentHealth <= 0)
        {
            // safety in case health drops below 0
            // so for example health on UI doesnt show -10
            CurrentHealth = 0;
            Death();
        }

        takeDamageEvent.RaiseEvent((float)maxHealth, (float)CurrentHealth);
    }

    /// <summary>
    /// Function for the player to be damaged
    /// </summary>
    public void Heal(int heal)
    {
        CurrentHealth += heal;

        // play some kind of particle...

        if (CurrentHealth > maxHealth)
        {
            // safety in case health goes above max health
            CurrentHealth = maxHealth;
        }

        takeDamageEvent.RaiseEvent((float)maxHealth, (float)CurrentHealth);
    }

    private void Death()
    {
        deathEvent.RaiseEvent();
        // play animation, etc
        Destroy(gameObject);
    }
}
