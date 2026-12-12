using System;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using SugarDefense.Combat;
using SugarDefense.Core;
using SugarDefense.Data;
using UnityEngine;

namespace SugarDefense.Tests
{
    public class LevelOneLogicTests
    {
        [Test]
        public void LevelOneDefinition_MatchesPlayableSliceScope()
        {
            LevelDefinition level = LevelOneConfig.Create();

            Assert.AreEqual(1, level.Number);
            Assert.AreEqual("血管入口", level.DisplayName);
            Assert.AreEqual(10, level.StartingLives);
            Assert.AreEqual(80, level.StartingCoins);
            Assert.AreEqual(6, level.TowerSlots.Count);
            Assert.AreEqual(1, level.PathRoutes.Count);
            Assert.AreEqual(5, level.Waves.Count);
            Assert.AreEqual(3, level.Towers.Count);
            Assert.AreEqual(2, level.Items.Count);
            Assert.AreEqual(3, level.QuizQuestions.Count);
        }

        [Test]
        public void GameLevels_ProvideThreeProgressivePlayableStages()
        {
            var levels = GameLevels.CreateAll();

            Assert.AreEqual(3, levels.Count);
            Assert.AreEqual("血管入口", levels[0].DisplayName);
            Assert.AreEqual("毛细血管网", levels[1].DisplayName);
            Assert.AreEqual("胰岛素风暴", levels[2].DisplayName);

            Assert.AreEqual(1, levels[0].Number);
            Assert.AreEqual(2, levels[1].Number);
            Assert.AreEqual(3, levels[2].Number);

            Assert.AreEqual(8, levels[1].TowerSlots.Count);
            Assert.GreaterOrEqual(levels[1].PathRoutes.Count, 2);
            Assert.AreEqual(3, levels[1].QuizQuestions.Count);
            Assert.IsTrue(levels[1].Enemies.Exists(enemy => enemy.Kind == EnemyKind.RedFructose));
            Assert.IsTrue(levels[1].Enemies.Exists(enemy => enemy.Kind == EnemyKind.YellowSucrose));
            Assert.IsTrue(levels[1].Enemies.Exists(enemy => enemy.Kind == EnemyKind.BlueLactose));

            Assert.AreEqual(8, levels[2].TowerSlots.Count);
            Assert.GreaterOrEqual(levels[2].PathRoutes.Count, 2);
            Assert.AreEqual(3, levels[2].QuizQuestions.Count);
            Assert.IsTrue(levels[2].Enemies.Exists(enemy => enemy.Kind == EnemyKind.SugarChain));
            Assert.IsTrue(levels[2].Enemies.Exists(enemy => enemy.Kind == EnemyKind.DisguisedSugar));
            Assert.IsTrue(levels[2].Enemies.Exists(enemy => enemy.Kind == EnemyKind.InsulinResistanceGiant));
        }

        [Test]
        public void AdvancedEnemies_ExposeSplitAndBossShieldTraits()
        {
            var levelTwo = GameLevels.Create(2);
            EnemyDefinition lactose = levelTwo.GetEnemy(EnemyKind.BlueLactose);

            Assert.AreEqual(EnemyKind.MiniSugar, lactose.SplitEnemyKind);
            Assert.AreEqual(2, lactose.SplitCount);

            var levelThree = GameLevels.Create(3);
            EnemyDefinition boss = levelThree.GetEnemy(EnemyKind.InsulinResistanceGiant);

            Assert.AreEqual(3, boss.ShieldLayers);
            Assert.AreEqual(80f, boss.ShieldHealth, 0.001f);
            Assert.Less(boss.ShieldedDamageMultiplier, 1f);
        }

        [Test]
        public void BattleWallet_BuildUpgradeAndSell_UseExpectedEconomy()
        {
            LevelDefinition level = LevelOneConfig.Create();
            BattleWallet wallet = new BattleWallet(level.StartingCoins);
            TowerDefinition bitterMelon = level.GetTower(TowerKind.BitterMelon);

            Assert.IsTrue(wallet.TrySpend(bitterMelon.Cost));
            Assert.AreEqual(0, wallet.Coins);

            Assert.IsFalse(wallet.TrySpend(bitterMelon.Cost));
            Assert.IsFalse(wallet.TrySpend(level.GetTower(TowerKind.Insulin).Cost));
            Assert.IsFalse(wallet.TrySpend(bitterMelon.UpgradeCost));

            wallet.AddCoins(40);
            Assert.IsTrue(wallet.TrySpend(bitterMelon.UpgradeCost));
            Assert.AreEqual(0, wallet.Coins);
        }

        [Test]
        public void LevelOneTowerBalance_MakesBasicTowerLowerDamageThanInsulin()
        {
            LevelDefinition level = LevelOneConfig.Create();
            TowerDefinition bitterMelon = level.GetTower(TowerKind.BitterMelon);
            TowerDefinition insulin = level.GetTower(TowerKind.Insulin);

            Assert.Less(bitterMelon.DamageAtLevel(1, false), insulin.DamageAtLevel(1, false));
            Assert.Less(bitterMelon.DamageAtLevel(1, false) / bitterMelon.FireInterval, insulin.DamageAtLevel(1, false) / insulin.FireInterval);
        }

        [Test]
        public void LevelOneStartingCoins_AllowExactlyOneBasicTower()
        {
            LevelDefinition level = LevelOneConfig.Create();
            TowerDefinition bitterMelon = level.GetTower(TowerKind.BitterMelon);

            Assert.GreaterOrEqual(level.StartingCoins, bitterMelon.Cost);
            Assert.Less(level.StartingCoins, bitterMelon.Cost * 2);
            Assert.Less(level.StartingCoins, level.GetTower(TowerKind.Insulin).Cost);
            Assert.Less(level.StartingCoins, level.GetTower(TowerKind.Monitor).Cost);
        }

