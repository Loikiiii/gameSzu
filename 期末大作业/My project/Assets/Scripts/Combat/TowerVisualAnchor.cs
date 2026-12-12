using SugarDefense.Data;
using UnityEngine;

namespace SugarDefense.Combat
{
    public static class TowerVisualAnchor
    {
        public static Vector3 ForTower(TowerKind kind)
        {
            return kind switch
            {
                TowerKind.BitterMelon => new Vector3(0.01f, 0.35f, 0f),
                TowerKind.Insulin => new Vector3(0.02f, 0.36f, 0f),
                TowerKind.Monitor => new Vector3(0f, 0.29f, 0f),
                _ => Vector3.zero
            };
        }

        public static float ScaleForTower(TowerKind kind)
        {
            return kind switch
            {
                TowerKind.BitterMelon => 1.78f,
                TowerKind.Insulin => 1.95f,
                TowerKind.Monitor => 1.75f,
                _ => 1f
            };
        }

        public static Vector3 HeadPivotForTower(TowerKind kind)
        {
            return kind switch
            {
                TowerKind.BitterMelon => new Vector3(0f, 0.13f, 0f),
                TowerKind.Insulin => new Vector3(0f, 0.12f, 0f),
                TowerKind.Monitor => new Vector3(0f, 0.14f, 0f),
                _ => Vector3.zero
            };
        }

        public static float HeadScaleForTower(TowerKind kind)
        {
            return kind switch
            {
                TowerKind.BitterMelon => 1.68f,
                TowerKind.Insulin => 1.62f,
                TowerKind.Monitor => 1.58f,
                _ => 1f
            };
        }

        public static float MuzzleRestAngleForTower(TowerKind kind)
        {
            return kind switch
            {
                TowerKind.BitterMelon => -18f,
                TowerKind.Insulin => -138f,
                TowerKind.Monitor => -132f,
                _ => 0f
            };
        }
    }
}
