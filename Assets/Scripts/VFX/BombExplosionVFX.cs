using UnityEngine;

public class BombExplosionVFX : MonoBehaviour,IBombReaction,ISelfExplodeReaction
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

    public void OnSelfExplodeStart(GameObject bomber, Transform target)
    {
    }

    public void OnTimedOut(GameObject bomber)
    {
    }
}