        [Test]
        public void LevelOnePath_TracksGeneratedVesselCenterline()
        {
            LevelDefinition level = LevelOneConfig.Create();

            Assert.GreaterOrEqual(level.PathPoints.Count, 18);
            AssertVectorNear(new Vector2(-8.67f, -3.98f), level.PathPoints[0], 0.18f);
            AssertRouteVisits(level.PathPoints, new Vector2(-4.60f, -1.52f), 0.18f);
            AssertRouteVisits(level.PathPoints, new Vector2(3.50f, 0.39f), 0.22f);
            AssertRouteVisits(level.PathPoints, new Vector2(5.87f, 3.48f), 0.22f);
            AssertVectorNear(new Vector2(8.40f, 4.07f), level.PathPoints[level.PathPoints.Count - 1], 0.22f);
        }

        [Test]
        public void LevelOneTowerSlots_AlignWithGeneratedMapPads()
        {
            LevelDefinition level = LevelOneConfig.Create();
            Vector2[] expectedSlots =
            {
                new Vector2(-4.58f, -3.44f),
                new Vector2(-4.58f, 0.26f),
                new Vector2(0.53f, 0.16f),
                new Vector2(1.85f, 3.46f),
                new Vector2(6.14f, 0.17f),
                new Vector2(7.27f, 2.57f)
            };

            Assert.AreEqual(expectedSlots.Length, level.TowerSlots.Count);
            for (int i = 0; i < expectedSlots.Length; i++)
            {
                AssertVectorNear(expectedSlots[i], level.TowerSlots[i], 0.14f);
            }
        }

        [Test]
        public void AdvancedLevelRoutes_UseDenseWaypointsForFluidEnemyMovement()
        {
            foreach (LevelDefinition level in GameLevels.CreateAll())
            {
                foreach (IReadOnlyList<Vector2> route in level.PathRoutes)
                {
                    Assert.GreaterOrEqual(
                        route.Count,
                        30,
                        $"{level.DisplayName} routes should be sampled densely enough that enemies glide along vessels instead of snapping between long straight cuts.");
                    AssertMaxSegmentDistance(route, 0.38f);
                }
            }
        }

        [Test]
        public void LevelTwoTowerSlots_AlignWithCurrentGeneratedMapPads()
        {
            LevelDefinition level = GameLevels.Create(2);
            Vector2[] expectedSlots =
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

            Assert.AreEqual(expectedSlots.Length, level.TowerSlots.Count);
            for (int i = 0; i < expectedSlots.Length; i++)
            {
                AssertVectorNear(expectedSlots[i], level.TowerSlots[i], 0.18f);
            }
        }

        [Test]
        public void LevelTwoRoutes_TrackAnnotatedBranchingVessels()
        {
            LevelDefinition level = GameLevels.Create(2);

            Assert.AreEqual(2, level.PathRoutes.Count);
            AssertVectorNear(new Vector2(-8.80f, -4.60f), level.PathRoutes[0][0], 0.22f);
            AssertVectorNear(new Vector2(-8.80f, -4.60f), level.PathRoutes[1][0], 0.22f);
            AssertRouteVisits(level.PathRoutes[0], new Vector2(2.23f, 1.00f), 0.35f);
            AssertRouteVisits(level.PathRoutes[0], new Vector2(5.57f, 3.69f), 0.42f);
            AssertVectorNear(new Vector2(8.65f, 4.60f), level.PathRoutes[0][level.PathRoutes[0].Count - 1], 0.30f);
            AssertRouteVisits(level.PathRoutes[1], new Vector2(4.07f, -2.21f), 0.42f);
            AssertRouteVisits(level.PathRoutes[1], new Vector2(5.88f, -3.88f), 0.42f);
            AssertVectorNear(new Vector2(8.62f, -4.41f), level.PathRoutes[1][level.PathRoutes[1].Count - 1], 0.30f);
        }

        [Test]
        public void LevelThreeRoutes_TrackCurrentGeneratedMapVessels()
        {
            LevelDefinition level = GameLevels.Create(3);

            Assert.GreaterOrEqual(level.PathRoutes.Count, 2);
            AssertRouteVisits(level.PathRoutes[0], new Vector2(-6.12f, 2.42f), 0.48f);
            AssertRouteVisits(level.PathRoutes[0], new Vector2(5.17f, 3.50f), 0.55f);
            AssertRouteVisits(level.PathRoutes[1], new Vector2(-4.23f, -0.64f), 0.45f);
            AssertRouteVisits(level.PathRoutes[1], new Vector2(1.62f, 1.09f), 0.55f);
            AssertVectorNear(new Vector2(9.01f, 4.94f), level.PathRoutes[0][level.PathRoutes[0].Count - 1], 0.30f);
            AssertVectorNear(new Vector2(9.01f, 4.94f), level.PathRoutes[1][level.PathRoutes[1].Count - 1], 0.30f);
        }

        [Test]
        public void AdvancedLevelTowerSlots_StayClearOfEnemyRouteCenterlines()
        {
            const float minimumTowerRouteClearance = 0.92f;

            foreach (LevelDefinition level in GameLevels.CreateAll())
            {
                for (int slotIndex = 0; slotIndex < level.TowerSlots.Count; slotIndex++)
                {
                    float distance = ClosestDistanceToRoutes(level.TowerSlots[slotIndex], level.PathRoutes);
                    Assert.GreaterOrEqual(
                        distance,
                        minimumTowerRouteClearance,
                        $"{level.DisplayName} tower slot {slotIndex + 1} is only {distance:F2} world units from a route centerline.");
                }
            }
        }

        [Test]
        public void RuntimeObjectCleanup_RemovesStaleScreenAndWorldObjects()
        {
            GameObject rootObject = new GameObject("RuntimeCleanupRoot");
            GameObject childA = new GameObject("OldMenuPanel");
            GameObject childB = new GameObject("OldBattlePanel");

            try
            {
                childA.transform.SetParent(rootObject.transform, false);
                childB.transform.SetParent(rootObject.transform, false);

                Type cleanupType = Type.GetType("SugarDefense.Core.RuntimeObjectCleanup, SugarDefense");
                Assert.IsNotNull(
                    cleanupType,
                    "Screen changes should use a shared cleanup helper so stale menu/world objects cannot keep intercepting placement input.");

                MethodInfo clearChildren = cleanupType.GetMethod("ClearChildren", BindingFlags.Public | BindingFlags.Static);
                Assert.IsNotNull(clearChildren);

                clearChildren.Invoke(null, new object[] { rootObject.transform });

                Assert.AreEqual(0, rootObject.transform.childCount);
                Assert.IsTrue(childA == null || !childA.activeSelf);
                Assert.IsTrue(childB == null || !childB.activeSelf);
            }
            finally
            {
                if (rootObject != null)
                {
                    UnityEngine.Object.DestroyImmediate(rootObject);
                }
            }
        }

