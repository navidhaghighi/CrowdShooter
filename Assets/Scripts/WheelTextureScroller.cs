using UnityEngine;

public class WheelTextureScroller : MonoBehaviour
{
    public Renderer wheelRenderer;
    public Vector2 scrollDirection = new Vector2(0f, 1f); // vertical scroll
    public float scrollSpeed = 1f;

    private Vector2 offset;

    void Update()
    {
        offset += scrollDirection * scrollSpeed * Time.deltaTime;
        wheelRenderer.material.mainTextureOffset = offset;
    }
}
