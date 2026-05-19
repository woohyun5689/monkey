using UnityEngine;

namespace PixelChainPlatformer
{
    public sealed class PixelCameraFollow : MonoBehaviour
    {
        public Transform target;
        public Vector3 offset = new(3f, 0.5f, -10f);
        public float smoothTime = 0.16f;

        private Vector3 velocity;

        private void LateUpdate()
        {
            if (target == null)
            {
                return;
            }

            Vector3 desired = target.position + offset;
            desired.z = -10f;
            transform.position = Vector3.SmoothDamp(transform.position, desired, ref velocity, smoothTime);
        }
    }
}
