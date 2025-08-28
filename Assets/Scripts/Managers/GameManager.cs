using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("lISTENING TO")]
    [SerializeField] SO_Event coinPickedEvent;
    [SerializeField] SO_Event enemyKilledEvent;

    private int enemiesCount;
    private int coinsCount;

    [Header("DEBUG")]
    [SerializeField] bool hasKilledAllEnemies = false;
    [SerializeField] bool hasCollectedAllCoins = false;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        coinPickedEvent.OnEventRaised += CoinPickedEvent_OnEventRaised;
        enemyKilledEvent.OnEventRaised += EnemyKilledEvent_OnEventRaised;
    }

    private void EnemyKilledEvent_OnEventRaised(object arg1, object arg2)
    {
        EnemyKilled();
    }

    private void CoinPickedEvent_OnEventRaised(object arg1, object arg2)
    {
        CoinCollected();
    }

    // this should be called by every enemy so we can get it dynamic for each level
    public void AddEnemy()
    {
        enemiesCount++;
    }

    // this should be called by every coin so we can get it dynamic for each level
    public void AddCoin()
    {
        coinsCount++;
        Debug.Log(coinsCount);
    }

    private void CoinCollected()
    {
        coinsCount--;

        if (coinsCount <= -1)
        {
            hasCollectedAllCoins = true;
        }

        CheckIfLevelCompleted();
    }

    private void EnemyKilled()
    {
        enemiesCount--;

        if (enemiesCount <= 0)
        {
            hasKilledAllEnemies = true;
        }

        CheckIfLevelCompleted();
    }

    private void CheckIfLevelCompleted()
    {
        if(hasKilledAllEnemies && hasCollectedAllCoins)
        {
            // load next level or main menu
        }
    }
}
