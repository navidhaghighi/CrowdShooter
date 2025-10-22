using UnityEngine;

public class MapClickHandler : MonoBehaviour
{
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                MapNode node = hit.collider.GetComponent<MapNode>();
                if (node != null)
                    node.OnClick();
            }
        }
    }
}
