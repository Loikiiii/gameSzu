using System.Collections.Generic;
using UnityEngine;

namespace SugarDefense.Data
{
    public static class GameLevels
    {
        public static List<LevelDefinition> CreateAll()
        {
            return new List<LevelDefinition>
            {
                Create(1),
                Create(2),
                Create(3)
            };
        }

        public static LevelDefinition Create(int levelNumber)
        {
            return levelNumber switch
            {
                1 => LevelOneConfig.Create(),
                2 => CreateLevelTwo(),
                3 => CreateLevelThree(),
                _ => LevelOneConfig.Create()
            };
        }

        private static LevelDefinition CreateLevelTwo()
        {
            LevelDefinition levelOne = LevelOneConfig.Create();
            List<List<Vector2>> routes = new List<List<Vector2>>
            {
                new List<Vector2>
                {
                    new Vector2(-8.80f, -4.60f),
                    new Vector2(-7.62f, -4.02f),
                    new Vector2(-6.59f, -2.81f),
                    new Vector2(-5.61f, -1.44f),
                    new Vector2(-3.98f, -0.46f),
                    new Vector2(-2.45f, 0.08f),
                    new Vector2(-1.42f, 1.14f),
                    new Vector2(0.94f, 1.16f),
                    new Vector2(2.23f, 1.00f),
                    new Vector2(3.00f, 0.54f),
                    new Vector2(3.92f, 0.78f),
                    new Vector2(4.61f, 1.49f),
                    new Vector2(5.08f, 2.32f),
                    new Vector2(5.57f, 3.69f),
                    new Vector2(6.28f, 4.41f),
                    new Vector2(7.66f, 4.50f),
                    new Vector2(8.65f, 4.60f)
                },
                new List<Vector2>
                {
                    new Vector2(-8.80f, -4.60f),
                    new Vector2(-7.62f, -4.02f),
                    new Vector2(-6.59f, -2.81f),
                    new Vector2(-5.61f, -1.44f),
                    new Vector2(-3.98f, -0.46f),
                    new Vector2(-2.45f, 0.08f),
                    new Vector2(-1.42f, 1.14f),
                    new Vector2(0.94f, 1.16f),
                    new Vector2(2.23f, 1.00f),
                    new Vector2(2.53f, 0.51f),
                    new Vector2(3.18f, -0.46f),
                    new Vector2(4.07f, -2.21f),
                    new Vector2(4.88f, -3.27f),
                    new Vector2(5.88f, -3.88f),
                    new Vector2(7.34f, -4.03f),
                    new Vector2(8.62f, -4.41f)
                }
            };

            List<Vector2> slots = new List<Vector2>
            {
                new Vector2(-7.89f, -1.72f),
                new Vector2(-6.51f, 1.39f),
                new Vector2(-2.71f, 2.88f),
                new Vector2(1.31f, 3.46f),
                new Vector2(-0.30f, -0.34f),
                new Vector2(0.62f, -3.04f),
                new Vector2(6.34f, -1.78f),
                new Vector2(7.69f, 2.28f)
            };

            List<WaveDefinition> waves = new List<WaveDefinition>
            {
                new WaveDefinition(1, EnemyKind.WhiteSugar, 5, 1.45f, 2.1f),
                new WaveDefinition(2, EnemyKind.RedFructose, 6, 1.15f, 2.2f),
                new WaveDefinition(3, EnemyKind.YellowSucrose, 4, 1.55f, 2.2f),
                new WaveDefinition(4, EnemyKind.BlueLactose, 4, 1.35f, 2.3f),
                new WaveDefinition(5, EnemyKind.RedFructose, 8, 0.95f, 2.4f),
                new WaveDefinition(6, EnemyKind.YellowSucrose, 5, 1.25f, 0f)
            };

            return new LevelDefinition(
                2,
                "毛细血管网",
                "第二关：分叉血管里的混合糖潮",
                12,
                140,
                routes,
                slots,
                levelOne.Towers,
                CreateLevelTwoEnemies(),
                levelOne.Items,
                waves,
                CreateLevelTwoQuiz());
        }

