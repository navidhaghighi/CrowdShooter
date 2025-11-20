using UnityEngine;
using UnityEngine.ProBuilder;
using UnityEngine.ProBuilder.MeshOperations;
using System.Collections.Generic;

[ExecuteAlways] // Runs in both Play Mode and Edit Mode
public class ProBuilderChunker : MonoBehaviour
{
    [Tooltip("Number of chunks to split into (approximate).")]
    public int chunkCount = 4;

    private ProBuilderMesh pbMesh;

    // Runs when inspector values change or script reloads
    void OnValidate()
    {
        if (!Application.isPlaying)
        {
            ChunkMesh();
        }
    }

    void ChunkMesh()
    {
        pbMesh = GetComponent<ProBuilderMesh>();
        if (pbMesh == null)
        {
            Debug.LogError("No ProBuilderMesh found on this object.");
            return;
        }

        // Get all faces from the mesh
        List<Face> faces = new List<Face>(pbMesh.faces);
        if (faces.Count == 0) return;

        int facesPerChunk = Mathf.Max(1, faces.Count / chunkCount);

        for (int i = 0; i < chunkCount; i++)
        {
            int start = i * facesPerChunk;
            int end = Mathf.Min(start + facesPerChunk, faces.Count);

            if (start >= end) break;

            List<Face> chunkFaces = faces.GetRange(start, end - start);

            // Duplicate mesh and detach faces
            ProBuilderMesh chunk = ProBuilderMesh.Create(pbMesh.positions, pbMesh.faces);
            chunk.DetachFaces(chunkFaces);

            // Copy material from source
            var srcRenderer = pbMesh.GetComponent<MeshRenderer>();
            var dstRenderer = chunk.GetComponent<MeshRenderer>();
            if (srcRenderer != null && dstRenderer != null)
                dstRenderer.sharedMaterial = srcRenderer.sharedMaterial;

            // Rebuild normals/UVs
            chunk.ToMesh();
            chunk.Refresh();

            // Add physics only in Play Mode
            if (Application.isPlaying)
            {
                var mc = chunk.gameObject.AddComponent<MeshCollider>();
                mc.convex = true;
                chunk.gameObject.AddComponent<Rigidbody>();
            }

            // Slight offset so chunks don’t overlap perfectly
            chunk.transform.position += Random.insideUnitSphere * 0.05f;
        }

        // Disable original mesh
        pbMesh.gameObject.SetActive(false);
    }
}
