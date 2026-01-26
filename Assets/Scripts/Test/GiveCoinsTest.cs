using System.Collections;
using UnityEngine;

public class GiveCoinsTest : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(GiveCoinRoutine());
    }
    private IEnumerator GiveCoinRoutine()
    {
#if TEST_GAME
        CoinBank.Instance.AddCoins(500000);
#endif
        //wait for coinbank to initialize
        yield return new WaitForSeconds(1f);

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
