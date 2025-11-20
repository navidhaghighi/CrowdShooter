using UnityEngine;

public class DeathSFX : MonoBehaviour,IDeathReaction
{
    public void OnDeath()
    {
        //right now i only play soldier death sound here, in future we can expand this to enemies as well.
        SoundManager.Instance.PlaySound("soldier_death",transform.position);
    }


}
