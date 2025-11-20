using UnityEngine;

public class BombSFX : MonoBehaviour,IBombReaction,ISelfExplodeReaction
{
    public void OnCountdownStart(float fuseTime, float explosionRadius)
    {
        SoundManager.Instance.PlaySound("bomb_drop", transform.position);

    }

    public void OnCountdownUpdate(float progress)
    {
        SoundManager.Instance.PlaySound("bomb_beep", transform.position);
    }

    public void OnExplode(GameObject bomb)
    {
        SoundManager.Instance.PlaySound("bomb_explosion", transform.position);
    }

    public void OnSelfExplodeStart(GameObject bomber, Transform target)
    {
        SoundManager.Instance.PlaySound("bomb_beep", transform.position);
    }

    public void OnTimedOut(GameObject bomber)
    {
        SoundManager.Instance.PlaySound("bomb_explosion", transform.position);
    }
}
