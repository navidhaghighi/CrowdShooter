using System.Collections;
using UnityEngine;

namespace OToon
{
    public class CameraController : MonoBehaviour
    {
        public Transform Target;
        public Transform[] Rotator;
        public float Speed = 50f;

        // Example finale target position/rotation
        [Header("Finale Settings")]
        public Vector3 finalePosition = new Vector3(0, 10, -20);
        public Vector3 finaleRotation = new Vector3(20, 180, 0);

        void Update()
        {
            // existing arrow key controls...
        }

        public void RotateToFinaleView()
        {
            // Instantly snap camera to finale view
            transform.position = finalePosition;
            transform.rotation = Quaternion.Euler(finaleRotation);
        }

        // Or, if you want smooth transition:
        public IEnumerator RotateToFinaleViewSmooth(float duration = 2f)
        {
            Vector3 startPos = transform.position;
            Quaternion startRot = transform.rotation;

            Vector3 endPos = finalePosition;
            Quaternion endRot = Quaternion.Euler(finaleRotation);

            float t = 0;
            while (t < 1)
            {
                t += Time.deltaTime / duration;
                transform.position = Vector3.Lerp(startPos, endPos, t);
                transform.rotation = Quaternion.Slerp(startRot, endRot, t);
                yield return null;
            }
        }
    }
}
