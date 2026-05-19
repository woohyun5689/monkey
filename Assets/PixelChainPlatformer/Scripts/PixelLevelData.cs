using System;
using System.Collections.Generic;
using UnityEngine;

namespace PixelChainPlatformer
{
    public enum PixelTileType
    {
        Ground,
        Hazard
    }

    public enum PixelObjectType
    {
        Start,
        Goal,
        Hook,
        Coin
    }

    [Serializable]
    public struct PixelTileEntry
    {
        public int x;
        public int y;
        public PixelTileType type;

        public PixelTileEntry(int x, int y, PixelTileType type)
        {
            this.x = x;
            this.y = y;
            this.type = type;
        }
    }

    [Serializable]
    public struct PixelObjectEntry
    {
        public int x;
        public int y;
        public PixelObjectType type;

        public PixelObjectEntry(int x, int y, PixelObjectType type)
        {
            this.x = x;
            this.y = y;
            this.type = type;
        }
    }

    [CreateAssetMenu(menuName = "Pixel Chain Platformer/Level Data", fileName = "PixelLevelData")]
    public sealed class PixelLevelData : ScriptableObject
    {
        public const int DefaultTileSizePixels = 32;
        public const int DefaultPixelsPerUnit = 32;

        [Min(1)] public int width = 36;
        [Min(1)] public int height = 20;
        [Min(1)] public int tileSizePixels = DefaultTileSizePixels;
        [Min(1)] public int pixelsPerUnit = DefaultPixelsPerUnit;
        public List<PixelTileEntry> tiles = new();
        public List<PixelObjectEntry> objects = new();

        public Vector2Int ClampCell(Vector2Int cell)
        {
            return new Vector2Int(Mathf.Clamp(cell.x, 0, width - 1), Mathf.Clamp(cell.y, 0, height - 1));
        }

        public Vector3 CellToWorldCenter(int x, int y)
        {
            return new Vector3(x + 0.5f, -y - 0.5f, 0f);
        }

        public bool HasStart()
        {
            return objects.Exists(item => item.type == PixelObjectType.Start);
        }

        public PixelObjectEntry GetStart()
        {
            PixelObjectEntry fallback = new(2, Mathf.Max(0, height - 3), PixelObjectType.Start);
            return objects.Find(item => item.type == PixelObjectType.Start).Equals(default(PixelObjectEntry)) && !HasStart()
                ? fallback
                : objects.Find(item => item.type == PixelObjectType.Start);
        }

        public void SetTile(Vector2Int cell, PixelTileType type)
        {
            RemoveAt(cell);
            tiles.Add(new PixelTileEntry(cell.x, cell.y, type));
        }

        public void SetObject(Vector2Int cell, PixelObjectType type)
        {
            RemoveAt(cell);
            if (type == PixelObjectType.Start || type == PixelObjectType.Goal)
            {
                objects.RemoveAll(item => item.type == type);
            }

            objects.Add(new PixelObjectEntry(cell.x, cell.y, type));
        }

        public void RemoveAt(Vector2Int cell)
        {
            tiles.RemoveAll(item => item.x == cell.x && item.y == cell.y);
            objects.RemoveAll(item => item.x == cell.x && item.y == cell.y);
        }

        public void ResetToSample()
        {
            width = 36;
            height = 20;
            tileSizePixels = DefaultTileSizePixels;
            pixelsPerUnit = DefaultPixelsPerUnit;
            tiles.Clear();
            objects.Clear();

            for (int x = 0; x < width; x++)
            {
                tiles.Add(new PixelTileEntry(x, height - 1, PixelTileType.Ground));
            }

            for (int x = 0; x < 7; x++)
            {
                tiles.Add(new PixelTileEntry(x, height - 2, PixelTileType.Ground));
            }

            for (int x = 9; x < 15; x++)
            {
                tiles.Add(new PixelTileEntry(x, 16, PixelTileType.Ground));
            }

            for (int x = 18; x < 22; x++)
            {
                tiles.Add(new PixelTileEntry(x, 14, PixelTileType.Ground));
            }

            for (int x = 25; x < 32; x++)
            {
                tiles.Add(new PixelTileEntry(x, 16, PixelTileType.Ground));
            }

            for (int x = 15; x < 18; x++)
            {
                tiles.Add(new PixelTileEntry(x, height - 1, PixelTileType.Hazard));
            }

            for (int x = 22; x < 25; x++)
            {
                tiles.Add(new PixelTileEntry(x, height - 1, PixelTileType.Hazard));
            }

            objects.Add(new PixelObjectEntry(2, 17, PixelObjectType.Start));
            objects.Add(new PixelObjectEntry(33, 15, PixelObjectType.Goal));
            objects.Add(new PixelObjectEntry(11, 10, PixelObjectType.Hook));
            objects.Add(new PixelObjectEntry(18, 8, PixelObjectType.Hook));
            objects.Add(new PixelObjectEntry(18, 9, PixelObjectType.Hook));
            objects.Add(new PixelObjectEntry(25, 9, PixelObjectType.Hook));
            objects.Add(new PixelObjectEntry(12, 15, PixelObjectType.Coin));
            objects.Add(new PixelObjectEntry(20, 13, PixelObjectType.Coin));
            objects.Add(new PixelObjectEntry(28, 15, PixelObjectType.Coin));
        }
    }
}
