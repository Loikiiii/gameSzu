using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using SugarDefense.Combat;
using SugarDefense.Core;
using SugarDefense.Data;
using UnityEditor;
using UnityEngine;

namespace SugarDefense.EditorTools
{
    [InitializeOnLoad]
    public static class SugarDefenseAutoVerifier
    {
        private const string RelativeOutputPath = "Logs/SugarDefenseAutoVerifier.log";

        static SugarDefenseAutoVerifier()
        {
            EditorApplication.delayCall += RunAfterEditorLoad;
        }

        [MenuItem("Sugar Defense/Run Auto Verifier")]
        public static void Run()
        {
            try
            {
                VerifyLevelOneDefinition();
                VerifyMapAlignment();
                VerifyAdvancedMapAlignment();
                VerifyRouteSampling();
                VerifyTowerRouteClearance();
                VerifyRouteSpawnPlanning();
                VerifyTowerPlacementPlanning();
                VerifyForgivingSlotHitResolver();
                VerifyRuntimeInteractionPolish();
                VerifyFluidPathStepper();
                VerifyLevelProgression();
                VerifyEconomy();
                VerifyQuiz();
                VerifyInventory();
                VerifyGeneratedVisualAssets();
                WriteResult($"PASS {DateTime.Now:yyyy-MM-dd HH:mm:ss} 三关核心逻辑与视觉资源验证通过\n");
            }
            catch (Exception ex)
            {
                WriteResult($"FAIL {DateTime.Now:yyyy-MM-dd HH:mm:ss}\n{ex}\n");
                throw;
            }
        }

        private static void RunAfterEditorLoad()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                return;
            }

