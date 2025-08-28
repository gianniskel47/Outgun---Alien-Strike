using System.Collections;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [SerializeField] private float playerAwarnessDistance;
    [SerializeField] private float speed = 0.5f;
    [SerializeField] private int damage; // to be used later
    [SerializeField] private float attackCoolDown = 0.2f; // to be used later
    [SerializeField] private Transform launchPoint;
    [SerializeField] AudioSource fireSound;

    private Transform playerTransform;
    private float enemyToPlayerDistance;
    public bool AwareOfPlayer { get; private set; }
    private Coroutine fireCoroutine;
    private Animator animator;

    void Start()
    {
        GameManager.Instance.AddEnemy();

        animator = GetComponentInChildren<Animator>();
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
        }
        else
        {
            Debug.LogWarning("Player not found in the scene!");
        }
    }

    // Update is called once per frame
    void Update()
    {
        EnemyMovement();
    }

    private void MoveTowardsPlayer(float speed)
    {
        float direction = Mathf.Sign(playerTransform.position.x - transform.position.x);
        transform.position += new Vector3(direction * speed * Time.deltaTime, 0, 0);
        if (direction > 0)
        {
            this.transform.eulerAngles = new Vector3(0, 0, 0);
        }
        else
        {
            this.transform.eulerAngles = new Vector3(0, 180, 0);
        }
    }

    private void PlayerAwarness()
    {
        enemyToPlayerDistance = Vector2.Distance(transform.position, playerTransform.position);
        if (enemyToPlayerDistance < playerAwarnessDistance)
        {
            AwareOfPlayer = true;
        }
        else
        {
            AwareOfPlayer = false;
        }
    }

    private void EnemyMovement()
    {
        PlayerAwarness();
        if (AwareOfPlayer)
        {
            MoveTowardsPlayer(speed);
            animator.SetBool("Move_Bool", true);
            fireCoroutine ??= StartCoroutine(Firing());
        }
        else
        {
            animator.SetBool("Move_Bool", false);
            if (fireCoroutine != null)
            {
                StopCoroutine(fireCoroutine);
                fireCoroutine = null;
            }
            return;
        }
    }

    private void EnemyShooting()
    {
        GameObject projectile = PoolManager.Instance.Get("StandardAttackEnemy");

        if (projectile != null)
        {
            fireSound.Play();
            projectile.transform.position = launchPoint.transform.position;
            projectile.transform.rotation = gameObject.transform.rotation;
            projectile.SetActive(true);

            // If your projectile has its own movement script, it can start moving now
        }
        else
        {
            Debug.LogWarning("No projectile available in pool!");
        }
    }

    private IEnumerator Firing()
    {
        while (true)
        {
            yield return new WaitForSeconds(2.0f);
            EnemyShooting();
        }
    }
}
