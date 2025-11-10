using System.Collections;
using UnityEngine;

public class HonkCarHorn : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(HonkHorn());
    }

    private IEnumerator HonkHorn()
    {
        while (true)
        {
            SoundManager.Instance.PlaySound("car_horn", transform.position);
            yield return new WaitForSeconds(5f); // Wait for 1 second

        }
        // Play the car horn sound effect here
    }
}
