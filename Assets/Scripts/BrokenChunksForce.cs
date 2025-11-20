using UnityEngine;

public class BrokenChunksForce : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Rigidbody rb = this.GetComponent<Rigidbody>();
        rb.AddForce(Random.onUnitSphere * Random.Range(1f, 3f), ForceMode.Impulse);
        rb.AddTorque(Random.insideUnitSphere * Random.Range(0.3f, 2f), ForceMode.Impulse);


    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
