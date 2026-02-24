using UnityEngine;

public class SimpleGroundCurve : MonoBehaviour
{
    public float curveStrength = 0.0005f; // tweak this small value
    public Transform player; // drag your player or camera here

    void Update()
    {
        Mesh mesh = GetComponent<MeshFilter>().mesh;
        Vector3[] vertices = mesh.vertices;
        for (int i = 0; i < vertices.Length; i++)
        {
            Vector3 worldPos = transform.TransformPoint(vertices[i]);
            float dist = Vector3.Distance(worldPos, player.position);
            vertices[i].y -= curveStrength * dist * dist; // quadratic curve down
        }
        mesh.vertices = vertices;
        mesh.RecalculateNormals();
    }
}