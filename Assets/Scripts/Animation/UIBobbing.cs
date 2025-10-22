using UnityEngine;

public class UIBobbing : MonoBehaviour
{
    public float bobAmount = 10f;      // How far it moves (in pixels)
    public float bobSpeed = 2f;        // How fast it moves
    private Vector3 startPos;

    void Start()
    {
        startPos = transform.localPosition;
    }

    void Update()
    {
        float offset = Mathf.Sin(Time.time * bobSpeed) * bobAmount;
        transform.localPosition = startPos + new Vector3(0f, offset, 0f);
    }
}
