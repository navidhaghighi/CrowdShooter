using UnityEngine;
using System.Collections.Generic;

public class DamageTextPool : MonoBehaviour
{
    public static DamageTextPool Instance;

    [SerializeField] private GameObject damageTextPrefab;
    [SerializeField] private int initialSize = 20;
    [SerializeField] private Canvas canvas; // assign your UI canvas here

    private readonly Queue<DamageText> pool = new Queue<DamageText>();
    private Camera mainCam;

    void Awake()
    {
        Instance = this;
        mainCam = Camera.main;

        for (int i = 0; i < initialSize; i++)
            pool.Enqueue(CreateNew());
    }

    private DamageText CreateNew()
    {
        var obj = Instantiate(damageTextPrefab, canvas.transform); // parent to canvas
        obj.gameObject.SetActive(false);
        return obj.GetComponent<DamageText>();
    }

    /// <summary>
    /// Spawns a damage text at the world position, but places it onscreen in UI space.
    /// </summary>
    public void Spawn(int amount, Vector3 worldPosition, Color color)
    {
        var dmgText = (pool.Count > 0) ? pool.Dequeue() : CreateNew();
        dmgText.gameObject.SetActive(true);

        // Always use the current active camera
        Vector3 screenPos = Camera.main.WorldToScreenPoint(worldPosition);

        dmgText.transform.position = screenPos;
        dmgText.Initialize(amount, color);
    }

    public void Release(DamageText dmgText)
    {
        dmgText.gameObject.SetActive(false);
        pool.Enqueue(dmgText);
    }
}