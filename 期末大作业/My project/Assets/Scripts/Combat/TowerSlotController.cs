using System;
using SugarDefense.Data;
using UnityEngine;

namespace SugarDefense.Combat
{
    public sealed class TowerSlotController : MonoBehaviour
    {
        public const float InteractionRadius = 0.78f;

        private SpriteRenderer ring;
        private SpriteRenderer fill;
        private bool placementPreviewActive;

        public event Action<TowerSlotController> Clicked;
        public event Action<TowerSlotController> PointerEntered;
        public event Action<TowerSlotController> PointerExited;

        public TowerController Tower { get; private set; }
        public int SlotIndex { get; private set; }

        public void Initialize(int slotIndex)
        {
            SlotIndex = slotIndex;
            BuildVisuals();
            CircleCollider2D collider2D = gameObject.AddComponent<CircleCollider2D>();
            collider2D.radius = InteractionRadius;
        }

        public bool HasTower => Tower != null;

        public void PlaceTower(TowerController tower)
        {
            Tower = tower;
            Tower.transform.SetParent(transform, false);
            Tower.transform.localPosition = new Vector3(0f, 0f, -0.1f);
            ApplyVisualState();
        }

        public TowerController RemoveTower()
        {
            TowerController removed = Tower;
            Tower = null;
            ApplyVisualState();
            return removed;
        }

        public void SetPlacementPreview(bool active)
        {
            if (placementPreviewActive == active)
            {
                return;
            }

            placementPreviewActive = active;
            ApplyVisualState();
        }

        private void OnMouseDown()
        {
            Clicked?.Invoke(this);
        }

        private void OnMouseEnter()
        {
            SetPlacementPreview(true);
            PointerEntered?.Invoke(this);
        }

        private void OnMouseExit()
        {
            SetPlacementPreview(false);
            PointerExited?.Invoke(this);
        }

        private void BuildVisuals()
        {
            GameObject shadowObject = new GameObject("SlotShadow");
            shadowObject.transform.SetParent(transform, false);
            shadowObject.transform.localPosition = new Vector3(0.05f, -0.07f, 0.04f);
            shadowObject.transform.localScale = new Vector3(0.72f, 0.42f, 1f);
            SpriteRenderer shadow = shadowObject.AddComponent<SpriteRenderer>();
            shadow.sprite = RuntimeSpriteFactory.Circle;
            shadow.color = new Color(0.05f, 0.2f, 0.18f, 0.03f);
            shadow.sortingOrder = 1;

            GameObject ringObject = new GameObject("SlotRing");
            ringObject.transform.SetParent(transform, false);
            ringObject.transform.localScale = new Vector3(0.58f, 0.58f, 1f);
            ring = ringObject.AddComponent<SpriteRenderer>();
            ring.sprite = RuntimeSpriteFactory.Ring;
            ring.color = new Color(0.46f, 0.92f, 0.78f, 0.18f);
            ring.sortingOrder = 2;

            GameObject fillObject = new GameObject("SlotFill");
            fillObject.transform.SetParent(transform, false);
            fillObject.transform.localPosition = new Vector3(0f, 0f, -0.01f);
            fillObject.transform.localScale = new Vector3(0.28f, 0.28f, 1f);
            fill = fillObject.AddComponent<SpriteRenderer>();
            fill.sprite = RuntimeSpriteFactory.Circle;
            fill.color = new Color(1f, 1f, 1f, 0.06f);
            fill.sortingOrder = 1;
        }

        private void ApplyVisualState()
        {
            transform.localScale = placementPreviewActive ? Vector3.one * 1.08f : Vector3.one;
            if (HasTower)
            {
                fill.color = new Color(1f, 1f, 1f, 0f);
                ring.color = placementPreviewActive
                    ? new Color(0.18f, 0.52f, 0.48f, 0.22f)
                    : new Color(0.18f, 0.52f, 0.48f, 0.08f);
                return;
            }

            fill.color = placementPreviewActive
                ? new Color(1f, 1f, 1f, 0.18f)
                : new Color(1f, 1f, 1f, 0.06f);
            ring.color = placementPreviewActive
                ? new Color(0.46f, 0.92f, 0.78f, 0.48f)
                : new Color(0.46f, 0.92f, 0.78f, 0.18f);
        }
    }
}
