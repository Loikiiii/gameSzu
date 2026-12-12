using System.Collections.Generic;
using UnityEngine;

namespace SugarDefense.Combat
{
    public static class EnemyPathStepper
    {
        private const float ArrivalEpsilon = 0.001f;

        public static bool Advance(
            IReadOnlyList<Vector2> path,
            Vector2 currentPosition,
            int currentPathIndex,
            float travelDistance,
            out Vector2 nextPosition,
            out int nextPathIndex)
        {
            nextPosition = currentPosition;
            nextPathIndex = currentPathIndex;
            if (path == null || path.Count == 0)
            {
                nextPathIndex = 0;
                return true;
            }

            int targetIndex = Mathf.Clamp(currentPathIndex, 1, path.Count);
            if (targetIndex >= path.Count)
            {
                nextPathIndex = path.Count;
                return true;
            }

            float remainingDistance = Mathf.Max(0f, travelDistance);
            while (targetIndex < path.Count && remainingDistance > 0f)
            {
                Vector2 target = path[targetIndex];
                float distanceToTarget = Vector2.Distance(nextPosition, target);
                if (distanceToTarget <= ArrivalEpsilon)
                {
                    nextPosition = target;
                    targetIndex++;
                    continue;
                }

                if (remainingDistance < distanceToTarget)
                {
                    nextPosition = Vector2.MoveTowards(nextPosition, target, remainingDistance);
                    remainingDistance = 0f;
                    break;
                }

                nextPosition = target;
                remainingDistance -= distanceToTarget;
                targetIndex++;
            }

            nextPathIndex = targetIndex;
            return targetIndex >= path.Count;
        }
    }
}
