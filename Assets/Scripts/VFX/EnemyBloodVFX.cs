using UnityEngine;

public class EnemyBloodVFX : MonoBehaviour,IHitReaction
{

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }


    public void OnHit(int amount,GameObject hitObject)
    {
        FXManager.Instance.SpawnFX("enemy_blood_splatter", hitObject. transform.position,hitObject.transform, Quaternion.identity);
    }


}
