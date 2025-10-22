using UnityEngine;
using UnityEngine.UI;

public class FillAnimator : MonoBehaviour
{
    public Image crossImage;
    public float fillSpeed = 2f; // Fill cycles per second

    private float timer;

    void Update()
    {
        timer += Time.deltaTime * fillSpeed;
        float pingPong = Mathf.PingPong(timer, 1f);
        crossImage.fillAmount = pingPong;
    }
}
