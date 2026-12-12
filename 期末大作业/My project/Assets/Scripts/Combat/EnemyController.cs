using System;
using System.Collections.Generic;
using SugarDefense.Data;
using UnityEngine;

namespace SugarDefense.Combat
{
    public sealed class EnemyController : MonoBehaviour
    {
        private readonly List<Vector2> path = new List<Vector2>();
        private EnemyDefinition definition;
        private SpriteRenderer body;
        private SpriteRenderer outline;
        private Transform healthFill;
        private Color baseBodyColor = Color.white;
        private int pathIndex;
        private float health;
        private float slowMultiplier = 1f;
        private float slowTimer;
        private float markTimer;
        private int shieldLayersRemaining;
        private float shieldHealthRemaining;

        public event Action<EnemyController> Died;
        public event Action<EnemyController> Leaked;

        public EnemyDefinition Definition => definition;
        public float Health => health;
        public float MaxHealth => definition.Health;
        public int CoinReward => definition.CoinReward;
        public int LeakDamage => definition.LeakDamage;
        public bool IsMarked => markTimer > 0f;
        public IReadOnlyList<Vector2> Route => path;
        public int CurrentPathIndex => pathIndex;
        public Vector2 CurrentPosition => transform.position;

        public void Initialize(EnemyDefinition enemyDefinition, IReadOnlyList<Vector2> pathPoints, int startPathIndex = 1, Vector2? startPosition = null)
        {
            definition = enemyDefinition;
            path.Clear();
            path.AddRange(pathPoints);
            pathIndex = Mathf.Clamp(startPathIndex, 1, Mathf.Max(1, path.Count));
            health = definition.Health;
            shieldLayersRemaining = definition.ShieldLayers;
            shieldHealthRemaining = definition.ShieldHealth;
            transform.position = startPosition ?? path[0];
            BuildVisuals();
            UpdateHealthBar();
        }

        private void Update()
        {
            if (definition == null || path.Count == 0)
            {
                return;
            }

            if (slowTimer > 0f)
            {
                slowTimer -= Time.deltaTime;
                if (slowTimer <= 0f)
                {
                    slowMultiplier = 1f;
                }
            }

            if (markTimer > 0f)
            {
                markTimer -= Time.deltaTime;
                body.color = markTimer > 0f ? Color.Lerp(baseBodyColor, Color.cyan, 0.28f) : baseBodyColor;
            }

            MoveAlongPath();
        }

        public void TakeDamage(float amount)
        {
            float damage = IsMarked ? amount * 1.2f : amount;
            if (shieldLayersRemaining > 0)
            {
                shieldHealthRemaining -= damage;
                damage *= Mathf.Clamp(definition.ShieldedDamageMultiplier, 0.1f, 1f);
                if (shieldHealthRemaining <= 0f)
                {
                    shieldLayersRemaining--;
                    shieldHealthRemaining = definition.ShieldHealth;
                }
            }

            health -= damage;
            UpdateHealthBar();
            if (health <= 0f)
            {
                Died?.Invoke(this);
                Destroy(gameObject);
            }
        }

        public void ApplySlow(float multiplier, float duration)
        {
            slowMultiplier = Mathf.Clamp(multiplier, 0.15f, 1f);
            slowTimer = Mathf.Max(slowTimer, duration);
        }

        public void ApplyMark(float duration)
        {
            markTimer = Mathf.Max(markTimer, duration);
        }

        private void MoveAlongPath()
        {
            if (pathIndex >= path.Count)
            {
                Leaked?.Invoke(this);
                Destroy(gameObject);
                return;
            }

            Vector2 previousPosition = transform.position;
            float step = definition.Speed * slowMultiplier * Time.deltaTime;
            bool reachedEnd = EnemyPathStepper.Advance(path, previousPosition, pathIndex, step, out Vector2 nextPosition, out int nextPathIndex);
            transform.position = nextPosition;
            pathIndex = nextPathIndex;

            Vector2 direction = nextPosition - previousPosition;
            if (direction.sqrMagnitude <= 0.001f && pathIndex < path.Count)
            {
                direction = path[pathIndex] - nextPosition;
            }

            if (direction.sqrMagnitude > 0.001f)
            {
                transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);
            }

            if (reachedEnd)
            {
                Leaked?.Invoke(this);
                Destroy(gameObject);
            }
        }

