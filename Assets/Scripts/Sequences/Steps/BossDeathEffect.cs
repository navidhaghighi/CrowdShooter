using System.Collections;
using UnityEngine;

public class BossDeathEffect : MonoBehaviour,IBossEvents
{
    [SerializeField]
    private GameObject bossObject;
    public void Died()
    {
        StartCoroutine(DieRoutine());   
    }

    private IEnumerator DieRoutine()
    {
        // Placeholder for death effect logic
        yield return new WaitForSeconds(3f);
        bossObject.SetActive(false);
    }

    public void StartedWalking()
    {
    }

    public void StoppedWalking()
    {
    }


}
