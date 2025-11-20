using UnityEngine;

public class ExploderEnemyVFX : MonoBehaviour,ISelfExplodeReaction
{
    public void OnExplode(GameObject bomber)
    {
        FXManager.Instance.SpawnFX("Explosion", bomber.transform.position);
    }

    public void OnSelfExplodeStart(GameObject bomber, Transform target)
    {
    }

    public void OnTimedOut(GameObject bomber)
    {
    }

}
