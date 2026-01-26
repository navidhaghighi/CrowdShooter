using UnityEngine;

public class ScreenFlashOnSoldierDeath : MonoBehaviour, ISoldierCountChangedReaction
{
    public void OnSoldierCountChanged(int newCount, int delta, bool silent)
    {
        if(delta< 0 &&!silent)
        {
           ScreenFlash.Instance.StartFlashOnce(Color.red, 0.1f, 0.1f,1,0.1f);
        }
    }
}
