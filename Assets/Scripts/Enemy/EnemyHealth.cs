using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public int CurrentHealth { get; private set; }
    [SerializeField] private int maxHealth = 3;

    [Header("Broadcasting To")]
    [SerializeField] SO_Event enemyKilledEvent;

    private void Start()
    {
        CurrentHealth = maxHealth;
    }
    public void TakeDamage(int damage)
    {
        CurrentHealth -= damage;

        if (CurrentHealth <= 0)
        {
            CurrentHealth = 0;
            CurrentHealth -= damage;
            if (CurrentHealth <= 0)
            {
                enemyKilledEvent.RaiseEvent();
                CurrentHealth = 0;
                Destroy(gameObject); // Will be changed to pooling depending on level design
            }
        }
    }

    // Will be changed depending on how the player attacks
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            Debug.LogError("Collided with player");
            TakeDamage(1);
        }
    }
}