        private static LevelDefinition CreateLevelThree()
        {
            LevelDefinition levelOne = LevelOneConfig.Create();
            List<List<Vector2>> routes = new List<List<Vector2>>
            {
                new List<Vector2>
                {
                    new Vector2(-9.23f, 3.46f),
                    new Vector2(-7.84f, 3.06f),
                    new Vector2(-6.12f, 2.42f),
                    new Vector2(-4.09f, 2.02f),
                    new Vector2(-1.98f, 1.38f),
                    new Vector2(-0.05f, 1.34f),
                    new Vector2(1.85f, 0.94f),
                    new Vector2(3.11f, 1.04f),
                    new Vector2(4.48f, 1.96f),
                    new Vector2(5.17f, 3.50f),
                    new Vector2(5.95f, 3.77f),
                    new Vector2(7.01f, 3.89f),
                    new Vector2(8.32f, 4.44f),
                    new Vector2(9.01f, 4.94f)
                },
                new List<Vector2>
                {
                    new Vector2(-9.49f, -0.30f),
                    new Vector2(-8.13f, -0.57f),
                    new Vector2(-6.34f, -0.76f),
                    new Vector2(-4.23f, -0.64f),
                    new Vector2(-2.11f, -0.31f),
                    new Vector2(-1.14f, 0.53f),
                    new Vector2(-0.45f, 0.95f),
                    new Vector2(1.62f, 1.09f),
                    new Vector2(3.11f, 1.04f),
                    new Vector2(4.48f, 1.96f),
                    new Vector2(5.17f, 3.50f),
                    new Vector2(5.95f, 3.77f),
                    new Vector2(7.01f, 3.89f),
                    new Vector2(8.32f, 4.44f),
                    new Vector2(9.01f, 4.94f)
                }
            };

            List<Vector2> slots = new List<Vector2>
            {
                new Vector2(-2.85f, 3.48f),
                new Vector2(1.75f, 3.78f),
                new Vector2(7.29f, 1.85f),
                new Vector2(-5.13f, 0.87f),
                new Vector2(0.62f, -0.63f),
                new Vector2(5.57f, -0.80f),
                new Vector2(-4.05f, -2.85f),
                new Vector2(2.58f, -3.03f)
            };

            List<WaveDefinition> waves = new List<WaveDefinition>
            {
                new WaveDefinition(1, EnemyKind.RedFructose, 7, 1.05f, 2.0f),
                new WaveDefinition(2, EnemyKind.YellowSucrose, 5, 1.30f, 2.0f),
                new WaveDefinition(3, EnemyKind.BlueLactose, 5, 1.15f, 2.1f),
                new WaveDefinition(4, EnemyKind.SugarChain, 4, 1.55f, 2.3f),
                new WaveDefinition(5, EnemyKind.DisguisedSugar, 7, 1.05f, 2.4f),
                new WaveDefinition(6, EnemyKind.SugarChain, 5, 1.25f, 2.6f),
                new WaveDefinition(7, EnemyKind.InsulinResistanceGiant, 1, 1.0f, 0f, 0)
            };

            return new LevelDefinition(
                3,
                "胰岛素风暴",
                "第三关：多入口汇合与胰岛素抵抗巨人",
                14,
                180,
                routes,
                slots,
                levelOne.Towers,
                CreateLevelThreeEnemies(),
                levelOne.Items,
                waves,
                CreateLevelThreeQuiz());
        }

