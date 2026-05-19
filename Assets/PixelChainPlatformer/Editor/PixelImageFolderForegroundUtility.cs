using System.IO;
using PixelChainPlatformer;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class PixelImageFolderForegroundUtility
{
    private const string ImageFolder = "Assets/image";

    [MenuItem("Tools/Pixel Chain Platformer/Place Image Folder Sprites In Front")]
    public static void PlaceImageFolderSpritesInFront()
    {
        int changed = 0;
        SpriteRenderer[] renderers = Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None);

        foreach (SpriteRenderer spriteRenderer in renderers)
        {
            if (!UsesImageFolderSprite(spriteRenderer))
            {
                continue;
            }

            Undo.RecordObject(spriteRenderer, "Place Image Folder Sprite In Front");
            spriteRenderer.sortingOrder = PixelImageFolderForeground.ForegroundSortingOrder;

            PixelImageFolderForeground foreground = spriteRenderer.GetComponent<PixelImageFolderForeground>();
            if (foreground == null)
            {
                foreground = Undo.AddComponent<PixelImageFolderForeground>(spriteRenderer.gameObject);
            }

            foreground.Apply();
            EditorUtility.SetDirty(spriteRenderer);
            changed++;
        }

        if (changed > 0)
        {
            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        }

        Debug.Log($"Placed {changed} SpriteRenderer(s) using {ImageFolder} sprites in front.");
    }

    [MenuItem("Tools/Pixel Chain Platformer/Reimport Image Folder As 32px Sprites")]
    public static void ReimportImageFolderAs32PixelSprites()
    {
        string[] textureGuids = AssetDatabase.FindAssets("t:Texture2D", new[] { ImageFolder });
        foreach (string guid in textureGuids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        }

        Debug.Log($"Reimported {textureGuids.Length} texture(s) in {ImageFolder} as 32px pixel sprites.");
    }

    private static bool UsesImageFolderSprite(SpriteRenderer spriteRenderer)
    {
        if (spriteRenderer == null || spriteRenderer.sprite == null)
        {
            return false;
        }

        string path = AssetDatabase.GetAssetPath(spriteRenderer.sprite);
        return IsImageFolderPath(path);
    }

    private static bool IsImageFolderPath(string path)
    {
        return !string.IsNullOrEmpty(path)
            && path.Replace('\\', '/').StartsWith(ImageFolder + "/", System.StringComparison.OrdinalIgnoreCase);
    }
}

public sealed class PixelImageFolderImportPostprocessor : AssetPostprocessor
{
    private const string ImageFolder = "Assets/image";

    private void OnPreprocessTexture()
    {
        string normalizedPath = assetPath.Replace('\\', '/');
        if (!normalizedPath.StartsWith(ImageFolder + "/", System.StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        TextureImporter importer = (TextureImporter)assetImporter;
        importer.textureType = TextureImporterType.Sprite;
        importer.spritePixelsPerUnit = PixelLevelData.DefaultPixelsPerUnit;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.mipmapEnabled = false;
        importer.alphaIsTransparency = true;
    }
}
