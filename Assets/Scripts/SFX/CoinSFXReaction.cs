using UnityEngine;

public class CoinSfxReaction : MonoBehaviour, ICoinTotalChangedReaction
{
    [SerializeField] private string coinChangeSfx = "coin_finish"; // name of your SFX
    private bool initialized = false;

    private int cachedCoinTotal = 0;

    public void OnCoinTotalChanged(int newTotal)
    {
        // First call is just initialization, cache the starting value
        if (!initialized)
        {
            initialized = true;
            cachedCoinTotal = newTotal;
            return;
        }

        // Only play SFX if coin total increased
        if (newTotal > cachedCoinTotal)
        {
            SoundManager.Instance.PlaySound(coinChangeSfx, transform.position);
        }

        // Update cached value
        cachedCoinTotal = newTotal;
    }
}