            Run();
        }

        private static void WriteResult(string content)
        {
            string path = Path.Combine(Directory.GetCurrentDirectory(), RelativeOutputPath);
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllText(path, content);
            string trimmed = content.TrimEnd();
            if (content.StartsWith("PASS", StringComparison.Ordinal))
            {
                Debug.Log(trimmed);
            }
            else
            {
                Debug.LogError(trimmed);
            }
        }

        private static void VerifyLevelOneDefinition()
        {
            LevelDefinition level = LevelOneConfig.Create();
            Require(level.DisplayName == "血管入口", "关卡名不匹配");
            Require(level.StartingLives == 10, "初始生命应为 10");
            Require(level.StartingCoins == 80, "初始金币应只够一座普通炮塔");
            Require(level.TowerSlots.Count == 6, "第一关应有 6 个塔位");
            Require(level.Waves.Count == 5, "第一关应有 5 波");
            Require(level.Towers.Count == 3, "第一关应开放 3 个炮塔");
            Require(level.Items.Count == 2, "第一关应开放 2 个道具");
            Require(level.QuizQuestions.Count == 3, "第一关应有 3 道问答");
        }

        private static void VerifyEconomy()
        {
            LevelDefinition level = LevelOneConfig.Create();
            BattleWallet wallet = new BattleWallet(level.StartingCoins);
            TowerDefinition tower = level.GetTower(TowerKind.BitterMelon);
            TowerDefinition insulin = level.GetTower(TowerKind.Insulin);
            Require(wallet.TrySpend(tower.Cost), "苦瓜炮塔应可被初始金币购买");
            Require(wallet.Coins == 0, "建造一座苦瓜炮塔后不应还能继续开局建塔");
            Require(!wallet.TrySpend(tower.Cost), "初始金币不应支持第二座苦瓜炮塔");
            Require(!wallet.TrySpend(insulin.Cost), "初始金币不应支持胰岛素炮塔");
            Require(!wallet.TrySpend(tower.UpgradeCost), "建造后剩余金币不应立刻升级");
            wallet.AddCoins(40);
            Require(wallet.TrySpend(tower.UpgradeCost), "获得金币后应可升级苦瓜炮塔");
            VerifyTowerBalance(level);
        }

        private static void VerifyMapAlignment()
        {
            LevelDefinition level = LevelOneConfig.Create();
            Require(level.PathPoints.Count >= 18, "第一关路径点应足够密集以贴合生成血管");
            RequireVectorNear(new Vector2(-8.67f, -3.98f), level.PathPoints[0], 0.18f, "路径入口未贴合左下标注血管");
            RequireRouteVisits(level.PathPoints, new Vector2(-4.60f, -1.52f), 0.18f, "路径左侧弯道未贴合标注血管");
            RequireRouteVisits(level.PathPoints, new Vector2(3.50f, 0.39f), 0.22f, "路径中段未贴合标注血管");
            RequireRouteVisits(level.PathPoints, new Vector2(5.87f, 3.48f), 0.22f, "路径右上弯未贴合标注血管");
            RequireVectorNear(new Vector2(8.40f, 4.07f), level.PathPoints[level.PathPoints.Count - 1], 0.22f, "路径出口未贴合右上标注血管");

            Vector2[] expectedSlots =
            {
                new Vector2(-4.58f, -3.44f),
                new Vector2(-4.58f, 0.26f),
                new Vector2(0.53f, 0.16f),
                new Vector2(1.85f, 3.46f),
                new Vector2(6.14f, 0.17f),
                new Vector2(7.27f, 2.57f)
            };

            Require(level.TowerSlots.Count == expectedSlots.Length, "第一关塔位数量不匹配");
            for (int i = 0; i < expectedSlots.Length; i++)
            {
                RequireVectorNear(expectedSlots[i], level.TowerSlots[i], 0.14f, $"第 {i + 1} 个塔位未贴合地图底座");
            }
        }

        private static void VerifyAdvancedMapAlignment()
        {
            LevelDefinition levelTwo = GameLevels.Create(2);
            Vector2[] levelTwoSlots =
            {
                new Vector2(-7.89f, -1.74f),
                new Vector2(-6.51f, 1.26f),
                new Vector2(-2.71f, 2.89f),
                new Vector2(1.31f, 3.42f),
                new Vector2(-0.30f, -0.36f),
                new Vector2(0.62f, -2.92f),
                new Vector2(6.34f, -1.78f),
                new Vector2(7.69f, 2.28f)
            };

            Require(levelTwo.TowerSlots.Count == levelTwoSlots.Length, "第二关塔位数量不匹配");
            for (int i = 0; i < levelTwoSlots.Length; i++)
            {
                RequireVectorNear(levelTwoSlots[i], levelTwo.TowerSlots[i], 0.18f, $"第二关第 {i + 1} 个塔位未贴合地图底座");
            }

            Require(levelTwo.PathRoutes.Count == 2, "第二关应保留上下两条标注分叉路线");
            RequireVectorNear(new Vector2(-8.80f, -4.60f), levelTwo.PathRoutes[0][0], 0.22f, "第二关上路入口未贴合标注血管");
            RequireVectorNear(new Vector2(-8.80f, -4.60f), levelTwo.PathRoutes[1][0], 0.22f, "第二关下路入口未贴合标注血管");
            RequireRouteVisits(levelTwo.PathRoutes[0], new Vector2(2.23f, 1.00f), 0.35f, "第二关上路分叉前未贴合标注血管");
            RequireRouteVisits(levelTwo.PathRoutes[0], new Vector2(5.57f, 3.69f), 0.42f, "第二关上路右上弯未贴合标注血管");
            RequireVectorNear(new Vector2(8.65f, 4.60f), levelTwo.PathRoutes[0][levelTwo.PathRoutes[0].Count - 1], 0.30f, "第二关上路出口未贴合标注血管");
            RequireRouteVisits(levelTwo.PathRoutes[1], new Vector2(4.07f, -2.21f), 0.42f, "第二关下路分叉未贴合标注血管");
            RequireRouteVisits(levelTwo.PathRoutes[1], new Vector2(5.88f, -3.88f), 0.42f, "第二关下路右下弯未贴合标注血管");
            RequireVectorNear(new Vector2(8.62f, -4.41f), levelTwo.PathRoutes[1][levelTwo.PathRoutes[1].Count - 1], 0.30f, "第二关下路出口未贴合标注血管");

            LevelDefinition levelThree = GameLevels.Create(3);
            Require(levelThree.PathRoutes.Count >= 2, "第三关应保留标注的多入口路线");
            RequireRouteVisits(levelThree.PathRoutes[0], new Vector2(-6.12f, 2.42f), 0.48f, "第三关上路未贴合左侧上方标注血管");
            RequireRouteVisits(levelThree.PathRoutes[0], new Vector2(5.17f, 3.50f), 0.55f, "第三关上路未贴合右侧上方标注血管");
            RequireRouteVisits(levelThree.PathRoutes[1], new Vector2(-4.23f, -0.64f), 0.45f, "第三关下方入口未贴合标注血管");
            RequireRouteVisits(levelThree.PathRoutes[1], new Vector2(1.62f, 1.09f), 0.55f, "第三关汇合路段未贴合中央标注血管");
        }

        private static void VerifyRouteSampling()
        {
            foreach (LevelDefinition level in GameLevels.CreateAll())
            {
                foreach (IReadOnlyList<Vector2> route in level.PathRoutes)
                {
                    Require(route.Count >= 30, $"{level.DisplayName} 路径点过少，怪物移动会出现直线跳切");
                    for (int i = 1; i < route.Count; i++)
                    {
                        float distance = Vector2.Distance(route[i - 1], route[i]);
                        Require(distance <= 0.38f, $"{level.DisplayName} 第 {i - 1}->{i} 段路径过长: {distance}");
                    }
                }
            }
        }

        private static void VerifyTowerRouteClearance()
        {
            const float minimumTowerRouteClearance = 0.92f;
            foreach (LevelDefinition level in GameLevels.CreateAll())
            {
                for (int slotIndex = 0; slotIndex < level.TowerSlots.Count; slotIndex++)
                {
                    float distance = ClosestDistanceToRoutes(level.TowerSlots[slotIndex], level.PathRoutes);
                    Require(
                        distance >= minimumTowerRouteClearance,
                        $"{level.DisplayName} 第 {slotIndex + 1} 个塔位离怪物路线过近: {distance:F2}");
                }
            }
        }

        private static void VerifyRouteSpawnPlanning()
        {
            Type plannerType = Type.GetType("SugarDefense.Core.RouteSpawnPlanner, SugarDefense");
            Require(plannerType != null, "缺少多路线出生规划器");

            MethodInfo choose = plannerType.GetMethod("ChooseRouteIndex", BindingFlags.Public | BindingFlags.Static);
            Require(choose != null, "多路线出生规划器缺少 ChooseRouteIndex");

            WaveDefinition firstWave = new WaveDefinition(1, EnemyKind.WhiteSugar, 7, 1f, 0f);
            WaveDefinition secondWave = new WaveDefinition(2, EnemyKind.WhiteSugar, 5, 1f, 0f);
            WaveDefinition thirdWave = new WaveDefinition(3, EnemyKind.WhiteSugar, 5, 1f, 0f);
            Require((int)choose.Invoke(null, new object[] { firstWave, 0, 3 }) == 0, "第一波应从 0 号路线开始");
            Require((int)choose.Invoke(null, new object[] { firstWave, 1, 3 }) == 1, "自动路线应在单波内轮换");
            Require((int)choose.Invoke(null, new object[] { firstWave, 2, 3 }) == 2, "自动路线应覆盖第三条路线");
            Require((int)choose.Invoke(null, new object[] { secondWave, 0, 3 }) == 1, "第二波自动路线应从 1 号路线开始");
            Require((int)choose.Invoke(null, new object[] { thirdWave, 0, 3 }) == 2, "第三波自动路线应从 2 号路线开始");

            WaveDefinition bossWave = new WaveDefinition(7, EnemyKind.InsulinResistanceGiant, 1, 1f, 0f, 0);
            Require((int)choose.Invoke(null, new object[] { bossWave, 0, 3 }) == 0, "指定路线的 Boss 波不应被自动轮换");
            Require((int)choose.Invoke(null, new object[] { bossWave, 4, 3 }) == 0, "指定路线应始终保持固定");
        }

        private static void VerifyTowerPlacementPlanning()
        {
            Type plannerType = Type.GetType("SugarDefense.Core.TowerPlacementPlanner, SugarDefense");
            Require(plannerType != null, "缺少自动建塔位置规划器");

            MethodInfo choose = plannerType.GetMethod("ChooseBestSlotIndex", BindingFlags.Public | BindingFlags.Static);
            Require(choose != null, "自动建塔位置规划器缺少 ChooseBestSlotIndex");

            LevelDefinition levelTwo = GameLevels.Create(2);
            TowerDefinition bitterMelon = levelTwo.GetTower(TowerKind.BitterMelon);
            bool[] emptySlots = new bool[levelTwo.TowerSlots.Count];
            int selectedIndex = (int)choose.Invoke(null, new object[] { levelTwo.TowerSlots, levelTwo.PathRoutes, bitterMelon.Range, emptySlots });
            Require(selectedIndex == 4, $"第二关自动建塔应优先选择分叉覆盖位，实际 {selectedIndex}");

            bool[] occupiedSlots = new bool[levelTwo.TowerSlots.Count];
            occupiedSlots[4] = true;
            selectedIndex = (int)choose.Invoke(null, new object[] { levelTwo.TowerSlots, levelTwo.PathRoutes, bitterMelon.Range, occupiedSlots });
            Require(selectedIndex == 5, $"分叉覆盖位被占用后应选择下一覆盖位，实际 {selectedIndex}");
        }

        private static void VerifyForgivingSlotHitResolver()
        {
            Type resolverType = Type.GetType("SugarDefense.Combat.TowerSlotHitResolver, SugarDefense");
            Require(resolverType != null, "缺少炮台放置容错解析器");

            FieldInfo radiusField = resolverType.GetField("ForgivingClickRadius", BindingFlags.Public | BindingFlags.Static);
            Require(radiusField != null, "炮台放置容错解析器缺少默认容错半径");
            Require((float)radiusField.GetValue(null) <= 0.92f, "炮台放置容错半径不应大过塔位路线清距预算");

            MethodInfo tryFind = resolverType.GetMethod("TryFindNearestSlotIndex", BindingFlags.Public | BindingFlags.Static);
            Require(tryFind != null, "炮台放置容错解析器缺少 TryFindNearestSlotIndex");

            var slots = new List<Vector2>
            {
                new Vector2(-1.5f, 0f),
                new Vector2(1.5f, 0f),
                new Vector2(4.0f, 0f)
            };

            object[] nearArgs = { slots, new Vector2(1.95f, 0.28f), 0.9f, -1 };
            Require((bool)tryFind.Invoke(null, nearArgs), "靠近塔位边缘的点击应该可识别为该塔位");
            Require((int)nearArgs[3] == 1, "靠近第二个塔位的点击应解析为第二个塔位");

            object[] farArgs = { slots, new Vector2(2.75f, 0.95f), 0.9f, -1 };
            Require(!(bool)tryFind.Invoke(null, farArgs), "塔位之间的远距离点击不应误建炮塔");
            Require((int)farArgs[3] == -1, "未命中时塔位索引应保持为 -1");
        }

        private static void VerifyRuntimeInteractionPolish()
        {
            FieldInfo guideField = typeof(SugarDefenseGame).GetField(
                "ShowGameplayPathGuide",
                BindingFlags.NonPublic | BindingFlags.Static);
            Require(guideField != null, "战斗流程缺少路线引导开关");
            Require(!(bool)guideField.GetValue(null), "怪物路线不应显示额外引导线，应只沿地图标注路线行进");

            Type cleanupType = Type.GetType("SugarDefense.Core.RuntimeObjectCleanup, SugarDefense");
            Require(cleanupType != null, "缺少运行时对象清理工具，切屏后旧 UI 可能残留");

            MethodInfo clearChildren = cleanupType.GetMethod("ClearChildren", BindingFlags.Public | BindingFlags.Static);
            Require(clearChildren != null, "运行时对象清理工具缺少 ClearChildren");

            GameObject cleanupRoot = new GameObject("AutoVerifierCleanupRoot");
            try
            {
                GameObject oldMenu = new GameObject("OldMenuPanel");
                GameObject oldBattle = new GameObject("OldBattlePanel");
                oldMenu.transform.SetParent(cleanupRoot.transform, false);
                oldBattle.transform.SetParent(cleanupRoot.transform, false);

                clearChildren.Invoke(null, new object[] { cleanupRoot.transform });
                if (Application.isPlaying)
                {
                    Require(!oldMenu.activeSelf && !oldBattle.activeSelf, "切屏清理后旧 UI 应立即停用，避免继续拦截输入");
                }
                else
                {
                    Require(cleanupRoot.transform.childCount == 0, "切屏清理后旧 UI 子物体仍然残留");
                }
            }
            finally
            {
                if (cleanupRoot != null)
                {
                    UnityEngine.Object.DestroyImmediate(cleanupRoot);
                }
            }

            FieldInfo previewRadiusField = typeof(TowerSlotHitResolver).GetField(
                "PreviewRadius",
                BindingFlags.Public | BindingFlags.Static);
            Require(previewRadiusField != null, "炮台放置缺少近邻预览半径");

            float previewRadius = (float)previewRadiusField.GetValue(null);
            Require(previewRadius >= TowerSlotController.InteractionRadius, "近邻预览半径不应小于塔位可点击区域");
            Require(previewRadius <= TowerSlotHitResolver.ForgivingClickRadius, "近邻预览半径不应超过实际放置容错半径");

            MethodInfo setPreview = typeof(TowerSlotController).GetMethod(
                "SetPlacementPreview",
                BindingFlags.Public | BindingFlags.Instance);
            Require(setPreview != null, "炮台塔位缺少可编程预览高亮接口");

            GameObject slotObject = new GameObject("AutoVerifierPreviewSlot");
            try
            {
                TowerSlotController slot = slotObject.AddComponent<TowerSlotController>();
                slot.Initialize(0);

                setPreview.Invoke(slot, new object[] { true });
                Require(slotObject.transform.localScale.x > 1f, "塔位预览开启后应有明确放大反馈");

                setPreview.Invoke(slot, new object[] { false });
                Require(Math.Abs(slotObject.transform.localScale.x - 1f) < 0.001f, "塔位预览关闭后应恢复正常尺寸");
            }
            finally
            {
                if (slotObject != null)
                {
                    UnityEngine.Object.DestroyImmediate(slotObject);
                }
            }

            var speed = new BattleSpeedController();
            Require(Math.Abs(speed.ToggleSpeed() - 2f) < 0.001f, "2 倍速按钮应切换到 2x");
            Require(Math.Abs(speed.TogglePause()) < 0.001f, "暂停按钮应让战斗时间停止");
            Require(Math.Abs(speed.TogglePause() - 2f) < 0.001f, "解除暂停应恢复暂停前的 2x 速度");

            speed.Reset();
            Require(Math.Abs(speed.TogglePause()) < 0.001f, "初始暂停应让战斗时间停止");
            Require(Math.Abs(speed.ToggleSpeed()) < 0.001f, "暂停中切换倍速不应偷偷恢复战斗");
            Require(Math.Abs(speed.TogglePause() - 2f) < 0.001f, "暂停中选择 2x 后解除暂停应以 2x 继续");
        }

        private static void VerifyFluidPathStepper()
        {
            Type stepperType = Type.GetType("SugarDefense.Combat.EnemyPathStepper, SugarDefense");
            Require(stepperType != null, "缺少连续路径推进器");

            MethodInfo advance = stepperType.GetMethod("Advance", BindingFlags.Public | BindingFlags.Static);
            Require(advance != null, "连续路径推进器缺少 Advance 方法");

            var route = new List<Vector2>
            {
                new Vector2(0f, 0f),
                new Vector2(0.2f, 0f),
                new Vector2(0.4f, 0f),
                new Vector2(0.6f, 0f),
                new Vector2(1.0f, 0f)
            };

            object[] args = { route, Vector2.zero, 1, 0.65f, Vector2.zero, -1 };
            Require(!(bool)advance.Invoke(null, args), "推进 0.65 单位时不应到达路线终点");
            RequireVectorNear(new Vector2(0.65f, 0f), (Vector2)args[4], 0.001f, "连续路径推进器未吃满本帧移动距离");
            Require((int)args[5] == 4, "跨过多个密集点后，下一个目标点索引应正确前移");
        }

        private static void VerifyLevelProgression()
        {
            var levels = GameLevels.CreateAll();
            Require(levels.Count == 3, "应提供三关可玩流程");
            Require(levels[1].DisplayName == "毛细血管网", "第二关名称不匹配");
            Require(levels[2].DisplayName == "胰岛素风暴", "第三关名称不匹配");
            Require(levels[1].TowerSlots.Count == 8, "第二关应有 8 个塔位");
            Require(levels[2].TowerSlots.Count == 8, "第三关应有 8 个塔位");
            Require(levels[1].PathRoutes.Count >= 2, "第二关应有分叉路线");
            Require(levels[2].PathRoutes.Count >= 2, "第三关应有多入口路线");
            Require(levels[1].QuizQuestions.Count == 3, "第二关应有 3 道问答");
            Require(levels[2].QuizQuestions.Count == 3, "第三关应有 3 道问答");

            EnemyDefinition lactose = levels[1].GetEnemy(EnemyKind.BlueLactose);
            Require(lactose.SplitEnemyKind == EnemyKind.MiniSugar && lactose.SplitCount == 2, "蓝色乳糖应分裂为两个小糖块");

            EnemyDefinition boss = levels[2].GetEnemy(EnemyKind.InsulinResistanceGiant);
            Require(boss.ShieldLayers == 3, "Boss 应有 3 层护盾");
            Require(Math.Abs(boss.ShieldHealth - 80f) < 0.001f, "Boss 单层护盾值应为 80");
            Require(boss.ShieldedDamageMultiplier < 1f, "Boss 护盾存在时应降低承伤");
        }

        private static void VerifyTowerBalance(LevelDefinition level)
        {
            TowerDefinition bitterMelon = level.GetTower(TowerKind.BitterMelon);
            TowerDefinition insulin = level.GetTower(TowerKind.Insulin);
            Require(bitterMelon.DamageAtLevel(1, false) < insulin.DamageAtLevel(1, false), "苦瓜炮塔单发伤害应低于胰岛素炮塔");
            Require(
                bitterMelon.DamageAtLevel(1, false) / bitterMelon.FireInterval < insulin.DamageAtLevel(1, false) / insulin.FireInterval,
                "苦瓜炮塔每秒伤害应低于胰岛素炮塔");
        }

        private static void VerifyQuiz()
        {
            QuizProgress quiz = new QuizProgress(3);
            quiz.RecordAnswer(true);
            quiz.RecordAnswer(false);
            quiz.RecordAnswer(true);
            quiz.ChooseReward(RewardKind.TowerEnhancement);
            Require(quiz.CorrectAnswers == 2, "正确题数应为 2");
            Require(quiz.AnsweredQuestions == 3, "答题数应为 3");
            Require(Math.Abs(quiz.Accuracy - 0.6666667f) < 0.001f, "正确率应约为 2/3");
            Require(quiz.SelectedReward == RewardKind.TowerEnhancement, "奖励选择应被记录");
        }

        private static void VerifyInventory()
        {
            ItemInventory inventory = new ItemInventory();
            inventory.SetStock(ItemKind.InsulinStorm, 1);
            Require(inventory.TryUse(ItemKind.InsulinStorm), "第一次使用道具应成功");
            Require(!inventory.TryUse(ItemKind.InsulinStorm), "库存为 0 时使用道具应失败");
            Require(inventory.GetStock(ItemKind.InsulinStorm) == 0, "道具库存应归零");
        }

        private static void VerifyGeneratedVisualAssets()
        {
            Require(GeneratedArtCatalog.HasTexture(GeneratedArtCatalog.LevelOneMapPath), "第一关生成地图资源缺失");
            Require(GeneratedArtCatalog.LevelMap(2) != null, "第二关地图回退资源缺失");
            Require(GeneratedArtCatalog.LevelMap(3) != null, "第三关地图回退资源缺失");
            Require(GeneratedArtCatalog.HasTexture(GeneratedArtCatalog.BitterMelonTowerPath), "苦瓜炮塔生成资源缺失");
            Require(GeneratedArtCatalog.HasTexture(GeneratedArtCatalog.InsulinTowerPath), "胰岛素炮塔生成资源缺失");
            Require(GeneratedArtCatalog.HasTexture(GeneratedArtCatalog.MonitorTowerPath), "血糖监测仪生成资源缺失");
            RequireTowerAttackFrames(GeneratedArtCatalog.BitterMelonTowerAttackPrefix, "苦瓜炮塔攻击帧资源缺失");
            RequireTowerAttackFrames(GeneratedArtCatalog.InsulinTowerAttackPrefix, "胰岛素炮塔攻击帧资源缺失");
            RequireTowerAttackFrames(GeneratedArtCatalog.MonitorTowerAttackPrefix, "血糖监测仪攻击帧资源缺失");
            Require(GeneratedArtCatalog.HasTexture(GeneratedArtCatalog.WhiteSugarEnemyPath), "白色糖块生成资源缺失");
            Require(GeneratedArtCatalog.HasTexture(GeneratedArtCatalog.RedFructoseEnemyPath), "红色果糖生成资源缺失");
            Require(GeneratedArtCatalog.HasTexture(GeneratedArtCatalog.YellowSucroseEnemyPath), "黄色蔗糖生成资源缺失");
            Require(GeneratedArtCatalog.HasTexture(GeneratedArtCatalog.BlueLactoseEnemyPath), "蓝色乳糖生成资源缺失");
            Require(GeneratedArtCatalog.HasTexture(GeneratedArtCatalog.MiniSugarEnemyPath), "小糖块生成资源缺失");
            Require(GeneratedArtCatalog.HasTexture(GeneratedArtCatalog.SugarChainEnemyPath), "糖链生成资源缺失");
            Require(GeneratedArtCatalog.HasTexture(GeneratedArtCatalog.DisguisedSugarEnemyPath), "伪装糖块生成资源缺失");
            Require(GeneratedArtCatalog.HasTexture(GeneratedArtCatalog.InsulinResistanceGiantEnemyPath), "Boss 生成资源缺失");
            Require(GeneratedArtCatalog.HasTexture(GeneratedArtCatalog.InsulinStormItemPath), "胰岛素风暴图标资源缺失");
            Require(GeneratedArtCatalog.HasTexture(GeneratedArtCatalog.FiberNetItemPath), "膳食纤维网图标资源缺失");
        }

        private static void RequireTowerAttackFrames(string prefix, string message)
        {
            for (int i = 1; i <= 4; i++)
            {
                Require(GeneratedArtCatalog.HasTexture($"{prefix}{i}"), $"{message}: {prefix}{i}");
            }
        }

        private static void Require(bool condition, string message)
        {
            if (!condition)
            {
                throw new InvalidOperationException(message);
            }
        }

        private static void RequireVectorNear(Vector2 expected, Vector2 actual, float tolerance, string message)
        {
            if (Vector2.Distance(expected, actual) > tolerance)
            {
                throw new InvalidOperationException($"{message}: actual {actual}, expected {expected}");
            }
        }

        private static void RequireRouteVisits(IReadOnlyList<Vector2> route, Vector2 expected, float tolerance, string message)
        {
            float bestDistance = float.MaxValue;
            foreach (Vector2 point in route)
            {
                bestDistance = Mathf.Min(bestDistance, Vector2.Distance(point, expected));
            }

            if (bestDistance > tolerance)
            {
                throw new InvalidOperationException($"{message}: closest {bestDistance}, expected near {expected}");
            }
        }

        private static float ClosestDistanceToRoutes(Vector2 point, IReadOnlyList<List<Vector2>> routes)
        {
            float bestDistance = float.MaxValue;
            foreach (IReadOnlyList<Vector2> route in routes)
            {
                for (int i = 1; i < route.Count; i++)
                {
                    bestDistance = Mathf.Min(bestDistance, DistanceToSegment(point, route[i - 1], route[i]));
                }
            }

            return bestDistance;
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
