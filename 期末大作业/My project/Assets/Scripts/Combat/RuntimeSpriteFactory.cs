using UnityEngine;

namespace SugarDefense.Combat
{
    public static class RuntimeSpriteFactory
    {
        private static Sprite circle;
        private static Sprite square;
        private static Sprite roundedDiamond;
        private static Sprite capsule;
        private static Sprite roundedRect;
        private static Sprite ring;

        public static Sprite Circle => circle ??= CreateCircle();
        public static Sprite Square => square ??= CreateSolidSquare();
        public static Sprite RoundedDiamond => roundedDiamond ??= CreateRoundedDiamond();
        public static Sprite Capsule => capsule ??= CreateCapsule();
        public static Sprite RoundedRect => roundedRect ??= CreateRoundedRect();
        public static Sprite Ring => ring ??= CreateRing();

        private static Sprite CreateSolidSquare()
        {
            Texture2D texture = new Texture2D(8, 8, TextureFormat.RGBA32, false);
            Color[] pixels = new Color[64];
            for (int i = 0; i < pixels.Length; i++)
            {
                pixels[i] = Color.white;
            }

            texture.SetPixels(pixels);
            texture.Apply();
            texture.filterMode = FilterMode.Bilinear;
            return Sprite.Create(texture, new Rect(0, 0, 8, 8), new Vector2(0.5f, 0.5f), 8f);
        }

        private static Sprite CreateCircle()
        {
            const int size = 96;
            Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            Vector2 center = new Vector2(size / 2f, size / 2f);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float distance = Vector2.Distance(new Vector2(x, y), center);
                    float alpha = Mathf.Clamp01((size * 0.47f - distance) / 2.5f);
                    texture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }

            texture.Apply();
            texture.filterMode = FilterMode.Bilinear;
            return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        }

        private static Sprite CreateRoundedDiamond()
        {
            const int size = 96;
            Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            Vector2 center = new Vector2(size / 2f, size / 2f);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    Vector2 p = new Vector2(x, y) - center;
                    float diamondDistance = (Mathf.Abs(p.x) + Mathf.Abs(p.y)) / (size * 0.52f);
                    float cornerRound = Mathf.Clamp01((1.02f - diamondDistance) * 6f);
                    texture.SetPixel(x, y, new Color(1f, 1f, 1f, cornerRound));
                }
            }

            texture.Apply();
            texture.filterMode = FilterMode.Bilinear;
            return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        }

        private static Sprite CreateCapsule()
        {
            const int width = 128;
            const int height = 56;
            Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            float radius = height * 0.42f;
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    float leftDistance = Vector2.Distance(new Vector2(x, y), new Vector2(radius, height / 2f));
                    float rightDistance = Vector2.Distance(new Vector2(x, y), new Vector2(width - radius, height / 2f));
                    bool inMiddle = x >= radius && x <= width - radius && Mathf.Abs(y - height / 2f) <= radius;
                    float distanceAlpha = inMiddle || leftDistance <= radius || rightDistance <= radius ? 1f : 0f;
                    texture.SetPixel(x, y, new Color(1f, 1f, 1f, distanceAlpha));
                }
            }

            texture.Apply();
            texture.filterMode = FilterMode.Bilinear;
            return Sprite.Create(texture, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), height);
        }

        private static Sprite CreateRoundedRect()
        {
            const int width = 96;
            const int height = 96;
            const float radius = 22f;
            Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    float dx = Mathf.Max(Mathf.Abs(x - width / 2f) - width / 2f + radius, 0f);
                    float dy = Mathf.Max(Mathf.Abs(y - height / 2f) - height / 2f + radius, 0f);
                    float distance = Mathf.Sqrt(dx * dx + dy * dy);
                    float alpha = Mathf.Clamp01((radius - distance) / 2.5f);
                    texture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }

            texture.Apply();
            texture.filterMode = FilterMode.Bilinear;
            return Sprite.Create(texture, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), 96f, 0, SpriteMeshType.FullRect, new Vector4(28f, 28f, 28f, 28f));
        }

        private static Sprite CreateRing()
        {
            const int size = 128;
            Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            Vector2 center = new Vector2(size / 2f, size / 2f);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float distance = Vector2.Distance(new Vector2(x, y), center);
                    float outer = Mathf.Clamp01((size * 0.47f - distance) / 2.5f);
                    float inner = Mathf.Clamp01((distance - size * 0.33f) / 2.5f);
                    texture.SetPixel(x, y, new Color(1f, 1f, 1f, outer * inner));
                }
            }

            texture.Apply();
            texture.filterMode = FilterMode.Bilinear;
            return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        }
    }
}
