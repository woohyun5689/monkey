using UnityEngine;

namespace PixelChainPlatformer
{
    public static class PixelSpriteFactory
    {
        private static Sprite whiteTileSprite;

        public static Sprite WhiteTileSprite
        {
            get
            {
                if (whiteTileSprite != null)
                {
                    return whiteTileSprite;
                }

                Texture2D texture = new(PixelLevelData.DefaultTileSizePixels, PixelLevelData.DefaultTileSizePixels, TextureFormat.RGBA32, false)
                {
                    filterMode = FilterMode.Point,
                    wrapMode = TextureWrapMode.Clamp,
                    name = "Generated 32px White Tile"
                };

                Color32[] pixels = new Color32[PixelLevelData.DefaultTileSizePixels * PixelLevelData.DefaultTileSizePixels];
                for (int i = 0; i < pixels.Length; i++)
                {
                    pixels[i] = Color.white;
                }

                texture.SetPixels32(pixels);
                texture.Apply(false, true);
                whiteTileSprite = Sprite.Create(
                    texture,
                    new Rect(0, 0, PixelLevelData.DefaultTileSizePixels, PixelLevelData.DefaultTileSizePixels),
                    new Vector2(0.5f, 0.5f),
                    PixelLevelData.DefaultPixelsPerUnit);
                whiteTileSprite.name = "Generated 32px White Tile Sprite";
                return whiteTileSprite;
            }
        }
    }
}
