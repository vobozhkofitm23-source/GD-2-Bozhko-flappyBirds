using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public static class SpriteLoader
{
    const string SpritesFolder = "Assets/Sprites";
    const float PixelsPerUnit = 100f;

    public static Sprite Load(string spriteName)
    {
        var fromEditor = LoadFromEditor(spriteName);
        if (fromEditor != null)
            return fromEditor;

        var fromResources = LoadFromResources(spriteName);
        if (fromResources != null)
            return fromResources;

        return null;
    }

#if UNITY_EDITOR
    static Sprite LoadFromEditor(string spriteName)
    {
        var path = $"{SpritesFolder}/{spriteName}.png";
        if (!System.IO.File.Exists(path))
            return null;

        foreach (var asset in AssetDatabase.LoadAllAssetsAtPath(path))
        {
            if (asset is not Sprite sprite) continue;
            if (sprite.rect.width > 4 && sprite.rect.height > 4)
                return sprite;
        }

        var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        return texture != null ? SpriteFactory.FromTexture(texture, PixelsPerUnit) : null;
    }
#else
    static Sprite LoadFromEditor(string spriteName) => null;
#endif

    static Sprite LoadFromResources(string spriteName)
    {
        foreach (var sprite in Resources.LoadAll<Sprite>($"Sprites/{spriteName}"))
        {
            if (sprite.rect.width > 4 && sprite.rect.height > 4)
                return sprite;
        }

        var texture = Resources.Load<Texture2D>($"Sprites/{spriteName}");
        return texture != null ? SpriteFactory.FromTexture(texture, PixelsPerUnit) : null;
    }
}
