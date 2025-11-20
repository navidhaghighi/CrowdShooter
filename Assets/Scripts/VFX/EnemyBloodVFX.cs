using UnityEngine;

public class EnemyBloodVFX : MonoBehaviour,IDeathReaction,IHitReaction
{

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }


    public void OnDeath()
    {
        FXManager.Instance.SpawnFX("enemy_blood_splatter", transform.position,transform, Quaternion.identity);
    }

    public void OnHit(int amount, GameObject hitObject)
    {
        FXManager.Instance.SpawnFX("enemy_blood_splatter", transform.position, transform, Quaternion.identity);
    }
}
