using SugarDefense.Data;
using UnityEngine;

namespace SugarDefense.Core
{
    public static class RouteSpawnPlanner
    {
        public static int ChooseRouteIndex(WaveDefinition wave, int spawnIndex, int routeCount)
        {
            int safeRouteCount = Mathf.Max(1, routeCount);
            if (wave != null && wave.RouteIndex >= 0)
            {
                return Mathf.Clamp(wave.RouteIndex, 0, safeRouteCount - 1);
            }

            int waveOffset = wave == null ? 0 : Mathf.Max(0, wave.Number - 1);
            int safeSpawnIndex = Mathf.Max(0, spawnIndex);
            return (waveOffset + safeSpawnIndex) % safeRouteCount;
        }
    }
}
