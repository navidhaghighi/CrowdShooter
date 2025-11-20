using UnityEngine;

public class WheelSpin : MonoBehaviour
{
    [SerializeField]
    private bool rotateOnXAxis = false;
    public float rotationSpeed = 360f;

    void Update()
    {
        if(rotateOnXAxis)
            transform.Rotate(Vector3.right, rotationSpeed * Time.deltaTime);
        else
            transform.Rotate(Vector3.forward, rotationSpeed * Time.deltaTime);
    }
}