        [Test]
        public void GameplayPathGuide_IsDisabledSoMonsterRoutesAreNotOverlayed()
        {
            FieldInfo guideField = typeof(SugarDefenseGame).GetField(
                "ShowGameplayPathGuide",
                BindingFlags.NonPublic | BindingFlags.Static);
            Assert.IsNotNull(guideField, "SugarDefenseGame should keep a single switch for route guide visibility.");

            Assert.IsFalse(
                (bool)guideField.GetValue(null),
                "Monster routes should stay embedded in the map art instead of being shown as explicit guide overlays.");
        }

        [Test]
        public void FinalLevelQuiz_DoesNotOfferPostQuizReward()
        {
            MethodInfo shouldOfferReward = typeof(SugarDefenseGame).GetMethod(
                "ShouldOfferPostQuizReward",
                BindingFlags.NonPublic | BindingFlags.Static);
            Assert.IsNotNull(
                shouldOfferReward,
                "Quiz completion should centralize whether a cleared level still needs a post-quiz reward choice.");

            Assert.IsTrue((bool)shouldOfferReward.Invoke(null, new object[] { 1, 3 }));
            Assert.IsTrue((bool)shouldOfferReward.Invoke(null, new object[] { 2, 3 }));
            Assert.IsFalse(
                (bool)shouldOfferReward.Invoke(null, new object[] { 3, 3 }),
                "The third and final level should show the quiz result directly instead of offering upgrade rewards.");
        }

        [Test]
        public void RouteSpawnPlanner_RotatesAutomaticRoutesByWaveNumber()
        {
            Type plannerType = Type.GetType("SugarDefense.Core.RouteSpawnPlanner, SugarDefense");
            Assert.IsNotNull(plannerType, "Multi-route levels should rotate the automatic spawn start route between waves.");

            MethodInfo choose = plannerType.GetMethod("ChooseRouteIndex", BindingFlags.Public | BindingFlags.Static);
            Assert.IsNotNull(choose);

            WaveDefinition firstWave = new WaveDefinition(1, EnemyKind.WhiteSugar, 7, 1f, 0f);
            WaveDefinition secondWave = new WaveDefinition(2, EnemyKind.WhiteSugar, 5, 1f, 0f);
            WaveDefinition thirdWave = new WaveDefinition(3, EnemyKind.WhiteSugar, 5, 1f, 0f);

            Assert.AreEqual(0, (int)choose.Invoke(null, new object[] { firstWave, 0, 3 }));
            Assert.AreEqual(1, (int)choose.Invoke(null, new object[] { firstWave, 1, 3 }));
            Assert.AreEqual(2, (int)choose.Invoke(null, new object[] { firstWave, 2, 3 }));
            Assert.AreEqual(1, (int)choose.Invoke(null, new object[] { secondWave, 0, 3 }));
            Assert.AreEqual(2, (int)choose.Invoke(null, new object[] { thirdWave, 0, 3 }));
        }

        [Test]
        public void RouteSpawnPlanner_RespectsPinnedWaveRoute()
        {
            Type plannerType = Type.GetType("SugarDefense.Core.RouteSpawnPlanner, SugarDefense");
            Assert.IsNotNull(plannerType);

            MethodInfo choose = plannerType.GetMethod("ChooseRouteIndex", BindingFlags.Public | BindingFlags.Static);
            Assert.IsNotNull(choose);

            WaveDefinition bossWave = new WaveDefinition(7, EnemyKind.InsulinResistanceGiant, 1, 1f, 0f, 0);

            Assert.AreEqual(0, (int)choose.Invoke(null, new object[] { bossWave, 0, 3 }));
            Assert.AreEqual(0, (int)choose.Invoke(null, new object[] { bossWave, 4, 3 }));
        }

        [Test]
        public void TowerPlacementPlanner_PrefersHighCoverageSlotForAutomaticBuilds()
        {
            Type plannerType = Type.GetType("SugarDefense.Core.TowerPlacementPlanner, SugarDefense");
            Assert.IsNotNull(plannerType, "Automatic tower placement should choose a strong route-coverage slot instead of the first empty slot.");

            MethodInfo choose = plannerType.GetMethod("ChooseBestSlotIndex", BindingFlags.Public | BindingFlags.Static);
            Assert.IsNotNull(choose);

            LevelDefinition levelTwo = GameLevels.Create(2);
            TowerDefinition bitterMelon = levelTwo.GetTower(TowerKind.BitterMelon);
            bool[] emptySlots = new bool[levelTwo.TowerSlots.Count];

            int selectedIndex = (int)choose.Invoke(null, new object[] { levelTwo.TowerSlots, levelTwo.PathRoutes, bitterMelon.Range, emptySlots });

            Assert.AreEqual(4, selectedIndex, "Second level auto-build should start near the fork where one tower covers the most route.");
        }

        [Test]
        public void TowerPlacementPlanner_SkipsOccupiedRecommendedSlot()
        {
            Type plannerType = Type.GetType("SugarDefense.Core.TowerPlacementPlanner, SugarDefense");
            Assert.IsNotNull(plannerType);

            MethodInfo choose = plannerType.GetMethod("ChooseBestSlotIndex", BindingFlags.Public | BindingFlags.Static);
            Assert.IsNotNull(choose);

            LevelDefinition levelTwo = GameLevels.Create(2);
            TowerDefinition bitterMelon = levelTwo.GetTower(TowerKind.BitterMelon);
            bool[] occupiedSlots = new bool[levelTwo.TowerSlots.Count];
            occupiedSlots[4] = true;

            int selectedIndex = (int)choose.Invoke(null, new object[] { levelTwo.TowerSlots, levelTwo.PathRoutes, bitterMelon.Range, occupiedSlots });

            Assert.AreNotEqual(4, selectedIndex);
            Assert.AreEqual(5, selectedIndex, "When the strongest fork slot is taken, auto-build should choose the next best coverage slot.");
        }

