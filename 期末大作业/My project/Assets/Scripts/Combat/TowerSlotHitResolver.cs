using System.Collections.Generic;
using UnityEngine;

namespace SugarDefense.Combat
{
    public static class TowerSlotHitResolver
    {
        public const float ForgivingClickRadius = 0.92f;
        public const float PreviewRadius = ForgivingClickRadius;

        public static bool TryFindNearestSlotIndex(IReadOnlyList<Vector2> slotPositions, Vector2 worldPosition, float maxDistance, out int slotIndex)
        {
            slotIndex = -1;
            if (slotPositions == null || slotPositions.Count == 0 || maxDistance < 0f)
            {
                return false;
            }

            float bestDistanceSquared = maxDistance * maxDistance;
            for (int i = 0; i < slotPositions.Count; i++)
            {
                float distanceSquared = (slotPositions[i] - worldPosition).sqrMagnitude;
                if (distanceSquared <= bestDistanceSquared)
                {
                    bestDistanceSquared = distanceSquared;
                    slotIndex = i;
                }
            }

            return slotIndex >= 0;
        }

        public static bool TryFindNearestSlot(IReadOnlyList<TowerSlotController> slots, Vector2 worldPosition, float maxDistance, out TowerSlotController slot)
        {
            slot = null;
            if (slots == null || slots.Count == 0 || maxDistance < 0f)
            {
                return false;
            }

            float bestDistanceSquared = maxDistance * maxDistance;
            for (int i = 0; i < slots.Count; i++)
            {
                TowerSlotController candidate = slots[i];
                if (candidate == null)
                {
                    continue;
                }

                float distanceSquared = ((Vector2)candidate.transform.position - worldPosition).sqrMagnitude;
                if (distanceSquared <= bestDistanceSquared)
                {
                    bestDistanceSquared = distanceSquared;
                    slot = candidate;
                }
            }

            return slot != null;
        }
    }
}
