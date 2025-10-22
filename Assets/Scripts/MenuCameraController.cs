using UnityEngine;

public class MenuCameraController : MonoBehaviour
{
    public float panSpeed = 10f;
    public float zoomSpeed = 5f;
    public float minHeight = 5f;
    public float maxHeight = 20f;

    private Camera cam;
    private float targetHeight;

    private void Awake()
    {
        cam = Camera.main;
        targetHeight = cam.transform.position.y;
    }

    void Update()
    {
#if UNITY_EDITOR
        HandleEditorInput();
#elif UNITY_ANDROID
        HandleTouchInput();
#endif

        // Smooth vertical zoom interpolation
        Vector3 camPos = cam.transform.position;
        camPos.y = Mathf.Lerp(camPos.y, targetHeight, Time.deltaTime * zoomSpeed);
        cam.transform.position = camPos;
    }

    private void HandleEditorInput()
    {
        float h = Input.GetAxis("Horizontal"); // A/D → X
        float v = Input.GetAxis("Vertical");   // W/S → Z

        Vector3 move = new Vector3(h, 0f, v) * panSpeed * Time.deltaTime;
        transform.Translate(move, Space.World);

        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) > 0.01f)
        {
            targetHeight = Mathf.Clamp(targetHeight - scroll * 10f, minHeight, maxHeight);
        }
    }

    private void HandleTouchInput()
    {
        if (Input.touchCount == 1)
        {
            Touch touch = Input.GetTouch(0);
            Vector3 delta = new Vector3(-touch.deltaPosition.x, 0f, -touch.deltaPosition.y);
            transform.Translate(delta * panSpeed * Time.deltaTime, Space.World);
        }
        else if (Input.touchCount == 2)
        {
            Touch t0 = Input.GetTouch(0);
            Touch t1 = Input.GetTouch(1);

            float prevDist = (t0.position - t0.deltaPosition - (t1.position - t1.deltaPosition)).magnitude;
            float currDist = (t0.position - t1.position).magnitude;
            float delta = prevDist - currDist;

            targetHeight = Mathf.Clamp(targetHeight + delta * 0.1f, minHeight, maxHeight);
        }
    }
}