        [Test]
        public void TowerSlotController_UsesForgivingInteractionCollider()
        {
            GameObject slotObject = new GameObject("ForgivingTowerSlotTest");

            try
            {
                TowerSlotController slot = slotObject.AddComponent<TowerSlotController>();
                slot.Initialize(0);

                CircleCollider2D collider = slotObject.GetComponent<CircleCollider2D>();
                Assert.IsNotNull(collider, "Tower placement pads need a collider for direct mouse placement.");
                Assert.GreaterOrEqual(
                    collider.radius,
                    0.74f,
                    "The clickable placement area should cover the whole visible pad, not just the small center.");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(slotObject);
            }
        }

        [Test]
        public void TowerSlotHitResolver_SelectsNearestSlotInsideForgivingRadius()
        {
            Type resolverType = Type.GetType("SugarDefense.Combat.TowerSlotHitResolver, SugarDefense");
            Assert.IsNotNull(resolverType, "World clicks should use a forgiving nearest-slot resolver instead of relying only on exact collider hits.");

            FieldInfo radiusField = resolverType.GetField("ForgivingClickRadius", BindingFlags.Public | BindingFlags.Static);
            Assert.IsNotNull(radiusField);
            Assert.LessOrEqual(
                (float)radiusField.GetValue(null),
                0.92f,
                "The fallback click radius should stay inside the tower-route clearance budget so clicking the vessel does not accidentally build.");

            MethodInfo tryFind = resolverType.GetMethod("TryFindNearestSlotIndex", BindingFlags.Public | BindingFlags.Static);
            Assert.IsNotNull(tryFind);

            var slots = new List<Vector2>
            {
                new Vector2(-1.5f, 0f),
                new Vector2(1.5f, 0f),
                new Vector2(4.0f, 0f)
            };

            object[] nearArgs = { slots, new Vector2(1.95f, 0.28f), 0.9f, -1 };
            bool foundNear = (bool)tryFind.Invoke(null, nearArgs);
            Assert.IsTrue(foundNear, "A click near the visible pad should still resolve to that tower slot.");
            Assert.AreEqual(1, (int)nearArgs[3]);

            object[] farArgs = { slots, new Vector2(2.75f, 0.95f), 0.9f, -1 };
            bool foundFar = (bool)tryFind.Invoke(null, farArgs);
            Assert.IsFalse(foundFar, "Clicks between pads should not accidentally build a tower.");
            Assert.AreEqual(-1, (int)farArgs[3]);
        }

        [Test]
        public void TowerSlotHitResolver_ExposesPreviewRadiusForNearestSlotFeedback()
        {
            FieldInfo previewRadius = typeof(TowerSlotHitResolver).GetField(
                "PreviewRadius",
                BindingFlags.Public | BindingFlags.Static);
            Assert.IsNotNull(
                previewRadius,
                "Placement preview should use the same forgiving nearest-slot intent as click placement.");

            float radius = (float)previewRadius.GetValue(null);
            Assert.GreaterOrEqual(radius, TowerSlotController.InteractionRadius);
            Assert.LessOrEqual(radius, TowerSlotHitResolver.ForgivingClickRadius);
        }

        [Test]
        public void TowerSlotController_AllowsProgrammaticPlacementPreview()
        {
            GameObject slotObject = new GameObject("ProgrammaticPlacementPreviewSlot");

            try
            {
                TowerSlotController slot = slotObject.AddComponent<TowerSlotController>();
                slot.Initialize(0);

                MethodInfo setPreview = typeof(TowerSlotController).GetMethod(
                    "SetPlacementPreview",
                    BindingFlags.Public | BindingFlags.Instance);
                Assert.IsNotNull(
                    setPreview,
                    "World pointer fallback needs to highlight the nearest slot even when the mouse is not exactly over its collider.");

                setPreview.Invoke(slot, new object[] { true });
                Assert.Greater(slotObject.transform.localScale.x, 1f);

                setPreview.Invoke(slot, new object[] { false });
                Assert.AreEqual(1f, slotObject.transform.localScale.x, 0.001f);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(slotObject);
            }
        }

        [Test]
        public void EnemyPathStepper_CarriesLeftoverDistanceAcrossDenseWaypoints()
        {
            Type stepperType = Type.GetType("SugarDefense.Combat.EnemyPathStepper, SugarDefense");
            Assert.IsNotNull(stepperType, "Enemy movement should consume the full frame distance across dense route samples.");

            MethodInfo advance = stepperType.GetMethod("Advance", BindingFlags.Public | BindingFlags.Static);
            Assert.IsNotNull(advance);

            var route = new List<Vector2>
            {
                new Vector2(0f, 0f),
                new Vector2(0.2f, 0f),
                new Vector2(0.4f, 0f),
                new Vector2(0.6f, 0f),
                new Vector2(1.0f, 0f)
            };

            object[] args = { route, Vector2.zero, 1, 0.65f, Vector2.zero, -1 };
            bool reachedEnd = (bool)advance.Invoke(null, args);

            Assert.IsFalse(reachedEnd);
            AssertVectorNear(new Vector2(0.65f, 0f), (Vector2)args[4], 0.001f);
            Assert.AreEqual(4, (int)args[5], "After crossing several dense samples, the next target should be the first unconsumed point.");
        }

        [Test]
        public void BattleSpeedController_RestoresPreviousSpeedAfterPause()
        {
            var speed = new BattleSpeedController();

            Assert.AreEqual(2f, speed.ToggleSpeed(), 0.001f);
            Assert.AreEqual(0f, speed.TogglePause(), 0.001f);
            Assert.AreEqual(
                2f,
                speed.TogglePause(),
                0.001f,
                "Unpausing should restore the battle speed the player used before pausing.");
        }

        [Test]
        public void BattleSpeedController_ChangingSpeedWhilePausedKeepsBattlePaused()
        {
            var speed = new BattleSpeedController();

            Assert.AreEqual(0f, speed.TogglePause(), 0.001f);
            Assert.AreEqual(
                0f,
                speed.ToggleSpeed(),
                0.001f,
                "Changing speed while paused should update the resume speed without secretly resuming the battle.");
            Assert.AreEqual(2f, speed.TogglePause(), 0.001f);
        }