        private static List<EnemyDefinition> CreateLevelTwoEnemies()
        {
            return new List<EnemyDefinition>
            {
                new EnemyDefinition(EnemyKind.WhiteSugar, "白色糖块", 34f, 0.68f, 10, 1, new Color(1f, 0.98f, 0.9f), new Color(0.95f, 0.73f, 0.21f), 1.05f),
                new EnemyDefinition(EnemyKind.RedFructose, "红色果糖", 35f, 0.98f, 10, 1, new Color(1f, 0.48f, 0.42f), new Color(1f, 0.72f, 0.32f), 0.96f),
                new EnemyDefinition(EnemyKind.YellowSucrose, "黄色蔗糖", 85f, 0.46f, 16, 1, new Color(1f, 0.86f, 0.28f), new Color(0.9f, 0.54f, 0.12f), 1.2f),
                new EnemyDefinition(EnemyKind.BlueLactose, "蓝色乳糖", 60f, 0.62f, 14, 1, new Color(0.42f, 0.75f, 1f), new Color(0.16f, 0.48f, 0.9f), 1.08f, EnemyKind.MiniSugar, 2),
                new EnemyDefinition(EnemyKind.MiniSugar, "小糖块", 20f, 0.84f, 4, 1, new Color(0.88f, 0.96f, 1f), new Color(0.25f, 0.7f, 1f), 0.68f)
            };
        }

        private static List<EnemyDefinition> CreateLevelThreeEnemies()
        {
            List<EnemyDefinition> enemies = CreateLevelTwoEnemies();
            enemies.Add(new EnemyDefinition(EnemyKind.SugarChain, "糖链", 120f, 0.42f, 20, 2, new Color(0.95f, 0.64f, 0.28f), new Color(0.78f, 0.29f, 0.18f), 1.32f));
            enemies.Add(new EnemyDefinition(EnemyKind.DisguisedSugar, "伪装糖块", 70f, 0.82f, 14, 1, new Color(0.82f, 0.94f, 0.68f), new Color(0.42f, 0.72f, 0.35f), 1.0f));
            enemies.Add(new EnemyDefinition(EnemyKind.InsulinResistanceGiant, "胰岛素抵抗巨人", 600f, 0.28f, 80, 4, new Color(0.88f, 0.34f, 0.27f), new Color(0.95f, 0.78f, 0.28f), 1.86f, null, 0, 3, 80f, 0.5f));
            return enemies;
        }

        private static List<QuizQuestion> CreateLevelTwoQuiz()
        {
            return new List<QuizQuestion>
            {
                new QuizQuestion(
                    "餐后血糖波动通常和哪类食物摄入关系更密切？",
                    new[] { "含糖饮料和精制主食", "白开水", "适量蔬菜" },
                    0,
                    "含糖饮料和精制主食更容易带来较快血糖波动，搭配膳食纤维和蛋白质通常更稳。"),
                new QuizQuestion(
                    "运动对血糖管理的常见帮助是？",
                    new[] { "让细胞更好利用葡萄糖", "让人完全不用吃饭", "只会升高血糖" },
                    0,
                    "规律运动可以提高身体对葡萄糖的利用效率，但仍要结合饮食、监测和医生建议。"),
                new QuizQuestion(
                    "看到血糖偶尔偏高时，更合适的做法是？",
                    new[] { "记录并观察规律", "完全不管", "自行大量用药" },
                    0,
                    "记录饮食、活动和血糖变化有助于判断规律；药物调整应遵循专业医生建议。")
            };
        }

        private static List<QuizQuestion> CreateLevelThreeQuiz()
        {
            return new List<QuizQuestion>
            {
                new QuizQuestion(
                    "胰岛素抵抗大致意味着什么？",
                    new[] { "身体对胰岛素反应变弱", "胰岛素一定越多越好", "血糖永远不会变化" },
                    0,
                    "胰岛素抵抗是指身体组织对胰岛素反应下降，常与体重、活动量、饮食和遗传等因素相关。"),
                new QuizQuestion(
                    "长期血糖控制不佳可能增加哪些风险？",
                    new[] { "血管和神经相关并发症", "完全没有影响", "只影响睡眠时间" },
                    0,
                    "长期高血糖可能影响血管、神经、眼、肾等系统，所以稳定管理很重要。"),
                new QuizQuestion(
                    "健康管理最推荐的态度是？",
                    new[] { "长期记录并寻求专业指导", "只靠一次极端节食", "症状消失就永远不用关注" },
                    0,
                    "血糖管理更像长期策略：规律记录、健康生活方式和专业医疗建议共同发挥作用。")
            };
        }
    }
}
