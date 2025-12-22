using UnityEngine;

public class HitCounterDeactivateObjects : MonoBehaviour,IGateMaxReachedReaction
{
    [SerializeField] private GameObject[] objectsToDeactivate;

    public void OnGateMaxReached(int maxValue)
    {
        foreach (var obj in objectsToDeactivate)
        {
            if (obj != null)
            {
                obj.SetActive(false);
            }
        }
    }
}