        [Test]
        public void QuizProgress_RecordsCorrectAnswersAndRewardChoice()
        {
            QuizProgress quiz = new QuizProgress(totalQuestions: 3);

            quiz.RecordAnswer(true);
            quiz.RecordAnswer(false);
            quiz.RecordAnswer(true);
            quiz.ChooseReward(RewardKind.TowerEnhancement);

            Assert.AreEqual(2, quiz.CorrectAnswers);
            Assert.AreEqual(3, quiz.AnsweredQuestions);
            Assert.AreEqual(0.666f, quiz.Accuracy, 0.001f);
            Assert.AreEqual(RewardKind.TowerEnhancement, quiz.SelectedReward);
        }

        [Test]
        public void ItemInventory_UsesStockOnlyWhenAvailable()
        {
            ItemInventory inventory = new ItemInventory();
            inventory.SetStock(ItemKind.InsulinStorm, 1);

            Assert.IsTrue(inventory.TryUse(ItemKind.InsulinStorm));
            Assert.IsFalse(inventory.TryUse(ItemKind.InsulinStorm));
            Assert.AreEqual(0, inventory.GetStock(ItemKind.InsulinStorm));
        }

        [Test]
        public void GeneratedVisualAssets_AreAvailableThroughResources()
        {
            Assert.IsTrue(GeneratedArtCatalog.HasTexture(GeneratedArtCatalog.LevelOneMapPath));
            Assert.IsTrue(GeneratedArtCatalog.HasTexture(GeneratedArtCatalog.BitterMelonTowerPath));
            Assert.IsTrue(GeneratedArtCatalog.HasTexture(GeneratedArtCatalog.InsulinTowerPath));
            Assert.IsTrue(GeneratedArtCatalog.HasTexture(GeneratedArtCatalog.MonitorTowerPath));
            AssertTowerAttackFramesAvailable(GeneratedArtCatalog.BitterMelonTowerAttackPrefix);
            AssertTowerAttackFramesAvailable(GeneratedArtCatalog.InsulinTowerAttackPrefix);
            AssertTowerAttackFramesAvailable(GeneratedArtCatalog.MonitorTowerAttackPrefix);
            AssertTowerAttackFramesAvailable(GeneratedArtCatalog.BitterMelonTowerHeadAttackPrefix);
            AssertTowerAttackFramesAvailable(GeneratedArtCatalog.InsulinTowerHeadAttackPrefix);
            AssertTowerAttackFramesAvailable(GeneratedArtCatalog.MonitorTowerHeadAttackPrefix);
            Assert.IsTrue(GeneratedArtCatalog.HasTexture(GeneratedArtCatalog.WhiteSugarEnemyPath));
            Assert.IsTrue(GeneratedArtCatalog.HasTexture(GeneratedArtCatalog.RedFructoseEnemyPath));
            Assert.IsTrue(GeneratedArtCatalog.HasTexture(GeneratedArtCatalog.YellowSucroseEnemyPath));
            Assert.IsTrue(GeneratedArtCatalog.HasTexture(GeneratedArtCatalog.BlueLactoseEnemyPath));
            Assert.IsTrue(GeneratedArtCatalog.HasTexture(GeneratedArtCatalog.MiniSugarEnemyPath));
            Assert.IsTrue(GeneratedArtCatalog.HasTexture(GeneratedArtCatalog.SugarChainEnemyPath));
            Assert.IsTrue(GeneratedArtCatalog.HasTexture(GeneratedArtCatalog.DisguisedSugarEnemyPath));
            Assert.IsTrue(GeneratedArtCatalog.HasTexture(GeneratedArtCatalog.InsulinResistanceGiantEnemyPath));
            Assert.IsTrue(GeneratedArtCatalog.HasTexture(GeneratedArtCatalog.InsulinStormItemPath));
            Assert.IsTrue(GeneratedArtCatalog.HasTexture(GeneratedArtCatalog.FiberNetItemPath));
        }

        [Test]
        public void GeneratedTowerAttackAnimations_ProvideFourFramesPerTower()
        {
            Assert.AreEqual(4, GeneratedArtCatalog.TowerAttackFrames(TowerKind.BitterMelon).Length);
            Assert.AreEqual(4, GeneratedArtCatalog.TowerAttackFrames(TowerKind.Insulin).Length);
            Assert.AreEqual(4, GeneratedArtCatalog.TowerAttackFrames(TowerKind.Monitor).Length);
        }

        [Test]
        public void GeneratedTowerHeadAttackAnimations_ProvideSeparateTurretFrames()
        {
            MethodInfo headFramesMethod = typeof(GeneratedArtCatalog).GetMethod(
                "TowerHeadAttackFrames",
                BindingFlags.Public | BindingFlags.Static);
            Assert.IsNotNull(
                headFramesMethod,
                "Generated tower attack art should provide turret/head-only frames so the fixed base does not animate.");

            Assert.AreEqual(4, ((Sprite[])headFramesMethod.Invoke(null, new object[] { TowerKind.BitterMelon })).Length);
            Assert.AreEqual(4, ((Sprite[])headFramesMethod.Invoke(null, new object[] { TowerKind.Insulin })).Length);
            Assert.AreEqual(4, ((Sprite[])headFramesMethod.Invoke(null, new object[] { TowerKind.Monitor })).Length);
        }

        [Test]
        public void TowerSlotController_ExposesHoverEventsForRangePreview()
        {
            Assert.IsNotNull(typeof(TowerSlotController).GetEvent("PointerEntered"), "Tower slots should tell the game when a slot is hovered.");
            Assert.IsNotNull(typeof(TowerSlotController).GetEvent("PointerExited"), "Tower slots should tell the game when range preview should hide.");
        }

