using System.Collections.Generic;
using SugarDefense.Audio;
using SugarDefense.Data;
using UnityEngine;

namespace SugarDefense.Combat
{
    public sealed class TowerController : MonoBehaviour
    {
        private TowerDefinition definition;
        private IReadOnlyList<EnemyController> enemies;
        private Transform head;
        private SpriteRenderer headRenderer;
        private Sprite[] attackFrames = new Sprite[0];
        private bool usesGeneratedTowerSprite;
        private bool usesSplitHeadSprite;
        private bool rotateHead;
        private float cooldown;
        private float attackFrameTimer;
        private int attackFrameIndex;
        private bool attackAnimating;

        private const float AttackFrameDuration = 0.12f;

        public TowerDefinition Definition => definition;
        public int Level { get; private set; } = 1;
        public bool Enhanced { get; private set; }

        public void Initialize(TowerDefinition towerDefinition, IReadOnlyList<EnemyController> activeEnemies, bool enhanced)
        {
            definition = towerDefinition;
            enemies = activeEnemies;
            Enhanced = enhanced;
            BuildVisuals();
        }

        private void Update()
        {
            if (definition == null)
            {
                return;
            }

            cooldown -= Time.deltaTime;
            UpdateAttackAnimation();
            EnemyController target = FindTarget();
            if (target == null)
            {
                return;
            }

            Vector2 direction = target.transform.position - transform.position;
            AimHead(direction);

            if (cooldown <= 0f)
            {
                FireAt(target);
                cooldown = Mathf.Max(0.1f, definition.FireInterval * (1f - (Level - 1) * 0.08f));
            }
        }

        public bool CanUpgrade()
        {
            return Level < 3;
        }

        public void Upgrade()
        {
            if (!CanUpgrade())
            {
                return;
            }

            Level++;
            transform.localScale = Vector3.one * (1f + Level * 0.08f);
        }

        private EnemyController FindTarget()
        {
            EnemyController best = null;
            float bestDistance = float.MaxValue;
            foreach (EnemyController enemy in enemies)
            {
                if (enemy == null)
                {
                    continue;
                }

                float distance = Vector2.Distance(transform.position, enemy.transform.position);
                if (distance <= definition.Range && distance < bestDistance)
                {
                    best = enemy;
                    bestDistance = distance;
                }
            }

            return best;
        }

        private void FireAt(EnemyController target)
        {
            PlayAttackAnimation();
            SugarDefenseAudio.PlayTowerFire(definition.Kind);

            GameObject projectileObject = new GameObject($"{definition.DisplayName}Projectile");
            projectileObject.transform.position = transform.position;
            ProjectileController projectile = projectileObject.AddComponent<ProjectileController>();
            bool marks = definition.Effect == TowerEffect.Mark;
            projectile.Initialize(target, definition.DamageAtLevel(Level, Enhanced), marks, definition.AccentColor);
        }

