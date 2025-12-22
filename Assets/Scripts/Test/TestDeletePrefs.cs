using UnityEngine;

public class TestDeletePrefs : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
#if TEST_GAME
        PlayerPrefs.DeleteAll();
#endif
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
