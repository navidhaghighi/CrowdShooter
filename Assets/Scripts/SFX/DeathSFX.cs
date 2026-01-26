using UnityEngine;

public class DeathSFX : MonoBehaviour,IDeathReaction
{   
    [SerializeField]
    private string sfxKey = "soldier_death";
    public void OnDeath()
    {
        //right now i only play soldier death sound here, in future we can expand this to enemies as well.
        SoundManager.Instance.PlaySound(sfxKey,transform.position,0.25f);
    }


}
