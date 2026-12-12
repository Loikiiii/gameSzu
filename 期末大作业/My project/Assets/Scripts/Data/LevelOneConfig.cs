using System.Collections.Generic;
using UnityEngine;

namespace SugarDefense.Data
{
    public static class LevelOneConfig
    {
        public static LevelDefinition Create()
        {
            List<Vector2> path = new List<Vector2>
            {
                new Vector2(-8.67f, -3.98f),
                new Vector2(-7.46f, -3.86f),
                new Vector2(-6.76f, -3.27f),
                new Vector2(-6.05f, -2.15f),
                new Vector2(-4.60f, -1.52f),
                new Vector2(-3.41f, -1.87f),
                new Vector2(-1.81f, -1.32f),
                new Vector2(-1.48f, 0.10f),
                new Vector2(-0.72f, 1.12f),
                new Vector2(0.73f, 1.77f),
                new Vector2(1.86f, 1.51f),
                new Vector2(2.60f, 0.68f),
                new Vector2(3.50f, 0.39f),
                new Vector2(4.25f, 0.73f),
                new Vector2(4.90f, 1.29f),
                new Vector2(5.32f, 2.00f),
                new Vector2(5.58f, 2.81f),
                new Vector2(5.87f, 3.48f),
                new Vector2(6.63f, 3.91f),
                new Vector2(7.40f, 4.15f),
                new Vector2(8.10f, 4.17f),
                new Vector2(8.40f, 4.07f)
            };

            List<Vector2> slots = new List<Vector2>
            {
                new Vector2(-4.58f, -3.44f),
                new Vector2(-4.58f, 0.26f),
                new Vector2(0.53f, 0.16f),
                new Vector2(1.85f, 3.46f),
                new Vector2(6.14f, 0.17f),
                new Vector2(7.27f, 2.57f)
            };

            List<TowerDefinition> towers = new List<TowerDefinition>
            {
                new TowerDefinition(
                    TowerKind.BitterMelon,
                    "苦瓜炮塔",
                    "低价基础输出，适合开局控线和后续补漏。",
                    80,
                    40,
                    18f,
                    0.75f,
                    5.75f,
                    TowerEffect.Damage,
                    new Color(0.47f, 0.84f, 0.35f),
                    new Color(0.18f, 0.55f, 0.31f)),
                new TowerDefinition(
                    TowerKind.Insulin,
                    "胰岛素炮塔",
                    "单体爆发更高，适合处理密集波次中的高压目标。",
                    120,
                    60,
                    52f,
                    0.95f,
                    3.25f,
                    TowerEffect.Damage,
                    new Color(0.33f, 0.75f, 1f),
                    new Color(0.08f, 0.48f, 0.72f)),
                new TowerDefinition(
                    TowerKind.Monitor,
                    "血糖监测仪",
                    "扫描并标记糖块，被标记目标会受到更多伤害。",
                    160,
                    80,
                    10f,
                    0.7f,
                    4.2f,
                    TowerEffect.Mark,
                    new Color(0.36f, 0.88f, 0.84f),
                    new Color(0.05f, 0.55f, 0.61f))
            };

            List<EnemyDefinition> enemies = new List<EnemyDefinition>
            {
                new EnemyDefinition(
                    EnemyKind.WhiteSugar,
                    "白色糖块",
                    28f,
                    0.62f,
                    12,
                    1,
                    new Color(1f, 0.98f, 0.9f),
                    new Color(0.95f, 0.73f, 0.21f))
            };

            List<ItemDefinition> items = new List<ItemDefinition>
            {
                new ItemDefinition(
                    ItemKind.InsulinStorm,
                    "胰岛素风暴",
                    "立刻对场上所有糖块造成伤害，适合救急。",
                    ItemEffect.GlobalDamage,
                    1,
                    80f,
                    0f,
                    new Color(0.28f, 0.68f, 1f)),
                new ItemDefinition(
                    ItemKind.FiberNet,
                    "膳食纤维网",
                    "在短时间内降低所有糖块移动速度。",
                    ItemEffect.PathSlow,
                    1,
                    0.35f,
                    8f,
                    new Color(0.44f, 0.85f, 0.52f))
            };

            List<WaveDefinition> waves = new List<WaveDefinition>
            {
                new WaveDefinition(1, EnemyKind.WhiteSugar, 3, 2.0f, 2.8f),
                new WaveDefinition(2, EnemyKind.WhiteSugar, 4, 1.75f, 2.8f),
                new WaveDefinition(3, EnemyKind.WhiteSugar, 5, 1.5f, 2.6f),
                new WaveDefinition(4, EnemyKind.WhiteSugar, 6, 1.35f, 2.6f),
                new WaveDefinition(5, EnemyKind.WhiteSugar, 8, 1.15f, 0f)
            };

            List<QuizQuestion> quiz = new List<QuizQuestion>
            {
                new QuizQuestion(
                    "以下哪种饮食习惯更有助于降低 2 型糖尿病风险？",
                    new[] { "高糖高脂", "均衡膳食", "长期不吃主食" },
                    1,
                    "均衡膳食、规律运动和体重管理有助于降低 2 型糖尿病风险；极端饮食不可取。"),
                new QuizQuestion(
                    "胰岛素的主要功能是？",
                    new[] { "升高血糖", "帮助降低血糖", "促进消化" },
                    1,
                    "胰岛素帮助葡萄糖进入细胞被利用或储存，从而帮助降低血糖。"),
                new QuizQuestion(
                    "血糖管理更接近下面哪种目标？",
                    new[] { "消除所有糖分", "维持稳定范围", "完全不需要监测" },
                    1,
                    "人体需要葡萄糖供能，健康管理强调稳定范围，而不是极端清除。")
            };

            return new LevelDefinition(
                "血管入口",
                "第一关：守住平稳血糖的起点",
                10,
                80,
                path,
                slots,
                towers,
                enemies,
                items,
                waves,
                quiz);
        }
    }
}