        [Test]
        public void RangePreviewStyle_UsesTowerRangeAsWorldDiameter()
        {
            TowerDefinition tower = LevelOneConfig.Create().GetTower(TowerKind.BitterMelon);
            Type styleType = Type.GetType("SugarDefense.Combat.RangePreviewStyle, SugarDefense");
            Assert.IsNotNull(styleType, "RangePreviewStyle should centralize tower range preview visuals.");

            MethodInfo forTower = styleType.GetMethod("ForTower", BindingFlags.Public | BindingFlags.Static);
            Assert.IsNotNull(forTower, "RangePreviewStyle needs a public static ForTower method.");

            object style = forTower.Invoke(null, new object[] { tower });
            PropertyInfo diameterProperty = style.GetType().GetProperty("Diameter");
            PropertyInfo fillColorProperty = style.GetType().GetProperty("FillColor");
            PropertyInfo ringColorProperty = style.GetType().GetProperty("RingColor");

            Assert.IsNotNull(diameterProperty);
            Assert.IsNotNull(fillColorProperty);
            Assert.IsNotNull(ringColorProperty);

            float diameter = (float)diameterProperty.GetValue(style);
            Color fillColor = (Color)fillColorProperty.GetValue(style);
            Color ringColor = (Color)ringColorProperty.GetValue(style);

            Assert.AreEqual(tower.Range * 2f, diameter, 0.001f);
            Assert.AreEqual(tower.PrimaryColor.r, ringColor.r, 0.001f);
            Assert.AreEqual(tower.PrimaryColor.g, ringColor.g, 0.001f);
            Assert.AreEqual(tower.PrimaryColor.b, ringColor.b, 0.001f);
            Assert.LessOrEqual(fillColor.a, 0.14f);
            Assert.Greater(ringColor.a, fillColor.a);
        }

        [Test]
        public void TowerVisualAnchor_CompensatesGeneratedSpriteMassTowardPadCenter()
        {
            Type anchorType = Type.GetType("SugarDefense.Combat.TowerVisualAnchor, SugarDefense");
            Assert.IsNotNull(anchorType, "Generated tower sprites need visual anchor offsets so they sit centered on map pads.");

            MethodInfo forTower = anchorType.GetMethod("ForTower", BindingFlags.Public | BindingFlags.Static);
            Assert.IsNotNull(forTower);

            Vector3 bitterMelonOffset = (Vector3)forTower.Invoke(null, new object[] { TowerKind.BitterMelon });
            Vector3 insulinOffset = (Vector3)forTower.Invoke(null, new object[] { TowerKind.Insulin });
            Vector3 monitorOffset = (Vector3)forTower.Invoke(null, new object[] { TowerKind.Monitor });

            Assert.Greater(bitterMelonOffset.y, 0.05f);
            Assert.Greater(insulinOffset.y, 0.05f);
            Assert.Greater(monitorOffset.y, 0.02f);
            Assert.AreEqual(0f, bitterMelonOffset.z, 0.001f);

            MethodInfo scaleForTower = anchorType.GetMethod("ScaleForTower", BindingFlags.Public | BindingFlags.Static);
            Assert.IsNotNull(scaleForTower, "Generated towers need per-kind scale so visible bodies match map pads.");

            float bitterMelonScale = (float)scaleForTower.Invoke(null, new object[] { TowerKind.BitterMelon });
            float insulinScale = (float)scaleForTower.Invoke(null, new object[] { TowerKind.Insulin });
            float monitorScale = (float)scaleForTower.Invoke(null, new object[] { TowerKind.Monitor });

            Assert.GreaterOrEqual(bitterMelonScale, 1.35f);
            Assert.GreaterOrEqual(insulinScale, 1.55f);
            Assert.GreaterOrEqual(monitorScale, 1.35f);
        }

        [Test]
        public void GeneratedTowerVisuals_RotateMuzzleTowardMovingTarget()
        {
            GameObject towerObject = new GameObject("GeneratedTowerAimTest");
            GameObject enemyObject = new GameObject("GeneratedTowerAimEnemy");

            try
            {
                LevelDefinition level = LevelOneConfig.Create();
                TowerController tower = towerObject.AddComponent<TowerController>();
                EnemyController enemy = enemyObject.AddComponent<EnemyController>();
                tower.Initialize(level.GetTower(TowerKind.BitterMelon), new List<EnemyController> { enemy }, false);

                MethodInfo update = typeof(TowerController).GetMethod("Update", BindingFlags.Instance | BindingFlags.NonPublic);
                FieldInfo headField = typeof(TowerController).GetField("head", BindingFlags.Instance | BindingFlags.NonPublic);
                Assert.IsNotNull(update);
                Assert.IsNotNull(headField);

                enemyObject.transform.position = new Vector3(2f, 0f, 0f);
                update.Invoke(tower, null);
                Transform head = (Transform)headField.GetValue(tower);
                float rightAngle = head.localEulerAngles.z;

                enemyObject.transform.position = new Vector3(0f, 2f, 0f);
                update.Invoke(tower, null);
                float upAngle = head.localEulerAngles.z;

                Assert.Greater(
                    Mathf.Abs(Mathf.DeltaAngle(rightAngle, upAngle)),
                    45f,
                    "Generated tower muzzle should visibly turn when the target moves around the tower.");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(enemyObject);
                UnityEngine.Object.DestroyImmediate(towerObject);
            }
        }

        [Test]
        public void GeneratedTowerVisuals_FlipHeadTowardLeftTargetsWithoutTurningUpsideDown()
        {
            GameObject towerObject = new GameObject("GeneratedTowerLeftAimTest");
            GameObject enemyObject = new GameObject("GeneratedTowerLeftAimEnemy");

            try
            {
                LevelDefinition level = LevelOneConfig.Create();
                TowerController tower = towerObject.AddComponent<TowerController>();
                EnemyController enemy = enemyObject.AddComponent<EnemyController>();
                tower.Initialize(level.GetTower(TowerKind.BitterMelon), new List<EnemyController> { enemy }, false);

                MethodInfo update = typeof(TowerController).GetMethod("Update", BindingFlags.Instance | BindingFlags.NonPublic);
                FieldInfo headRendererField = typeof(TowerController).GetField("headRenderer", BindingFlags.Instance | BindingFlags.NonPublic);
                FieldInfo headField = typeof(TowerController).GetField("head", BindingFlags.Instance | BindingFlags.NonPublic);
                Assert.IsNotNull(update);
                Assert.IsNotNull(headRendererField);
                Assert.IsNotNull(headField);

                enemyObject.transform.position = new Vector3(-2f, 0f, 0f);
                update.Invoke(tower, null);

                SpriteRenderer headRenderer = (SpriteRenderer)headRendererField.GetValue(tower);
                Transform head = (Transform)headField.GetValue(tower);

                Assert.IsTrue(headRenderer.flipX, "Left-side targets should mirror the head sprite instead of rotating it upside down.");
                Assert.LessOrEqual(
                    Mathf.Abs(Mathf.DeltaAngle(0f, head.localEulerAngles.z)),
                    1f,
                    "When mirrored toward a directly-left target, the turret art should stay upright on the pad.");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(enemyObject);
                UnityEngine.Object.DestroyImmediate(towerObject);
            }
        }

