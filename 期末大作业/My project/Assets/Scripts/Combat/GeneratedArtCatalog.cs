using System.Collections.Generic;
using SugarDefense.Data;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;

namespace SugarDefense.Combat
{
    public static class GeneratedArtCatalog
    {
        public const string LevelOneMapPath = "SugarDefense/Maps/level1-base";
        public const string LevelTwoMapPath = "SugarDefense/Maps/level2-base";
        public const string LevelThreeMapPath = "SugarDefense/Maps/level3-base";
        public const string BitterMelonTowerPath = "SugarDefense/Sprites/tower-bittermelon";
        public const string InsulinTowerPath = "SugarDefense/Sprites/tower-insulin";
        public const string MonitorTowerPath = "SugarDefense/Sprites/tower-monitor";
        public const string BitterMelonTowerAttackPrefix = "SugarDefense/Sprites/tower-bittermelon-attack-";
        public const string InsulinTowerAttackPrefix = "SugarDefense/Sprites/tower-insulin-attack-";
        public const string MonitorTowerAttackPrefix = "SugarDefense/Sprites/tower-monitor-attack-";
        public const string BitterMelonTowerHeadAttackPrefix = "SugarDefense/Sprites/tower-bittermelon-head-attack-";
        public const string InsulinTowerHeadAttackPrefix = "SugarDefense/Sprites/tower-insulin-head-attack-";
        public const string MonitorTowerHeadAttackPrefix = "SugarDefense/Sprites/tower-monitor-head-attack-";
        public const string WhiteSugarEnemyPath = "SugarDefense/Sprites/enemy-white-sugar";
        public const string RedFructoseEnemyPath = "SugarDefense/Sprites/enemy-red-fructose";
        public const string YellowSucroseEnemyPath = "SugarDefense/Sprites/enemy-yellow-sucrose";
        public const string BlueLactoseEnemyPath = "SugarDefense/Sprites/enemy-blue-lactose";
        public const string MiniSugarEnemyPath = "SugarDefense/Sprites/enemy-mini-sugar";
        public const string SugarChainEnemyPath = "SugarDefense/Sprites/enemy-sugar-chain";
        public const string DisguisedSugarEnemyPath = "SugarDefense/Sprites/enemy-disguised-sugar";
        public const string InsulinResistanceGiantEnemyPath = "SugarDefense/Sprites/enemy-insulin-resistance-giant";
        public const string InsulinStormItemPath = "SugarDefense/Sprites/item-insulin-storm";
        public const string FiberNetItemPath = "SugarDefense/Sprites/item-fiber-net";

        private static readonly Dictionary<string, Sprite> SpriteCache = new Dictionary<string, Sprite>();

        public static Sprite LevelOneMap => LoadSprite(LevelOneMapPath, 100f);

        public static Sprite LevelMap(int levelNumber)
        {
            Sprite levelSpecific = levelNumber switch
            {
                2 => LoadSprite(LevelTwoMapPath, 100f),
                3 => LoadSprite(LevelThreeMapPath, 100f),
                _ => LevelOneMap
            };
            return levelSpecific != null ? levelSpecific : LevelOneMap;
        }

        public static Sprite Tower(TowerKind kind)
        {
            return kind switch
            {
                TowerKind.BitterMelon => LoadSprite(BitterMelonTowerPath, 128f),
                TowerKind.Insulin => LoadSprite(InsulinTowerPath, 128f),
                TowerKind.Monitor => LoadSprite(MonitorTowerPath, 128f),
                _ => null
            };
        }

        public static Sprite[] TowerAttackFrames(TowerKind kind)
        {
            return kind switch
            {
                TowerKind.BitterMelon => LoadAnimation(BitterMelonTowerAttackPrefix, 4, 627f),
                TowerKind.Insulin => LoadAnimation(InsulinTowerAttackPrefix, 4, 627f),
                TowerKind.Monitor => LoadAnimation(MonitorTowerAttackPrefix, 4, 627f),
                _ => new Sprite[0]
            };
        }