        private void BuildVisuals()
        {
            Sprite[] headOnlyFrames = GeneratedArtCatalog.TowerHeadAttackFrames(definition.Kind);
            Sprite generatedSprite = GeneratedArtCatalog.Tower(definition.Kind);

            attackFrames = headOnlyFrames.Length > 0
                ? headOnlyFrames
                : GeneratedArtCatalog.TowerAttackFrames(definition.Kind);
            Sprite displaySprite = attackFrames.Length > 0 ? attackFrames[0] : generatedSprite;
            usesSplitHeadSprite = headOnlyFrames.Length > 0;
            usesGeneratedTowerSprite = !usesSplitHeadSprite && displaySprite != null;
            bool usesGeneratedSprite = usesGeneratedTowerSprite;
            rotateHead = true;

            GameObject shadow = new GameObject("Shadow");
            shadow.transform.SetParent(transform, false);
            shadow.transform.localPosition = usesSplitHeadSprite
                ? new Vector3(0.03f, -0.18f, 0.04f)
                : usesGeneratedSprite ? new Vector3(0.04f, -0.18f, 0.04f) : new Vector3(0.06f, -0.08f, 0.04f);
            shadow.transform.localScale = usesSplitHeadSprite
                ? new Vector3(0.86f, 0.38f, 1f)
                : usesGeneratedSprite ? new Vector3(0.74f, 0.34f, 1f) : new Vector3(0.88f, 0.52f, 1f);
            SpriteRenderer shadowRenderer = shadow.AddComponent<SpriteRenderer>();
            shadowRenderer.sprite = RuntimeSpriteFactory.Circle;
            shadowRenderer.color = usesGeneratedSprite || usesSplitHeadSprite
                ? new Color(0.05f, 0.2f, 0.18f, 0.10f)
                : new Color(0.05f, 0.2f, 0.18f, 0.16f);
            shadowRenderer.sortingOrder = 2;

            if (usesSplitHeadSprite)
            {
                BuildFixedBaseVisuals();
            }
            else if (!usesGeneratedSprite)
            {
                GameObject baseObject = new GameObject("Base");
                baseObject.transform.SetParent(transform, false);
                baseObject.transform.localScale = new Vector3(0.96f, 0.96f, 1f);
                SpriteRenderer baseRenderer = baseObject.AddComponent<SpriteRenderer>();
                baseRenderer.sprite = RuntimeSpriteFactory.Circle;
                baseRenderer.color = new Color(1f, 1f, 1f, 0.92f);
                baseRenderer.sortingOrder = 3;

                GameObject ringObject = new GameObject("Ring");
                ringObject.transform.SetParent(transform, false);
                ringObject.transform.localScale = new Vector3(0.86f, 0.86f, 1f);
                SpriteRenderer ringRenderer = ringObject.AddComponent<SpriteRenderer>();
                ringRenderer.sprite = RuntimeSpriteFactory.Ring;
                ringRenderer.color = definition.PrimaryColor;
                ringRenderer.sortingOrder = 4;
            }

            head = new GameObject("Head").transform;
            head.SetParent(transform, false);
            head.localPosition = usesSplitHeadSprite
                ? TowerVisualAnchor.HeadPivotForTower(definition.Kind)
                : usesGeneratedSprite ? TowerVisualAnchor.ForTower(definition.Kind) : Vector3.zero;

            headRenderer = head.gameObject.AddComponent<SpriteRenderer>();
            headRenderer.sprite = usesSplitHeadSprite || usesGeneratedSprite
                ? displaySprite
                : definition.Kind == TowerKind.Insulin ? RuntimeSpriteFactory.Capsule : RuntimeSpriteFactory.RoundedDiamond;
            headRenderer.color = usesSplitHeadSprite || usesGeneratedSprite ? Color.white : definition.AccentColor;
            headRenderer.sortingOrder = 7;
            head.localScale = usesSplitHeadSprite
                ? Vector3.one * TowerVisualAnchor.HeadScaleForTower(definition.Kind)
                : usesGeneratedSprite
                ? Vector3.one * TowerVisualAnchor.ScaleForTower(definition.Kind)
                : definition.Kind == TowerKind.Insulin ? new Vector3(0.62f, 0.24f, 1f) : new Vector3(0.38f, 0.38f, 1f);

            if (Enhanced || (!usesGeneratedSprite && !usesSplitHeadSprite))
            {
                GameObject badge = new GameObject("Badge");
                badge.transform.SetParent(transform, false);
                badge.transform.localPosition = new Vector3(0.31f, 0.31f, -0.03f);
                badge.transform.localScale = new Vector3(0.16f, 0.16f, 1f);
                SpriteRenderer badgeRenderer = badge.AddComponent<SpriteRenderer>();
                badgeRenderer.sprite = RuntimeSpriteFactory.Circle;
                badgeRenderer.color = Enhanced ? new Color(1f, 0.9f, 0.25f) : new Color(1f, 1f, 1f, 0.45f);
                badgeRenderer.sortingOrder = 9;
            }
        }

