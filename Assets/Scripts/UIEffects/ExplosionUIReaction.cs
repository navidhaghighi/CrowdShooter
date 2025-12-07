using UnityEngine;

public class ExplosionUIReaction : MonoBehaviour, IExplosionFeedbackReaction
{

    public void OnExplosionFeedback(ExplosionFeedbackData data)
    {
        UIManager.Instance.ShowExplosionBadge(data);
    }
}

