using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

[ExecuteAlways]
public class CylinderSpikeRing : MonoBehaviour
{
    [Header("Targets")]
    [SerializeField] private Transform cylinder;          // Assign your cylinder here
    [SerializeField] private Renderer cylinderRenderer;   // Optional: for accurate bounds

    [Header("Spike prefab")]
    [SerializeField] private GameObject spikePrefab;      // Cone/pyramid mesh prefab (pivot at base)

    [Header("Ring layout")]
    [SerializeField, Min(3)] private int spikesPerRing = 12;
    [SerializeField, Min(1)] private int ringCount = 3;
    [SerializeField] private float verticalPadding = 0.05f;
    [SerializeField] private float radiusOffset = 0f;     // Push spikes out (+) or in (−)
    [SerializeField] private bool useCylinderUp = true;   // Align ring to cylinder's up axis

    [Header("Spawn controls")]
    [SerializeField] private bool autoRespawnOnEdit = true;
    [SerializeField] private bool clearOnSpawn = true;

    [ContextMenu("Spawn Spikes")]
    public void SpawnSpikes()
    {
        if (cylinder == null || spikePrefab == null)
        {
            Debug.LogWarning("Assign both cylinder and spikePrefab.");
            return;
        }

        // Determine radius and height
        float radius;
        float height;

        if (cylinderRenderer != null)
        {
            var b = cylinderRenderer.bounds;
            radius = (b.extents.x + b.extents.z) * 0.5f;
            height = b.size.y;
        }
        else
        {
            var ls = cylinder.lossyScale;
            radius = 0.5f * (ls.x + ls.z) * 0.5f;
            height = ls.y;
        }

        // Clear previous spikes
        if (clearOnSpawn) ClearChildrenNamed("_SPIKE_");

        // Build ring axes
        Vector3 up = useCylinderUp ? cylinder.up : Vector3.up;
        Vector3 right = Vector3.Normalize(Vector3.Cross(up, Vector3.forward));
        if (right.sqrMagnitude < 1e-6f) right = Vector3.right;
        Vector3 forward = Vector3.Normalize(Vector3.Cross(up, right));

        // Compute vertical ring positions using full height
        Vector3 bottom = cylinder.position - up * (height * 0.5f - verticalPadding);
        Vector3 top = cylinder.position + up * (height * 0.5f - verticalPadding);

        for (int ring = 0; ring < ringCount; ring++)
        {
            float t = (ringCount == 1) ? 0.5f : (float)ring / (ringCount - 1);
            Vector3 ringCenter = Vector3.Lerp(bottom, top, t);

            for (int i = 0; i < spikesPerRing; i++)
            {
                float angle = i * Mathf.PI * 2f / spikesPerRing;
                Vector3 dir = Mathf.Cos(angle) * right + Mathf.Sin(angle) * forward;
                dir.Normalize();

                Vector3 pos = ringCenter + dir * (radius + radiusOffset);
                Quaternion rot = Quaternion.LookRotation(dir, up) * spikePrefab.transform.rotation;

                GameObject spike = null;

#if UNITY_EDITOR
                if (!Application.isPlaying)
                {
                    spike = (GameObject)PrefabUtility.InstantiatePrefab(spikePrefab, transform);
                    if (spike != null)
                    {
                        spike.transform.position = pos;
                        spike.transform.rotation = rot;
                    }
                }
                else
#endif
                {
                    spike = Instantiate(spikePrefab, pos, rot, transform);
                }

                if (spike == null)
                {
                    Debug.LogError("Spike instantiation failed. Check that spikePrefab is a valid prefab.");
                    continue;
                }

                spike.name = $"_SPIKE_{ring}_{i}";
            }
        }
    }

    private void ClearChildrenNamed(string prefix)
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            var c = transform.GetChild(i);
            if (c.name.StartsWith(prefix))
            {
#if UNITY_EDITOR
                if (!Application.isPlaying) Undo.DestroyObjectImmediate(c.gameObject);
                else Destroy(c.gameObject);
#else
                Destroy(c.gameObject);
#endif
            }
        }
    }


}
