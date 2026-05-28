using RTLTMPro;
using TMPro;
using UnityEngine;

public class TestLabel : MonoBehaviour
{
    [SerializeField]
    private RTLTextMeshPro label;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            label.text = "26";
        }
    }
}
