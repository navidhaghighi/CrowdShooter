using UnityEngine;

public class BombExplosionVFX : MonoBehaviour,IBombReaction
{


    void Start()
    {

    }

    public void OnCountdownStart(float fuseTime, float explosionRadius)
    {
    }

    public void OnCountdownUpdate(float progress)
    {
    }

    public void OnExplode(GameObject bomb)
    {
        FXManager.Instance.SpawnFX("Explosion",bomb.transform.position);
    }


}
