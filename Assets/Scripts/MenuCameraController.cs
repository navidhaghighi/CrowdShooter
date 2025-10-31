using UnityEngine;

public class MenuCameraController : MonoBehaviour
{
    public Unity.Cinemachine.CinemachineCamera menuVCam;
    public float panSpeed = 10f;
    public float zoomSpeed = 5f;
    public float minHeight = 5f;
    public float maxHeight = 20f;

    private Transform camTransform;
    private float targetHeight;

    private void Awake()
    {
        if (menuVCam != null)
        {
            camTransform = menuVCam.transform;
            targetHeight = camTransform.position.y;
        }
    }

    void Update()
    {
#if UNITY_EDITOR
        HandleEditorInput();
#elif UNITY_ANDROID
        HandleTouchInput();
#endif

        if (camTransform != null)
        {
            Vector3 camPos = camTransform.position;
            camPos.y = Mathf.Lerp(camPos.y, targetHeight, Time.deltaTime * zoomSpeed);
            camTransform.position = camPos;
        }
    }

    private void HandleEditorInput()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 move = new Vector3(h, 0f, v) * panSpeed * Time.deltaTime;
        camTransform.Translate(move, Space.World);                                                                                                                                                                             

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
            camTransform.Translate(delta * panSpeed * Time.deltaTime, Space.World);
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
