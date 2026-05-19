using UnityEngine;

namespace PixelChainPlatformer
{
    [CreateAssetMenu(menuName = "Pixel Chain Platformer/Tile Art Set", fileName = "PixelTileArtSet")]
    public sealed class PixelTileArtSet : ScriptableObject
    {
        [Header("Tiles")]
        public Sprite groundSprite;
        public Sprite hazardSprite;
        public Sprite wallSprite;

        [Header("Objects")]
        public Sprite hookSprite;
        public Sprite coinSprite;
        public Sprite startSprite;
        public Sprite goalSprite;
        public Sprite playerSprite;

        [Header("Player Size")]
        public Vector2 playerVisualSize = new(0.8f, 1.0f);
        public Vector2 playerColliderSize = new(0.56f, 0.92f);

        [Header("Fallback Colors")]
        public Color groundColor = new(0.45f, 0.31f, 0.24f);
        public Color hazardColor = new(0.84f, 0.18f, 0.29f);
        public Color hookColor = new(0.25f, 0.72f, 0.65f);
        public Color coinColor = new(0.90f, 0.71f, 0.30f);
        public Color startColor = new(0.54f, 0.70f, 1f);
        public Color goalColor = new(0.33f, 0.75f, 0.44f);
        public Color playerColor = Color.white;

        public Sprite Ground => groundSprite != null ? groundSprite : wallSprite;
        public Sprite Hazard => hazardSprite;
        public Sprite Hook => hookSprite;
        public Sprite Coin => coinSprite;
        public Sprite Start => startSprite;
        public Sprite Goal => goalSprite;
        public Sprite Player => playerSprite;
    }
}