        private void BuildVisuals()
        {
            Sprite generatedSprite = GeneratedArtCatalog.Enemy(definition.Kind);
            bool usesGeneratedSprite = generatedSprite != null;
            float visualScale = Mathf.Max(0.35f, definition.VisualScale);
            outline = CreateSprite("Glow", (usesGeneratedSprite ? 0.98f : 0.62f) * visualScale, new Color(definition.OutlineColor.r, definition.OutlineColor.g, definition.OutlineColor.b, 0.38f), -0.01f);

            GameObject bodyObject = new GameObject("Body");
            bodyObject.transform.SetParent(transform, false);
            bodyObject.transform.localPosition = new Vector3(0f, 0f, -0.03f);
            float bodyScale = (usesGeneratedSprite ? 1.24f : 0.38f) * visualScale;
            bodyObject.transform.localScale = new Vector3(bodyScale, bodyScale, 1f);
            body = bodyObject.AddComponent<SpriteRenderer>();
            body.sprite = usesGeneratedSprite ? generatedSprite : RuntimeSpriteFactory.RoundedDiamond;
            body.color = usesGeneratedSprite ? Color.white : definition.BodyColor;
            body.sortingOrder = 9;
            baseBodyColor = body.color;

            GameObject glint = new GameObject("Glint");
            glint.transform.SetParent(transform, false);
            glint.transform.localPosition = usesGeneratedSprite ? new Vector3(-0.16f, 0.18f, -0.03f) : new Vector3(-0.08f * visualScale, 0.1f * visualScale, -0.03f);
            SpriteRenderer glintRenderer = glint.AddComponent<SpriteRenderer>();
            glintRenderer.sprite = RuntimeSpriteFactory.Circle;
            glintRenderer.color = usesGeneratedSprite ? new Color(1f, 1f, 1f, 0.22f) : new Color(1f, 1f, 1f, 0.72f);
            glintRenderer.sortingOrder = 10;
            glint.transform.localScale = new Vector3(0.18f * visualScale, 0.12f * visualScale, 1f);

            GameObject bar = new GameObject("HealthBar");
            bar.transform.SetParent(transform, false);
            bar.transform.localPosition = usesGeneratedSprite ? new Vector3(0f, 0.78f * visualScale, -0.04f) : new Vector3(0f, 0.58f * visualScale, -0.04f);
            SpriteRenderer barBg = bar.AddComponent<SpriteRenderer>();
            barBg.sprite = RuntimeSpriteFactory.Square;
            barBg.color = new Color(0.14f, 0.25f, 0.24f, 0.65f);
            barBg.sortingOrder = 11;
            bar.transform.localScale = usesGeneratedSprite ? new Vector3(0.82f * visualScale, 0.09f, 1f) : new Vector3(0.62f * visualScale, 0.08f, 1f);

            GameObject fill = new GameObject("Fill");
            fill.transform.SetParent(bar.transform, false);
            fill.transform.localPosition = new Vector3(-0.5f, 0f, -0.01f);
            SpriteRenderer fillRenderer = fill.AddComponent<SpriteRenderer>();
            fillRenderer.sprite = RuntimeSpriteFactory.Square;
            fillRenderer.color = new Color(0.52f, 0.9f, 0.45f);
            fillRenderer.drawMode = SpriteDrawMode.Simple;
            fillRenderer.sortingOrder = 12;
            healthFill = fill.transform;
        }

        private SpriteRenderer CreateSprite(string objectName, float scale, Color color, float zOffset)
        {
            GameObject visual = new GameObject(objectName);
            visual.transform.SetParent(transform, false);
            visual.transform.localPosition = new Vector3(0f, 0f, zOffset);
            visual.transform.localScale = new Vector3(scale, scale, 1f);
            SpriteRenderer renderer = visual.AddComponent<SpriteRenderer>();
            renderer.sprite = RuntimeSpriteFactory.RoundedDiamond;
            renderer.color = color;
            renderer.sortingOrder = 8;
            return renderer;
        }

        private void UpdateHealthBar()
        {
            if (healthFill == null)
            {
                return;
            }

            float ratio = Mathf.Clamp01(health / definition.Health);
            healthFill.localScale = new Vector3(ratio, 1f, 1f);
            healthFill.localPosition = new Vector3(-0.5f + ratio * 0.5f, 0f, -0.01f);
        }
    }
}
