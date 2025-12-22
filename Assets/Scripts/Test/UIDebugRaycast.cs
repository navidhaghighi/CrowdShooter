using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class UIDebugRaycast : MonoBehaviour
{
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            GameObject clicked = EventSystem.current.currentSelectedGameObject;
            if (clicked != null)
            {
                Debug.Log("Clicked UI element: " + clicked.name);
            }
            else
            {
                Debug.Log("No UI element clicked.");
            }

        }
    }
}