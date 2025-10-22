using UnityEngine;

public class TestGiveCoin : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PlayerPrefs.SetInt("CurrentCoins", 10000);
    }

    
}
