using UnityEngine;

public class LerpAnimation : MonoBehaviour
{
    public Vector3 translateVector;
    public float duration = 0.5f;
    private RectTransform myRectTransform;


    private void Awake()
    {
        myRectTransform = GetComponent<RectTransform>();
    }

    public void RunAnimation()
    {
        UIAnimator.LerpPosition(this, myRectTransform,translateVector,duration);
    }
}
