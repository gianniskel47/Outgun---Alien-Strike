using UnityEngine;

public class CoinBag : MonoBehaviour
{
    private const string COIN = "Coin";

    [Header("Broadcasting to")]
    [SerializeField] SO_Event coinPickedEvent;

    public int CoinsInBag{  get; private set; }

    private PlayerSfxController playerSfxController;

    private void Start()
    {
        playerSfxController = GetComponentInChildren<PlayerSfxController>();
        CoinsInBag = 0;

        // invoke the event on start so the UI is updated with the right values when game starts
        coinPickedEvent.RaiseEvent(CoinsInBag);
    }

    private void PickUpCoin()
    {
        CoinsInBag++;
        coinPickedEvent.RaiseEvent(CoinsInBag);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // if collided with a coin the destroy it and add it to the bag
        if (other.CompareTag(COIN))
        {
            playerSfxController.PlayCoinPickedUpSound();
            PickUpCoin();
            Destroy(other.gameObject);
        }
    }
}