        private void BuildFixedBaseVisuals()
        {
            GameObject basePlate = new GameObject("BasePlate");
            basePlate.transform.SetParent(transform, false);
            basePlate.transform.localScale = new Vector3(0.86f, 0.86f, 1f);
            SpriteRenderer baseRenderer = basePlate.AddComponent<SpriteRenderer>();
            baseRenderer.sprite = RuntimeSpriteFactory.Circle;
            baseRenderer.color = new Color(0.98f, 0.94f, 0.78f, 0.88f);
            baseRenderer.sortingOrder = 3;

            GameObject baseTrim = new GameObject("BaseTrim");
            baseTrim.transform.SetParent(transform, false);
            baseTrim.transform.localScale = new Vector3(0.72f, 0.72f, 1f);
            SpriteRenderer trimRenderer = baseTrim.AddComponent<SpriteRenderer>();
            trimRenderer.sprite = RuntimeSpriteFactory.Ring;
            trimRenderer.color = new Color(definition.PrimaryColor.r, definition.PrimaryColor.g, definition.PrimaryColor.b, 0.78f);
            trimRenderer.sortingOrder = 4;

            GameObject baseSocket = new GameObject("BaseSocket");
            baseSocket.transform.SetParent(transform, false);
            baseSocket.transform.localScale = new Vector3(0.34f, 0.34f, 1f);
            SpriteRenderer socketRenderer = baseSocket.AddComponent<SpriteRenderer>();
            socketRenderer.sprite = RuntimeSpriteFactory.Circle;
            socketRenderer.color = new Color(0.17f, 0.52f, 0.46f, 0.42f);
            socketRenderer.sortingOrder = 5;
        }

        private void PlayAttackAnimation()
        {
            if (attackFrames.Length == 0 || headRenderer == null)
            {
                return;
            }

            attackAnimating = true;
            attackFrameIndex = attackFrames.Length > 1 ? 1 : 0;
            attackFrameTimer = 0f;
            headRenderer.sprite = attackFrames[attackFrameIndex];
        }

        private void UpdateAttackAnimation()
        {
            if (!attackAnimating || attackFrames.Length == 0 || headRenderer == null)
            {
                return;
            }

            attackFrameTimer += Time.deltaTime;
            while (attackFrameTimer >= AttackFrameDuration)
            {
                attackFrameTimer -= AttackFrameDuration;
                attackFrameIndex++;
                if (attackFrameIndex >= attackFrames.Length)
                {
                    attackAnimating = false;
                    attackFrameIndex = 0;
                    headRenderer.sprite = attackFrames[0];
                    return;
                }

                headRenderer.sprite = attackFrames[attackFrameIndex];
            }
        }

        private void AimHead(Vector2 direction)
        {
            if (direction.sqrMagnitude <= 0.001f || head == null || !rotateHead)
            {
                return;
            }

            float targetAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            if (usesSplitHeadSprite)
            {
                bool targetIsLeft = targetAngle > 90f || targetAngle < -90f;
                float uprightAngle = targetIsLeft
                    ? Mathf.DeltaAngle(0f, targetAngle - 180f)
                    : Mathf.DeltaAngle(0f, targetAngle);

                if (headRenderer != null)
                {
                    headRenderer.flipX = targetIsLeft;
                }

                head.localRotation = Quaternion.Euler(0f, 0f, uprightAngle);
                return;
            }

            if (headRenderer != null)
            {
                headRenderer.flipX = false;
            }

            if (usesGeneratedTowerSprite)
            {
                targetAngle -= TowerVisualAnchor.MuzzleRestAngleForTower(definition.Kind);
            }

            head.localRotation = Quaternion.Euler(0f, 0f, targetAngle);
        }
    }
}
