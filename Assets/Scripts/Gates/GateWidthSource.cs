using UnityEngine;

public class QuadWidthSource : MonoBehaviour, IWidthSource
{
    [SerializeField] private Transform quad;

    public float GetWidth()
    {
        var mf = quad.GetComponent<MeshFilter>();
        if (mf == null || mf.sharedMesh == null) return quad.localScale.x;
        return mf.sharedMesh.bounds.size.x * quad.localScale.x;
    }
}
