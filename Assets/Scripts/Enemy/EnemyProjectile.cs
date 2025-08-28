using UnityEngine;

public class EnemyProjectile : MonoBehaviour
{
    [SerializeField] private float speed = 10f;
    public float lifetime = 5f;
    private float basicDamage = 1;
    private float lifeTimer;
    [SerializeField] private SO_Event takeDamageEvent;

    private void OnEnable()
    {
        lifeTimer = lifetime;
    }

    private void Update()
    {
        // Move forward along local X-axis
        transform.position += speed * Time.deltaTime * transform.right;

        // Countdown lifetime
        lifeTimer -= Time.deltaTime;
        if (lifeTimer <= 0f)
        {
            gameObject.SetActive(false); 
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            gameObject.SetActive(false); 
            takeDamageEvent.RaiseEvent(basicDamage);
        }
    }
}
