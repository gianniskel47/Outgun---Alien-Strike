using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameplayUI : MonoBehaviour
{
    [Header("Config")]
    [SerializeField] float timeToFadeScreen;

    [Header("References")]
    [SerializeField] Image healthBarImage;
    [SerializeField] TextMeshProUGUI healthText;
    [SerializeField] TextMeshProUGUI coinText;
    [SerializeField] GameObject gameOverScreen;

    [Header("Listening to")]
    [SerializeField] SO_Event takeDamageEvent;
    [SerializeField] SO_Event coinPickedEvent;
    [SerializeField] SO_Event deathEvent;

    private void Start()
    {
        // this event is invoked when player is taking damage
        takeDamageEvent.OnEventRaised += TakeDamageEvent_OnEventRaised;

        // this event is invoked when player is picking coin
        coinPickedEvent.OnEventRaised += UpdateCoinText_OnEventRaised;

        // this event is invoked when player dies
        deathEvent.OnEventRaised += DeathEvent_OnEventRaised;
    }

    private void OnDisable()
    {
        takeDamageEvent.OnEventRaised -= TakeDamageEvent_OnEventRaised;
        coinPickedEvent.OnEventRaised -= UpdateCoinText_OnEventRaised;
        deathEvent.OnEventRaised -= DeathEvent_OnEventRaised;
    }

    private void DeathEvent_OnEventRaised(object arg1, object arg2)
    {
        StartCoroutine(FadeGameOverScreen());
    }
    private IEnumerator FadeGameOverScreen()
    {
        gameOverScreen.SetActive(true);
        CanvasGroup gameOverCanvasGroup = gameOverScreen.GetComponent<CanvasGroup>();
        float timer = 0;
        float target = 1;

        while (timer < timeToFadeScreen)
        {
            timer += Time.deltaTime;
            gameOverCanvasGroup.alpha = Mathf.Lerp(gameOverCanvasGroup.alpha, target, timer / timeToFadeScreen);
            yield return null;
        }

        gameOverCanvasGroup.alpha = target;
    }

    private void UpdateCoinText_OnEventRaised(object currentCoins, object arg2)
    {
        int coins = (int)currentCoins;
        UpdateCoinsText(coins);
    }

    private void TakeDamageEvent_OnEventRaised(object maxHP, object currentHP)
    {
        float maxHealth = (float)maxHP;
        float currentHealth = (float)currentHP;  

        UpdateHealth(maxHealth, currentHealth);
    }

    // update health on UI
    private void UpdateHealth(float maxHealth, float currentHealth)
    {
        healthBarImage.fillAmount = currentHealth / maxHealth;
        healthText.text = $"{currentHealth}/{maxHealth}";
    }

    // update coins on UI
    private void UpdateCoinsText(int coins)
    {
        coinText.text = coins.ToString();
    }
}
