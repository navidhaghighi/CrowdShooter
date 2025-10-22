using UnityEngine;

public class RunAnimationOnEnable : MonoBehaviour
{
    private RectTransform myRectTransform;
    public Vector3 translateVector;
    public float duration = 0.5f;


    private void OnEnable()
    {
        if (myRectTransform == null)
        {
            myRectTransform = GetComponent<RectTransform>();
        }
        RunAnimation();
    }

    public void RunAnimation()
    {
        UIAnimator.LerpPosition(this, myRectTransform, translateVector, duration);
    }
}