        public static Sprite[] TowerHeadAttackFrames(TowerKind kind)
        {
            return kind switch
            {
                TowerKind.BitterMelon => LoadAnimation(BitterMelonTowerHeadAttackPrefix, 4, 627f),
                TowerKind.Insulin => LoadAnimation(InsulinTowerHeadAttackPrefix, 4, 627f),
                TowerKind.Monitor => LoadAnimation(MonitorTowerHeadAttackPrefix, 4, 627f),
                _ => new Sprite[0]
            };
        }

        public static Sprite Enemy(EnemyKind kind)
        {
            return kind switch
            {
                EnemyKind.WhiteSugar => LoadSprite(WhiteSugarEnemyPath, 128f),
                EnemyKind.RedFructose => LoadSprite(RedFructoseEnemyPath, 384f),
                EnemyKind.YellowSucrose => LoadSprite(YellowSucroseEnemyPath, 384f),
                EnemyKind.BlueLactose => LoadSprite(BlueLactoseEnemyPath, 384f),
                EnemyKind.MiniSugar => LoadSprite(MiniSugarEnemyPath, 384f),
                EnemyKind.SugarChain => LoadSprite(SugarChainEnemyPath, 384f),
                EnemyKind.DisguisedSugar => LoadSprite(DisguisedSugarEnemyPath, 384f),
                EnemyKind.InsulinResistanceGiant => LoadSprite(InsulinResistanceGiantEnemyPath, 384f),
                _ => null
            };
        }

        public static Sprite Item(ItemKind kind)
        {
            return kind switch
            {
                ItemKind.InsulinStorm => LoadSprite(InsulinStormItemPath, 128f),
                ItemKind.FiberNet => LoadSprite(FiberNetItemPath, 128f),
                _ => null
            };
        }

        public static bool HasTexture(string path)
        {
            if (Resources.Load<Texture2D>(path) != null || Resources.Load<Sprite>(path) != null || Resources.LoadAll<Sprite>(path).Length > 0)
            {
                return true;
            }

#if UNITY_EDITOR
            return AssetDatabase.LoadAssetAtPath<Object>(ToResourceAssetPath(path)) != null;
#else
            return false;
#endif
        }

        private static Sprite LoadSprite(string path, float pixelsPerUnit)
        {
            string key = $"{path}:{pixelsPerUnit}";
            if (SpriteCache.TryGetValue(key, out Sprite cached))
            {
                if (cached != null)
                {
                    return cached;
                }

                SpriteCache.Remove(key);
            }

            Texture2D texture = LoadTexture(path);
            if (texture == null)
            {
                return null;
            }

            texture.filterMode = FilterMode.Bilinear;
            Sprite sprite = Sprite.Create(
                texture,
                new Rect(0f, 0f, texture.width, texture.height),
                new Vector2(0.5f, 0.5f),
                pixelsPerUnit);
            SpriteCache[key] = sprite;
            return sprite;
        }

        private static Sprite[] LoadAnimation(string prefix, int frameCount, float pixelsPerUnit)
        {
            List<Sprite> frames = new List<Sprite>(frameCount);
            for (int i = 1; i <= frameCount; i++)
            {
                Sprite frame = LoadSprite($"{prefix}{i}", pixelsPerUnit);
                if (frame == null)
                {
                    return new Sprite[0];
                }

                frames.Add(frame);
            }

            return frames.ToArray();
        }

        private static Texture2D LoadTexture(string path)
        {
            Texture2D texture = Resources.Load<Texture2D>(path);
            if (texture != null)
            {
                return texture;
            }

            Sprite[] sprites = Resources.LoadAll<Sprite>(path);
            if (sprites.Length > 0)
            {
                return sprites[0].texture;
            }

#if UNITY_EDITOR
            Object asset = AssetDatabase.LoadAssetAtPath<Object>(ToResourceAssetPath(path));
            if (asset is Texture2D editorTexture)
            {
                return editorTexture;
            }

            if (asset is Sprite editorSprite)
            {
                return editorSprite.texture;
            }
#endif

            return null;
        }

#if UNITY_EDITOR
        private static string ToResourceAssetPath(string path)
        {
            return $"Assets/Resources/{path}.png";
        }
#endif
    }
}
