using UnityEngine;

public class WheelSpin : MonoBehaviour, IBombReaction
{
    public enum RotationAxis
    {
        X,
        Y,
        Z
    }

    [SerializeField] private RotationAxis axis = RotationAxis.Z; // default to Z
    [SerializeField] private float rotationSpeed = 360f;

    private bool isSpinning = true;

    void Update()
    {
        if (!isSpinning) return;

        Vector3 rotationVector = axis switch
        {
            RotationAxis.X => Vector3.right,
            RotationAxis.Y => Vector3.up,
            RotationAxis.Z => Vector3.forward,
            _ => Vector3.forward
        };

        transform.Rotate(rotationVector, rotationSpeed * Time.deltaTime);
    }

    // IBombReaction implementation
    public void OnExplode(GameObject bomb)
    {
        StopSpinning();
    }

    public void OnCountdownStart(float fuseTime, float explosionRadius)
    {
        StopSpinning();
    }

    public void OnCountdownUpdate(float progress)
    {
        // Optional: could slow down gradually instead of stopping instantly
    }

    private void StopSpinning()
    {
        isSpinning = false;
    }
}