        [Test]
        public void GeneratedTowerVisuals_ScaleSplitHeadToMatchFixedBase()
        {
            GameObject towerObject = new GameObject("GeneratedTowerHeadScaleTest");

            try
            {
                LevelDefinition level = LevelOneConfig.Create();
                TowerController tower = towerObject.AddComponent<TowerController>();
                tower.Initialize(level.GetTower(TowerKind.BitterMelon), new List<EnemyController>(), false);

                Transform head = towerObject.transform.Find("Head");
                Assert.IsNotNull(head);
                Assert.GreaterOrEqual(
                    head.localScale.x,
                    1.55f,
                    "Split head art should fill the fixed circular pad instead of shrinking to a tiny sprite.");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(towerObject);
            }
        }

        [Test]
        public void GeneratedTowerVisuals_KeepBaseStillWhileHeadAims()
        {
            GameObject towerObject = new GameObject("GeneratedTowerBaseStillTest");
            GameObject enemyObject = new GameObject("GeneratedTowerBaseStillEnemy");

            try
            {
                LevelDefinition level = LevelOneConfig.Create();
                TowerController tower = towerObject.AddComponent<TowerController>();
                EnemyController enemy = enemyObject.AddComponent<EnemyController>();
                tower.Initialize(level.GetTower(TowerKind.BitterMelon), new List<EnemyController> { enemy }, false);

                Transform basePlate = towerObject.transform.Find("BasePlate");
                Assert.IsNotNull(
                    basePlate,
                    "Generated tower visuals need a fixed BasePlate separate from the rotating Head.");

                MethodInfo update = typeof(TowerController).GetMethod("Update", BindingFlags.Instance | BindingFlags.NonPublic);
                FieldInfo headField = typeof(TowerController).GetField("head", BindingFlags.Instance | BindingFlags.NonPublic);
                Assert.IsNotNull(update);
                Assert.IsNotNull(headField);

                Quaternion startingBaseRotation = basePlate.localRotation;
                Transform head = (Transform)headField.GetValue(tower);

                enemyObject.transform.position = new Vector3(2f, 0f, 0f);
                update.Invoke(tower, null);
                float rightAngle = head.localEulerAngles.z;

                enemyObject.transform.position = new Vector3(0f, 2f, 0f);
                update.Invoke(tower, null);
                float upAngle = head.localEulerAngles.z;

                Assert.AreEqual(startingBaseRotation.eulerAngles.z, basePlate.localEulerAngles.z, 0.001f);
                Assert.Greater(
                    Mathf.Abs(Mathf.DeltaAngle(rightAngle, upAngle)),
                    45f,
                    "Only the turret head should rotate toward the moving target.");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(enemyObject);
                UnityEngine.Object.DestroyImmediate(towerObject);
            }
        }

        [Test]
        public void SugarDefenseAudio_ExposesCoreSfxContract()
        {
            Type sfxType = Type.GetType("SugarDefense.Audio.SugarDefenseSfx, SugarDefense");
            Type bgmType = Type.GetType("SugarDefense.Audio.SugarDefenseBgm, SugarDefense");
            Type audioType = Type.GetType("SugarDefense.Audio.SugarDefenseAudio, SugarDefense");

            Assert.IsNotNull(sfxType, "Core audio events should be represented by a public SugarDefenseSfx enum.");
            Assert.IsNotNull(bgmType, "Background music tracks should be represented by a public SugarDefenseBgm enum.");
            Assert.IsNotNull(audioType, "A lightweight SugarDefenseAudio runtime service should expose SFX playback.");

            string[] expectedNames =
            {
                "UiClick",
                "TowerBuild",
                "TowerUpgrade",
                "BitterMelonFire",
                "InsulinFire",
                "MonitorFire",
                "ProjectileHit",
                "EnemyDestroyed",
                "InsulinStorm",
                "FiberNet"
            };

            CollectionAssert.AreEquivalent(expectedNames, Enum.GetNames(sfxType));
            CollectionAssert.AreEquivalent(new[] { "MainTheme" }, Enum.GetNames(bgmType));
            Assert.IsNotNull(audioType.GetMethod("Play", BindingFlags.Public | BindingFlags.Static));
            Assert.IsNotNull(audioType.GetMethod("SetSfxVolume", BindingFlags.Public | BindingFlags.Static));
            Assert.IsNotNull(audioType.GetMethod("SetMusicVolume", BindingFlags.Public | BindingFlags.Static));
            Assert.IsNotNull(audioType.GetMethod("PlayBackgroundMusic", BindingFlags.Public | BindingFlags.Static));
            Assert.IsNotNull(audioType.GetMethod("StopBackgroundMusic", BindingFlags.Public | BindingFlags.Static));
            Assert.IsNotNull(audioType.GetMethod("PlayTowerFire", BindingFlags.Public | BindingFlags.Static));
            Assert.IsNotNull(audioType.GetMethod(
                "ResourcePathFor",
                BindingFlags.Public | BindingFlags.Static,
                null,
                new[] { sfxType },
                null));
            Assert.IsNotNull(audioType.GetMethod(
                "ResourcePathFor",
                BindingFlags.Public | BindingFlags.Static,
                null,
                new[] { bgmType },
                null));
        }

