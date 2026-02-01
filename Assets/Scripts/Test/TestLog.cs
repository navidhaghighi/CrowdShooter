using System.Collections;
using UnityEngine;

public class TestLog : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(TestCoroutine());
    }

    private IEnumerator TestCoroutine()
    {
        while (true)
        {
            Debug.Log("[TestLog] Test log at " + Time.time);
            yield return new WaitForSeconds(10f);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
