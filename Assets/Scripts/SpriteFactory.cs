using UnityEngine;

public static class SpriteFactory
{
    static Sprite _white;
    static Material _unlitMaterial;

    public static Sprite White
    {
        get
        {
            if (_white != null) return _white;

            var tex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            tex.SetPixel(0, 0, Color.white);
            tex.Apply();
            tex.filterMode = FilterMode.Point;
            _white = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
            return _white;
        }
    }

    public static void SetupRenderer(SpriteRenderer renderer)
    {
        if (renderer == null) return;

        if (_unlitMaterial == null)
        {
            var shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default")
                         ?? Shader.Find("Sprites/Default");
            _unlitMaterial = new Material(shader);
        }

        renderer.material = _unlitMaterial;
    }

    public static Sprite FromTexture(Texture2D texture, float pixelsPerUnit = 100f)
    {
        return Sprite.Create(
            texture,
            new Rect(0, 0, texture.width, texture.height),
            new Vector2(0.5f, 0.5f),
            pixelsPerUnit);
    }
}
