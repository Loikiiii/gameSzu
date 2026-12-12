using System.Collections.Generic;
using UnityEngine;

namespace SugarDefense.Core
{
    public static class TowerPlacementPlanner
    {
        public static int ChooseBestSlotIndex(
            IReadOnlyList<Vector2> towerSlots,
            IReadOnlyList<List<Vector2>> pathRoutes,
            float towerRange,
            IReadOnlyList<bool> occupiedSlots)
        {
            if (towerSlots == null || towerSlots.Count == 0)
            {
                return -1;
            }

            int bestIndex = -1;
            int bestCoveredRoutes = -1;
            int bestCoveredSamples = -1;
            float rangeSquared = Mathf.Max(0f, towerRange) * Mathf.Max(0f, towerRange);

            for (int i = 0; i < towerSlots.Count; i++)
            {
                if (occupiedSlots != null && i < occupiedSlots.Count && occupiedSlots[i])
                {
                    continue;
                }

                int coveredRoutes = 0;
                int coveredSamples = 0;
                if (pathRoutes != null)
                {
                    foreach (IReadOnlyList<Vector2> route in pathRoutes)
                    {
                        int routeSamples = CountCoveredSamples(towerSlots[i], route, rangeSquared);
                        if (routeSamples > 0)
                        {
                            coveredRoutes++;
                            coveredSamples += routeSamples;
                        }
                    }
                }

                if (coveredRoutes > bestCoveredRoutes ||
                    (coveredRoutes == bestCoveredRoutes && coveredSamples > bestCoveredSamples))
                {
                    bestIndex = i;
                    bestCoveredRoutes = coveredRoutes;
                    bestCoveredSamples = coveredSamples;
                }
            }

            return bestIndex;
        }

        private static int CountCoveredSamples(Vector2 slotPosition, IReadOnlyList<Vector2> route, float rangeSquared)
        {
            if (route == null)
            {
                return 0;
            }

            int count = 0;
            for (int i = 0; i < route.Count; i++)
            {
                if ((route[i] - slotPosition).sqrMagnitude <= rangeSquared)
                {
                    count++;
                }
            }

            return count;
        }
    }
}
