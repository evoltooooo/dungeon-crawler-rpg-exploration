using System.IO;
using UnityEditor;
using UnityEngine;

public static class CreateOverlayTextures
{
    private const int Size = 1024;
    private const string FolderPath = "Assets/UI/Overlays";

    [MenuItem("Tools/Overlay/Create Dark Overlay Textures")]
    public static void CreateTextures()
    {
        if (!Directory.Exists(FolderPath))
        {
            Directory.CreateDirectory(FolderPath);
        }

        CreateBottomGradient();
        CreateSideGradient();
        CreateVignette();

        AssetDatabase.Refresh();

        SetAsSprite($"{FolderPath}/grad_bottom.png");
        SetAsSprite($"{FolderPath}/grad_side.png");
        SetAsSprite($"{FolderPath}/vignette_soft.png");

        Debug.Log("Dark overlay textures created successfully.");
    }

    private static void CreateBottomGradient()
    {
        Texture2D tex = new Texture2D(Size, Size, TextureFormat.RGBA32, false);

        for (int y = 0; y < Size; y++)
        {
            float t = (float)y / (Size - 1);

            // y bawah = hitam pekat, y atas = transparan
            float alpha = 1f - t;
            alpha = Mathf.Pow(alpha, 1.6f);

            for (int x = 0; x < Size; x++)
            {
                tex.SetPixel(x, y, new Color(0f, 0f, 0f, alpha));
            }
        }

        tex.Apply();
        SavePNG(tex, $"{FolderPath}/grad_bottom.png");
    }

    private static void CreateSideGradient()
    {
        Texture2D tex = new Texture2D(Size, Size, TextureFormat.RGBA32, false);

        for (int x = 0; x < Size; x++)
        {
            float t = (float)x / (Size - 1);

            // kiri = hitam pekat, kanan = transparan
            float alpha = 1f - t;
            alpha = Mathf.Pow(alpha, 1.7f);

            for (int y = 0; y < Size; y++)
            {
                tex.SetPixel(x, y, new Color(0f, 0f, 0f, alpha));
            }
        }

        tex.Apply();
        SavePNG(tex, $"{FolderPath}/grad_side.png");
    }

    private static void CreateVignette()
    {
        Texture2D tex = new Texture2D(Size, Size, TextureFormat.RGBA32, false);

        Vector2 center = new Vector2(Size / 2f, Size / 2f);
        float maxDistance = Vector2.Distance(Vector2.zero, center);

        for (int y = 0; y < Size; y++)
        {
            for (int x = 0; x < Size; x++)
            {
                float distance = Vector2.Distance(new Vector2(x, y), center);
                float t = distance / maxDistance;

                // tengah transparan, pinggir gelap
                float alpha = Mathf.SmoothStep(0f, 1f, t);
                alpha = Mathf.Pow(alpha, 2.2f);

                tex.SetPixel(x, y, new Color(0f, 0f, 0f, alpha));
            }
        }

        tex.Apply();
        SavePNG(tex, $"{FolderPath}/vignette_soft.png");
    }

    private static void SavePNG(Texture2D tex, string path)
    {
        byte[] pngData = tex.EncodeToPNG();
        File.WriteAllBytes(path, pngData);
    }

    private static void SetAsSprite(string path)
    {
        AssetImporter importer = AssetImporter.GetAtPath(path);

        if (importer is TextureImporter textureImporter)
        {
            textureImporter.textureType = TextureImporterType.Sprite;
            textureImporter.spriteImportMode = SpriteImportMode.Single;
            textureImporter.alphaIsTransparency = true;
            textureImporter.filterMode = FilterMode.Bilinear;
            textureImporter.textureCompression = TextureImporterCompression.Uncompressed;
            textureImporter.SaveAndReimport();
        }
    }
}