using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SugarDefense.Data
{
    public enum TowerKind
    {
        BitterMelon,
        Insulin,
        Monitor
    }

    public enum EnemyKind
    {
        WhiteSugar,
        RedFructose,
        YellowSucrose,
        BlueLactose,
        MiniSugar,
        SugarChain,
        DisguisedSugar,
        InsulinResistanceGiant
    }

    public enum ItemKind
    {
        InsulinStorm,
        FiberNet
    }

    public enum RewardKind
    {
        None,
        TowerEnhancement,
        ItemSupply
    }

    public enum TowerEffect
    {
        Damage,
        Mark
    }

    public enum ItemEffect
    {
        GlobalDamage,
        PathSlow
    }

    public sealed class TowerDefinition
    {
        public TowerDefinition(
            TowerKind kind,
            string displayName,
            string description,
            int cost,
            int upgradeCost,
            float damage,
            float fireInterval,
            float range,
            TowerEffect effect,
            Color primaryColor,
            Color accentColor)
        {
            Kind = kind;
            DisplayName = displayName;
            Description = description;
            Cost = cost;
            UpgradeCost = upgradeCost;
            Damage = damage;
            FireInterval = fireInterval;
            Range = range;
            Effect = effect;
            PrimaryColor = primaryColor;
            AccentColor = accentColor;
        }

        public TowerKind Kind { get; }
        public string DisplayName { get; }
        public string Description { get; }
        public int Cost { get; }
        public int UpgradeCost { get; }
        public float Damage { get; }
        public float FireInterval { get; }
        public float Range { get; }
        public TowerEffect Effect { get; }
        public Color PrimaryColor { get; }
        public Color AccentColor { get; }

        public float DamageAtLevel(int level, bool enhanced)
        {
            float levelMultiplier = 1f + (Mathf.Max(1, level) - 1) * 0.35f;
            float rewardMultiplier = enhanced ? 1.2f : 1f;
            return Damage * levelMultiplier * rewardMultiplier;
        }

        public int SellValueAtLevel(int level)
        {
            int spent = Cost + Mathf.Max(0, level - 1) * UpgradeCost;
            return Mathf.RoundToInt(spent * 0.6f);
        }
    }

    public sealed class EnemyDefinition
    {
        public EnemyDefinition(
            EnemyKind kind,
            string displayName,
            float health,
            float speed,
            int coinReward,
            int leakDamage,
            Color bodyColor,
            Color outlineColor,
            float visualScale = 1f,
            EnemyKind? splitEnemyKind = null,
            int splitCount = 0,
            int shieldLayers = 0,
            float shieldHealth = 0f,
            float shieldedDamageMultiplier = 1f)
        {
            Kind = kind;
            DisplayName = displayName;
            Health = health;
            Speed = speed;
            CoinReward = coinReward;
            LeakDamage = leakDamage;
            BodyColor = bodyColor;
            OutlineColor = outlineColor;
            VisualScale = visualScale;
            SplitEnemyKind = splitEnemyKind;
            SplitCount = splitCount;
            ShieldLayers = shieldLayers;
            ShieldHealth = shieldHealth;
            ShieldedDamageMultiplier = shieldedDamageMultiplier;
        }

        public EnemyKind Kind { get; }
        public string DisplayName { get; }
        public float Health { get; }
        public float Speed { get; }
        public int CoinReward { get; }
        public int LeakDamage { get; }
        public Color BodyColor { get; }
        public Color OutlineColor { get; }
        public float VisualScale { get; }
        public EnemyKind? SplitEnemyKind { get; }
        public int SplitCount { get; }
        public int ShieldLayers { get; }
        public float ShieldHealth { get; }
        public float ShieldedDamageMultiplier { get; }
    }

    public sealed class WaveDefinition
    {
        public WaveDefinition(int number, EnemyKind enemyKind, int count, float spawnInterval, float nextWaveDelay, int routeIndex = -1)
        {
            Number = number;
            EnemyKind = enemyKind;
            Count = count;
            SpawnInterval = spawnInterval;
            NextWaveDelay = nextWaveDelay;
            RouteIndex = routeIndex;
        }

        public int Number { get; }
        public EnemyKind EnemyKind { get; }
        public int Count { get; }
        public float SpawnInterval { get; }
        public float NextWaveDelay { get; }
        public int RouteIndex { get; }
    }

    public sealed class ItemDefinition
    {
        public ItemDefinition(
            ItemKind kind,
            string displayName,
            string description,
            ItemEffect effect,
            int startingStock,
            float power,
            float duration,
            Color primaryColor)
        {
            Kind = kind;
            DisplayName = displayName;
            Description = description;
            Effect = effect;
            StartingStock = startingStock;
            Power = power;
            Duration = duration;
            PrimaryColor = primaryColor;
        }

        public ItemKind Kind { get; }
        public string DisplayName { get; }
        public string Description { get; }
        public ItemEffect Effect { get; }
        public int StartingStock { get; }
        public float Power { get; }
        public float Duration { get; }
        public Color PrimaryColor { get; }
    }

    public sealed class QuizQuestion
    {
        public QuizQuestion(string prompt, string[] options, int correctIndex, string explanation)
        {
            if (options == null || options.Length != 3)
            {
                throw new ArgumentException("Level one quiz questions use exactly three options.", nameof(options));
            }

            Prompt = prompt;
            Options = options;
            CorrectIndex = correctIndex;
            Explanation = explanation;
        }

        public string Prompt { get; }
        public string[] Options { get; }
        public int CorrectIndex { get; }
        public string Explanation { get; }
    }

    internal static class RoutePathSampler
    {
        public static List<Vector2> Sample(IReadOnlyList<Vector2> controlPoints, float maxSegmentLength)
        {
            if (controlPoints == null || controlPoints.Count == 0)
            {
                throw new ArgumentException("A route needs at least one point.", nameof(controlPoints));
            }

            if (controlPoints.Count == 1)
            {
                return new List<Vector2> { controlPoints[0] };
            }

            float spacing = Mathf.Max(0.05f, maxSegmentLength);
            List<Vector2> sampled = new List<Vector2> { controlPoints[0] };
            for (int i = 0; i < controlPoints.Count - 1; i++)
            {
                Vector2 p0 = controlPoints[Mathf.Max(0, i - 1)];
                Vector2 p1 = controlPoints[i];
                Vector2 p2 = controlPoints[i + 1];
                Vector2 p3 = controlPoints[Mathf.Min(controlPoints.Count - 1, i + 2)];
                int steps = Mathf.Max(1, Mathf.CeilToInt(Vector2.Distance(p1, p2) / spacing));

                for (int step = 1; step <= steps; step++)
                {
                    Vector2 point = CatmullRom(p0, p1, p2, p3, step / (float)steps);
                    if (Vector2.Distance(sampled[sampled.Count - 1], point) > 0.001f)
                    {
                        sampled.Add(point);
                    }
                }
            }

            return sampled;
        }

        private static Vector2 CatmullRom(Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, float t)
        {
            float t2 = t * t;
            float t3 = t2 * t;
            return 0.5f * (
                2f * p1 +
                (-p0 + p2) * t +
                (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2 +
                (-p0 + 3f * p1 - 3f * p2 + p3) * t3);
        }
    }

    public sealed class LevelDefinition
    {
        private const float RouteSampleSpacing = 0.28f;

        public LevelDefinition(
            string displayName,
            string subtitle,
            int startingLives,
            int startingCoins,
            IReadOnlyList<Vector2> pathPoints,
            IReadOnlyList<Vector2> towerSlots,
            IReadOnlyList<TowerDefinition> towers,
            IReadOnlyList<EnemyDefinition> enemies,
            IReadOnlyList<ItemDefinition> items,
            IReadOnlyList<WaveDefinition> waves,
            IReadOnlyList<QuizQuestion> quizQuestions)
            : this(
                1,
                displayName,
                subtitle,
                startingLives,
                startingCoins,
                new[] { pathPoints },
                towerSlots,
                towers,
                enemies,
                items,
                waves,
                quizQuestions)
        {
        }

        public LevelDefinition(
            int number,
            string displayName,
            string subtitle,
            int startingLives,
            int startingCoins,
            IReadOnlyList<IReadOnlyList<Vector2>> pathRoutes,
            IReadOnlyList<Vector2> towerSlots,
            IReadOnlyList<TowerDefinition> towers,
            IReadOnlyList<EnemyDefinition> enemies,
            IReadOnlyList<ItemDefinition> items,
            IReadOnlyList<WaveDefinition> waves,
            IReadOnlyList<QuizQuestion> quizQuestions)
        {
            if (pathRoutes == null || pathRoutes.Count == 0)
            {
                throw new ArgumentException("A level needs at least one enemy route.", nameof(pathRoutes));
            }

            Number = number;
            DisplayName = displayName;
            Subtitle = subtitle;
            StartingLives = startingLives;
            StartingCoins = startingCoins;
            PathRoutes = pathRoutes.Select(route => RoutePathSampler.Sample(route, RouteSampleSpacing)).ToList();
            PathPoints = PathRoutes[0].ToList();
            TowerSlots = towerSlots.ToList();
            Towers = towers.ToList();
            Enemies = enemies.ToList();
            Items = items.ToList();
            Waves = waves.ToList();
            QuizQuestions = quizQuestions.ToList();
        }

        public int Number { get; }
        public string DisplayName { get; }
        public string Subtitle { get; }
        public int StartingLives { get; }
        public int StartingCoins { get; }
        public List<Vector2> PathPoints { get; }
        public List<List<Vector2>> PathRoutes { get; }
        public List<Vector2> TowerSlots { get; }
        public List<TowerDefinition> Towers { get; }
        public List<EnemyDefinition> Enemies { get; }
        public List<ItemDefinition> Items { get; }
        public List<WaveDefinition> Waves { get; }
        public List<QuizQuestion> QuizQuestions { get; }

        public TowerDefinition GetTower(TowerKind kind)
        {
            return Towers.First(tower => tower.Kind == kind);
        }

        public EnemyDefinition GetEnemy(EnemyKind kind)
        {
            return Enemies.First(enemy => enemy.Kind == kind);
        }

        public ItemDefinition GetItem(ItemKind kind)
        {
            return Items.First(item => item.Kind == kind);
        }
    }
}
