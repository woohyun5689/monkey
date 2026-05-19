using UnityEngine;

namespace PixelChainPlatformer
{
    [ExecuteAlways]
    [DisallowMultipleComponent]
    public sealed class PixelImageFolderForeground : MonoBehaviour
    {
        public const int ForegroundSortingOrder = 1000;

        [SerializeField] private int sortingOrder = ForegroundSortingOrder;

        private void OnEnable()
        {
            Apply();
        }

        private void OnValidate()
        {
            Apply();
        }

        public void Apply()
        {
            SpriteRenderer[] renderers = GetComponentsInChildren<SpriteRenderer>(true);
            foreach (SpriteRenderer spriteRenderer in renderers)
            {
                spriteRenderer.sortingOrder = sortingOrder;
            }
        }
    }
}
