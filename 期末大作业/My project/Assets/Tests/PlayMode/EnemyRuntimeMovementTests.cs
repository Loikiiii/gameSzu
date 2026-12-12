using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using SugarDefense.Combat;
using SugarDefense.Data;
using UnityEngine;
using UnityEngine.TestTools;

namespace SugarDefense.Tests
{
    public class EnemyRuntimeMovementTests
    {
        private static GameObject testAudioListener;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void EnsureAudioListenerForPlayModeTests()
        {
            if (Object.FindAnyObjectByType<AudioListener>() != null)
            {
                return;
            }

            testAudioListener = new GameObject("PlayMode Test Audio Listener");
            testAudioListener.AddComponent<AudioListener>();
            Object.DontDestroyOnLoad(testAudioListener);
        }

        [UnityTest]
        public IEnumerator EnemyController_MovesAlongDenseRouteDuringPlayFrames()
        {
            LevelDefinition level = GameLevels.Create(2);
            GameObject enemyObject = new GameObject("Enemy Runtime Movement Probe");
            EnemyController enemy = enemyObject.AddComponent<EnemyController>();
            enemy.Initialize(level.GetEnemy(EnemyKind.WhiteSugar), level.PathRoutes[0]);

            try
            {
                Vector2 start = enemy.CurrentPosition;
                int startPathIndex = enemy.CurrentPathIndex;

                for (int i = 0; i < 20; i++)
                {
                    yield return null;
                }

                Vector2 current = enemy.CurrentPosition;
                Assert.Greater(
                    Vector2.Distance(start, current),
                    0.05f,
                    "Enemy should move during PlayMode frames instead of sticking on its spawn point.");
                Assert.GreaterOrEqual(
                    enemy.CurrentPathIndex,
                    startPathIndex,
                    "Enemy path index should not move backward while following a route.");
                Assert.LessOrEqual(
                    DistanceToRoute(current, enemy.Route),
                    0.02f,
                    "Enemy should remain on the sampled vessel route while moving.");
            }
            finally
            {
                Object.Destroy(enemyObject);
            }
        }

        private static float DistanceToRoute(Vector2 point, IReadOnlyList<Vector2> route)
        {
            float best = float.MaxValue;
            for (int i = 1; i < route.Count; i++)
            {
                best = Mathf.Min(best, DistanceToSegment(point, route[i - 1], route[i]));
            }

            return best;
        }

        private static float DistanceToSegment(Vector2 point, Vector2 start, Vector2 end)
        {
            Vector2 segment = end - start;
            float segmentLengthSquared = segment.sqrMagnitude;
            if (segmentLengthSquared <= 0.0001f)
            {
                return Vector2.Distance(point, start);
            }

            float t = Mathf.Clamp01(Vector2.Dot(point - start, segment) / segmentLengthSquared);
            return Vector2.Distance(point, start + segment * t);
        }
    }
}