        [Test]
        public void SugarDefenseAudio_MapsBackgroundMusicToStableResourcePath()
        {
            Type bgmType = Type.GetType("SugarDefense.Audio.SugarDefenseBgm, SugarDefense");
            Type audioType = Type.GetType("SugarDefense.Audio.SugarDefenseAudio, SugarDefense");
            Assert.IsNotNull(bgmType);
            Assert.IsNotNull(audioType);

            MethodInfo resourcePathFor = audioType.GetMethod(
                "ResourcePathFor",
                BindingFlags.Public | BindingFlags.Static,
                null,
                new[] { bgmType },
                null);
            Assert.IsNotNull(resourcePathFor);

            object mainTheme = Enum.Parse(bgmType, "MainTheme");
            string path = (string)resourcePathFor.Invoke(null, new[] { mainTheme });
            Assert.AreEqual("SugarDefense/Audio/Bgm/generated-sound-1", path);
        }

        [Test]
        public void SugarDefenseAudio_MapsEveryCoreSfxToStableResourcePath()
        {
            Type sfxType = Type.GetType("SugarDefense.Audio.SugarDefenseSfx, SugarDefense");
            Type audioType = Type.GetType("SugarDefense.Audio.SugarDefenseAudio, SugarDefense");
            Assert.IsNotNull(sfxType);
            Assert.IsNotNull(audioType);

            MethodInfo resourcePathFor = audioType.GetMethod(
                "ResourcePathFor",
                BindingFlags.Public | BindingFlags.Static,
                null,
                new[] { sfxType },
                null);
            Assert.IsNotNull(resourcePathFor);

            var expectedPaths = new Dictionary<string, string>
            {
                { "UiClick", "SugarDefense/Audio/Sfx/ui-click" },
                { "TowerBuild", "SugarDefense/Audio/Sfx/tower-build" },
                { "TowerUpgrade", "SugarDefense/Audio/Sfx/tower-upgrade" },
                { "BitterMelonFire", "SugarDefense/Audio/Sfx/bittermelon-fire" },
                { "InsulinFire", "SugarDefense/Audio/Sfx/insulin-fire" },
                { "MonitorFire", "SugarDefense/Audio/Sfx/monitor-fire" },
                { "ProjectileHit", "SugarDefense/Audio/Sfx/projectile-hit" },
                { "EnemyDestroyed", "SugarDefense/Audio/Sfx/enemy-destroyed" },
                { "InsulinStorm", "SugarDefense/Audio/Sfx/insulin-storm" },
                { "FiberNet", "SugarDefense/Audio/Sfx/fiber-net" }
            };

            foreach (var pair in expectedPaths)
            {
                object sfxValue = Enum.Parse(sfxType, pair.Key);
                string path = (string)resourcePathFor.Invoke(null, new[] { sfxValue });
                Assert.AreEqual(pair.Value, path, $"{pair.Key} should keep a stable Resources path.");
            }
        }

        [Test]
        public void SugarDefenseAudio_LoadsCoreSfxResources()
        {
            string[] paths =
            {
                "SugarDefense/Audio/Sfx/ui-click",
                "SugarDefense/Audio/Sfx/tower-build",
                "SugarDefense/Audio/Sfx/tower-upgrade",
                "SugarDefense/Audio/Sfx/bittermelon-fire",
                "SugarDefense/Audio/Sfx/insulin-fire",
                "SugarDefense/Audio/Sfx/monitor-fire",
                "SugarDefense/Audio/Sfx/projectile-hit",
                "SugarDefense/Audio/Sfx/enemy-destroyed",
                "SugarDefense/Audio/Sfx/insulin-storm",
                "SugarDefense/Audio/Sfx/fiber-net"
            };

            foreach (string path in paths)
            {
                Assert.IsNotNull(Resources.Load<AudioClip>(path), $"Missing SFX resource at {path}.");
            }
        }

        [Test]
        public void SugarDefenseAudio_LoadsBackgroundMusicResource()
        {
            Assert.IsNotNull(
                Resources.Load<AudioClip>("SugarDefense/Audio/Bgm/generated-sound-1"),
                "Missing BGM resource at SugarDefense/Audio/Bgm/generated-sound-1.");
        }

        [Test]
        public void SugarDefenseAudio_IgnoreMissingOrUnknownSfxWithoutThrowing()
        {
            Type sfxType = Type.GetType("SugarDefense.Audio.SugarDefenseSfx, SugarDefense");
            Type audioType = Type.GetType("SugarDefense.Audio.SugarDefenseAudio, SugarDefense");
            Assert.IsNotNull(sfxType);
            Assert.IsNotNull(audioType);

            MethodInfo play = audioType.GetMethod("Play", BindingFlags.Public | BindingFlags.Static);
            Assert.IsNotNull(play);

            object unknownValue = Enum.ToObject(sfxType, 999);
            Assert.DoesNotThrow(() => play.Invoke(null, new[] { unknownValue, 1f }));
        }

        private static void AssertTowerAttackFramesAvailable(string prefix)
        {
            for (int i = 1; i <= 4; i++)
            {
                Assert.IsTrue(GeneratedArtCatalog.HasTexture($"{prefix}{i}"), $"Missing tower attack frame {prefix}{i}.");
            }
        }

        private static void AssertMaxSegmentDistance(IReadOnlyList<Vector2> route, float maxDistance)
        {
            for (int i = 1; i < route.Count; i++)
            {
                Assert.LessOrEqual(
                    Vector2.Distance(route[i - 1], route[i]),
                    maxDistance,
                    $"Route segment {i - 1}->{i} is too long for smooth movement.");
            }
        }

        private static void AssertRouteVisits(IReadOnlyList<Vector2> route, Vector2 expected, float tolerance)
        {
            float bestDistance = float.MaxValue;
            foreach (Vector2 point in route)
            {
                bestDistance = Mathf.Min(bestDistance, Vector2.Distance(point, expected));
            }

            Assert.LessOrEqual(
                bestDistance,
                tolerance,
                $"Expected route to pass within {tolerance} of {expected}, but closest point was {bestDistance} away.");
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

        private static void AssertVectorNear(Vector2 expected, Vector2 actual, float tolerance)
        {
            Assert.LessOrEqual(
                Vector2.Distance(expected, actual),
                tolerance,
                $"Expected {actual} to be within {tolerance} of {expected}.");
        }
    }
}
