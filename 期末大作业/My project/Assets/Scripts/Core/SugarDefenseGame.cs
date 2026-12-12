using System.Collections;
using System.Collections.Generic;
using System.Linq;
using SugarDefense.Audio;
using SugarDefense.Combat;
using SugarDefense.Data;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SugarDefense.Core
{
    public sealed class SugarDefenseGame : MonoBehaviour
    {
        private static readonly bool ShowGameplayPathGuide = false;

        private enum GameScreen
        {
            Menu,
            Battle,
            Quiz,
            Result
        }

        private readonly List<EnemyController> activeEnemies = new List<EnemyController>();
        private readonly List<TowerSlotController> slots = new List<TowerSlotController>();
        private readonly List<GameObject> worldObjects = new List<GameObject>();
        private readonly BattleSpeedController battleSpeed = new BattleSpeedController();

        private List<LevelDefinition> levels;
        private LevelDefinition level;
        private BattleWallet wallet;
        private ItemInventory inventory;
        private QuizProgress quizProgress;
        private Font uiFont;
        private Canvas canvas;
        private RectTransform root;
        private GameObject currentPanel;
        private Text livesText;
        private Text coinsText;
        private Text waveText;
        private Text hintText;
        private Text selectedText;
        private Text itemStormText;
        private Text itemFiberText;
        private Camera mainCamera;
        private GameObject rangePreview;
        private SpriteRenderer rangePreviewFill;
        private SpriteRenderer rangePreviewRing;
        private TowerSlotController previewedTowerSlot;
        private TowerKind selectedTower = TowerKind.BitterMelon;
        private bool sellMode;
        private bool quizAwaitingContinue;
        private bool quizAwaitingReward;
        private bool battleRunning;
        private bool allWavesSpawned;
        private bool towerRewardEnhanced;
        private bool levelCleared;
        private GameScreen activeScreen;
        private int bonusStormStock;
        private int bonusFiberStock;
        private int lives;
        private int currentWave;
        private int currentQuizQuestionIndex;
        private int enemiesSpawned;
        private int lastTowerSlotClickFrame = -1;
        private float slowOverlayTimer;
        private GameObject slowOverlay;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void AutoStart()
        {
            if (FindAnyObjectByType<SugarDefenseGame>() != null)
            {
                return;
            }

            GameObject game = new GameObject("Sugar Defense Runtime");
            game.AddComponent<SugarDefenseGame>();
        }

        private void Awake()
        {
            levels = GameLevels.CreateAll();
            level = levels[0];
            uiFont = CreateUIFont();
            PrepareScene();
            ShowMenu();
        }

        private void Update()
        {
            HandleKeyboardShortcuts();
            HandleWorldTowerPointerInput();

            if (slowOverlayTimer > 0f)
            {
                slowOverlayTimer -= Time.unscaledDeltaTime;
                if (slowOverlay != null)
                {
                    float alpha = Mathf.Clamp01(slowOverlayTimer / 5f) * 0.22f;
                    SpriteRenderer renderer = slowOverlay.GetComponent<SpriteRenderer>();
                    renderer.color = new Color(0.34f, 0.95f, 0.72f, alpha);
                }
            }
        }

        private void HandleWorldTowerPointerInput()
        {
            if (activeScreen != GameScreen.Battle || !battleRunning || mainCamera == null)
            {
                ClearTowerSlotPointerPreview();
                return;
            }

            UpdateTowerSlotPointerPreview();

            if (Input.GetMouseButtonDown(0) && !IsPointerOverUi())
            {
                TryResolveTowerSlotClick(Input.mousePosition);
            }

            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch touch = Input.GetTouch(i);
                if (touch.phase == TouchPhase.Began && !IsPointerOverUi(touch.fingerId))
                {
                    TryResolveTowerSlotClick(touch.position);
                }
            }
        }

        private bool IsPointerOverUi(int pointerId = -1)
        {
            if (EventSystem.current == null)
            {
                return false;
            }

            return pointerId >= 0
                ? EventSystem.current.IsPointerOverGameObject(pointerId)
                : EventSystem.current.IsPointerOverGameObject();
        }

        private void TryResolveTowerSlotClick(Vector2 screenPosition)
        {
            if (lastTowerSlotClickFrame == Time.frameCount)
            {
                return;
            }

            if (TryFindTowerSlotAtScreenPosition(screenPosition, TowerSlotHitResolver.ForgivingClickRadius, out TowerSlotController slot))
            {
                OnTowerSlotClicked(slot);
            }
        }

        private void UpdateTowerSlotPointerPreview()
        {
            if (Input.touchCount > 0 || IsPointerOverUi())
            {
                ClearTowerSlotPointerPreview();
                return;
            }

            if (!TryFindTowerSlotAtScreenPosition(Input.mousePosition, TowerSlotHitResolver.PreviewRadius, out TowerSlotController slot))
            {
                ClearTowerSlotPointerPreview();
                return;
            }

            if (previewedTowerSlot != slot)
            {
                ClearTowerSlotPointerPreview();
                previewedTowerSlot = slot;
                previewedTowerSlot.SetPlacementPreview(true);
            }

            TowerDefinition tower = slot.HasTower ? slot.Tower.Definition : level.GetTower(selectedTower);
            ShowRangePreview(slot.transform.position, tower);
        }

        private void ClearTowerSlotPointerPreview()
        {
            if (previewedTowerSlot != null)
            {
                previewedTowerSlot.SetPlacementPreview(false);
                previewedTowerSlot = null;
            }

            HideRangePreview();
        }

        private bool TryFindTowerSlotAtScreenPosition(Vector2 screenPosition, float radius, out TowerSlotController slot)
        {
            slot = null;
            if (mainCamera == null)
            {
                return false;
            }

            Vector3 world = mainCamera.ScreenToWorldPoint(new Vector3(screenPosition.x, screenPosition.y, -mainCamera.transform.position.z));
            return TowerSlotHitResolver.TryFindNearestSlot(slots, world, radius, out slot);
        }

        private void HandleKeyboardShortcuts()
        {
            if (activeScreen == GameScreen.Menu)
            {
                if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Alpha1))
                {
                    StartLevel(1);
                }
                else if (Input.GetKeyDown(KeyCode.Alpha2))
                {
                    StartLevel(2);
                }
                else if (Input.GetKeyDown(KeyCode.Alpha3))
                {
                    StartLevel(3);
                }

                return;
            }

            if (Input.GetKeyDown(KeyCode.R) && activeScreen != GameScreen.Menu)
            {
                RestartCurrentLevel();
                return;
            }

            if (Input.GetKeyDown(KeyCode.M) && activeScreen == GameScreen.Result)
            {
                ShowMenu();
                return;
            }

            if (activeScreen == GameScreen.Quiz)
            {
                HandleQuizKeyboardShortcuts();
                return;
            }

            if (activeScreen != GameScreen.Battle)
            {
                return;
            }

            if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                selectedTower = TowerKind.BitterMelon;
                sellMode = false;
                UpdateHud("快捷键：已选择苦瓜炮塔。");
            }
            else if (Input.GetKeyDown(KeyCode.Alpha2))
            {
                selectedTower = TowerKind.Insulin;
                sellMode = false;
                UpdateHud("快捷键：已选择胰岛素炮塔。");
            }
            else if (Input.GetKeyDown(KeyCode.Alpha3))
            {
                selectedTower = TowerKind.Monitor;
                sellMode = false;
                UpdateHud("快捷键：已选择血糖监测仪。");
            }
            else if (Input.GetKeyDown(KeyCode.I))
            {
                UseItem(ItemKind.InsulinStorm);
            }
            else if (Input.GetKeyDown(KeyCode.F))
            {
                UseItem(ItemKind.FiberNet);
            }
            else if (Input.GetKeyDown(KeyCode.S))
            {
                ToggleSellMode();
            }
            else if (Input.GetKeyDown(KeyCode.B))
            {
                BuildSelectedTowerAtNextSlot();
            }
            else if (Input.GetKeyDown(KeyCode.U))
            {
                UpgradeFirstAvailableTower();
            }
            else if (Input.GetKeyDown(KeyCode.D))
            {
                BuildRecommendedOpening();
            }
        }

        private void HandleQuizKeyboardShortcuts()
        {
            if (quizAwaitingReward)
            {
                if (Input.GetKeyDown(KeyCode.T))
                {
                    ChooseTowerReward();
                }
                else if (Input.GetKeyDown(KeyCode.Y))
                {
                    ChooseItemReward();
                }

                return;
            }

            if (quizAwaitingContinue)
            {
                if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))
                {
                    ContinueAfterQuizFeedback();
                }

                return;
            }

            if (Input.GetKeyDown(KeyCode.A))
            {
                AnswerQuestion(currentQuizQuestionIndex, 0);
            }
            else if (Input.GetKeyDown(KeyCode.B))
            {
                AnswerQuestion(currentQuizQuestionIndex, 1);
            }
            else if (Input.GetKeyDown(KeyCode.C))
            {
                AnswerQuestion(currentQuizQuestionIndex, 2);
            }
        }

        private void PrepareScene()
        {
            Time.timeScale = battleSpeed.Reset();
            Application.targetFrameRate = 60;

            mainCamera = Camera.main;
            if (mainCamera == null)
            {
                GameObject cameraObject = new GameObject("Main Camera");
                mainCamera = cameraObject.AddComponent<Camera>();
                cameraObject.tag = "MainCamera";
            }

            mainCamera.transform.position = new Vector3(0f, 0f, -10f);
            mainCamera.orthographic = true;
            mainCamera.orthographicSize = 5.4f;
            mainCamera.backgroundColor = new Color(0.83f, 0.97f, 0.93f);

            if (FindAnyObjectByType<EventSystem>() == null)
            {
                GameObject eventSystemObject = new GameObject("EventSystem");
                eventSystemObject.AddComponent<EventSystem>();
                eventSystemObject.AddComponent<StandaloneInputModule>();
            }

            GameObject canvasObject = new GameObject("Sugar Defense Canvas");
            canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            canvasObject.AddComponent<GraphicRaycaster>();
            root = canvasObject.GetComponent<RectTransform>();
        }

        private void ShowMenu()
        {
            SetScreen(GameScreen.Menu);
            ClearWorld();
            BuildMenuBackdrop();
            currentPanel = CreatePanel("MenuPanel", root, new Color(0.94f, 1f, 0.98f, 0.88f), new Vector2(0.5f, 0.5f), new Vector2(980f, 700f));

            CreateText(currentPanel.transform, "血糖守卫战", 72, FontStyle.Bold, new Color(0.05f, 0.27f, 0.25f), new Vector2(0f, 235f), new Vector2(820f, 90f));
            CreateText(currentPanel.transform, "Sugar Defense  |  三关完整可玩切片", 30, FontStyle.Bold, new Color(0.08f, 0.5f, 0.45f), new Vector2(0f, 172f), new Vector2(820f, 60f));
            CreateText(
                currentPanel.transform,
                "从血管入口到毛细血管网，再到胰岛素风暴。\n每关都有独立路线、波次、健康小测和奖励选择。",
                28,
                FontStyle.Normal,
                new Color(0.13f, 0.35f, 0.32f),
                new Vector2(0f, 78f),
                new Vector2(780f, 120f));
            CreateText(
                currentPanel.transform,
                "科普提示：本游戏是课程作品和健康科普隐喻，不提供诊断或治疗建议。",
                22,
                FontStyle.Normal,
                new Color(0.39f, 0.47f, 0.43f),
                new Vector2(0f, -258f),
                new Vector2(760f, 70f));

            CreateLevelButton(1, new Vector2(-290f, -86f));
            CreateLevelButton(2, new Vector2(0f, -86f));
            CreateLevelButton(3, new Vector2(290f, -86f));
        }

        private void StartLevelOne()
        {
            StartLevel(1);
        }

        private void RestartCurrentLevel()
        {
            StartLevel(level.Number);
        }

        private void StartNextLevel()
        {
            StartLevel(Mathf.Min(level.Number + 1, levels.Count));
        }

        private void CreateLevelButton(int levelNumber, Vector2 position)
        {
            LevelDefinition menuLevel = levels.First(candidate => candidate.Number == levelNumber);
            string label = $"第 {menuLevel.Number} 关\n{menuLevel.DisplayName}";
            Color color = levelNumber switch
            {
                2 => new Color(0.72f, 0.64f, 0.24f),
                3 => new Color(0.78f, 0.36f, 0.24f),
                _ => new Color(0.08f, 0.63f, 0.52f)
            };
            CreateButton(currentPanel.transform, label, position, new Vector2(250f, 110f), color, () => StartLevel(levelNumber));
        }

        private void StartLevel(int levelNumber)
        {
            level = levels.FirstOrDefault(candidate => candidate.Number == levelNumber) ?? levels[0];
            SetScreen(GameScreen.Battle);
            ClearWorld();
            wallet = new BattleWallet(level.StartingCoins);
            inventory = new ItemInventory();
            quizProgress = new QuizProgress(level.QuizQuestions.Count);
            foreach (ItemDefinition item in level.Items)
            {
                int bonus = item.Kind == ItemKind.InsulinStorm ? bonusStormStock : item.Kind == ItemKind.FiberNet ? bonusFiberStock : 0;
                inventory.SetStock(item.Kind, item.StartingStock + bonus);
            }

            lives = level.StartingLives;
            currentWave = 0;
            enemiesSpawned = 0;
            allWavesSpawned = false;
            battleRunning = true;
            levelCleared = false;
            sellMode = false;
            selectedTower = TowerKind.BitterMelon;
            activeEnemies.Clear();
            slots.Clear();
            Time.timeScale = battleSpeed.Reset();

            BuildBattleWorld();
            BuildBattleUI();
            UpdateHud(level.Number == 1 ? "开局金币只够一座苦瓜炮塔。按 D 一键布置，或按 B 手动建造。" : $"{level.DisplayName} 已开始：注意多路线糖块。按 D 先放一座苦瓜炮塔。");
            StartCoroutine(RunWaves());
        }

        private void BuildBattleWorld()
        {
            GameObject background = CreateWorldObject("Background");
            background.transform.position = new Vector3(0f, 0f, 1f);
            SpriteRenderer backgroundRenderer = background.AddComponent<SpriteRenderer>();
            Sprite generatedMap = GeneratedArtCatalog.LevelMap(level.Number);
            if (generatedMap != null)
            {
                backgroundRenderer.sprite = generatedMap;
                backgroundRenderer.color = HasLevelSpecificMap(level.Number) ? Color.white : LevelMapTint(level.Number);
                background.transform.localScale = new Vector3(1.15f, 1.15f, 1f);
            }
            else
            {
                backgroundRenderer.sprite = RuntimeSpriteFactory.Square;
                backgroundRenderer.color = new Color(0.88f, 0.99f, 0.95f);
                background.transform.localScale = new Vector3(20f, 11f, 1f);
            }

            backgroundRenderer.sortingOrder = -30;

            if (ShowGameplayPathGuide)
            {
                for (int i = 0; i < level.PathRoutes.Count; i++)
                {
                    DrawPath(level.PathRoutes[i], 0.18f, new Color(0.02f, 0.28f, 0.27f, 0.10f), $"BloodVesselGameplayOuter_{i}", -0.12f);
                    DrawPath(level.PathRoutes[i], 0.055f, new Color(0.86f, 1f, 0.96f, 0.24f), $"BloodVesselGameplayInner_{i}", -0.13f);
                }
            }

            CreateDecorations();
            for (int i = 0; i < level.TowerSlots.Count; i++)
            {
                GameObject slotObject = CreateWorldObject($"TowerSlot_{i + 1}");
                slotObject.transform.position = new Vector3(level.TowerSlots[i].x, level.TowerSlots[i].y, -0.2f);
                TowerSlotController slot = slotObject.AddComponent<TowerSlotController>();
                slot.Initialize(i);
                slot.Clicked += OnTowerSlotClicked;
                slot.PointerEntered += OnTowerSlotPointerEntered;
                slot.PointerExited += OnTowerSlotPointerExited;
                slots.Add(slot);
            }
        }

        private void BuildMenuBackdrop()
        {
            GameObject backdrop = CreateWorldObject("MenuGeneratedMapBackdrop");
            backdrop.transform.position = new Vector3(0f, 0f, 1f);
            SpriteRenderer renderer = backdrop.AddComponent<SpriteRenderer>();
            Sprite generatedMap = GeneratedArtCatalog.LevelMap(1);
            if (generatedMap != null)
            {
                renderer.sprite = generatedMap;
                renderer.color = new Color(1f, 1f, 1f, 0.78f);
                backdrop.transform.localScale = new Vector3(1.18f, 1.18f, 1f);
            }
            else
            {
                renderer.sprite = RuntimeSpriteFactory.Square;
                renderer.color = new Color(0.84f, 0.98f, 0.94f);
                backdrop.transform.localScale = new Vector3(20f, 11f, 1f);
            }

            renderer.sortingOrder = -30;
            CreateDecorations();
        }

        private Color LevelMapTint(int levelNumber)
        {
            return levelNumber switch
            {
                2 => new Color(1f, 0.98f, 0.84f),
                3 => new Color(1f, 0.86f, 0.78f),
                _ => Color.white
            };
        }

        private bool HasLevelSpecificMap(int levelNumber)
        {
            return levelNumber switch
            {
                2 => GeneratedArtCatalog.HasTexture(GeneratedArtCatalog.LevelTwoMapPath),
                3 => GeneratedArtCatalog.HasTexture(GeneratedArtCatalog.LevelThreeMapPath),
                _ => true
            };
        }

        private void BuildBattleUI()
        {
            currentPanel = new GameObject("BattleUI");
            currentPanel.transform.SetParent(root, false);
            RectTransform panelRect = currentPanel.AddComponent<RectTransform>();
            panelRect.anchorMin = Vector2.zero;
            panelRect.anchorMax = Vector2.one;
            panelRect.offsetMin = Vector2.zero;
            panelRect.offsetMax = Vector2.zero;

            Color panelColor = new Color(0.96f, 1f, 0.98f, 0.86f);
            Color textColor = new Color(0.06f, 0.29f, 0.27f);

            GameObject status = CreatePanel("StatusCluster", currentPanel.transform, panelColor, new Vector2(0f, 1f), new Vector2(560f, 78f));
            SetAnchored(status.GetComponent<RectTransform>(), new Vector2(0f, 1f), new Vector2(24f, -24f));
            livesText = CreateText(status.transform, "", 25, FontStyle.Bold, textColor, new Vector2(-178f, 0f), new Vector2(150f, 52f), TextAnchor.MiddleLeft);
            coinsText = CreateText(status.transform, "", 25, FontStyle.Bold, textColor, new Vector2(6f, 0f), new Vector2(150f, 52f), TextAnchor.MiddleLeft);
            waveText = CreateText(status.transform, "", 25, FontStyle.Bold, textColor, new Vector2(200f, 0f), new Vector2(170f, 52f), TextAnchor.MiddleLeft);

            GameObject controls = CreatePanel("ControlCluster", currentPanel.transform, panelColor, new Vector2(1f, 1f), new Vector2(430f, 78f));
            SetAnchored(controls.GetComponent<RectTransform>(), new Vector2(1f, 1f), new Vector2(-24f, -24f));
            CreateButton(controls.transform, "暂停", new Vector2(-134f, 0f), new Vector2(116f, 52f), new Color(0.16f, 0.55f, 0.75f), TogglePause);
            CreateButton(controls.transform, "2x", new Vector2(0f, 0f), new Vector2(92f, 52f), new Color(0.14f, 0.65f, 0.5f), ToggleSpeed);
            CreateButton(controls.transform, "菜单", new Vector2(128f, 0f), new Vector2(112f, 52f), new Color(0.76f, 0.52f, 0.22f), ShowMenu);

            GameObject hintPanel = CreatePanel("HintChip", currentPanel.transform, new Color(0.94f, 1f, 0.98f, 0.78f), new Vector2(0.5f, 1f), new Vector2(760f, 44f));
            SetAnchored(hintPanel.GetComponent<RectTransform>(), new Vector2(0.5f, 1f), new Vector2(0f, -104f));
            hintText = CreateText(hintPanel.transform, "", 19, FontStyle.Bold, new Color(0.09f, 0.32f, 0.29f), Vector2.zero, new Vector2(710f, 34f));

            GameObject towerDock = CreatePanel("TowerDock", currentPanel.transform, panelColor, new Vector2(0f, 0f), new Vector2(752f, 104f));
            SetAnchored(towerDock.GetComponent<RectTransform>(), new Vector2(0f, 0f), new Vector2(24f, 24f));
            CreateText(towerDock.transform, "炮塔", 19, FontStyle.Bold, new Color(0.12f, 0.38f, 0.34f), new Vector2(-330f, 23f), new Vector2(72f, 30f));
            CreateTowerButton(towerDock.transform, level.GetTower(TowerKind.BitterMelon), new Vector2(-216f, 12f));
            CreateTowerButton(towerDock.transform, level.GetTower(TowerKind.Insulin), new Vector2(0f, 12f));
            CreateTowerButton(towerDock.transform, level.GetTower(TowerKind.Monitor), new Vector2(216f, 12f));
            selectedText = CreateText(towerDock.transform, "", 15, FontStyle.Bold, new Color(0.14f, 0.35f, 0.33f), new Vector2(0f, -34f), new Vector2(702f, 26f), TextAnchor.MiddleLeft);

            GameObject itemDock = CreatePanel("ItemDock", currentPanel.transform, panelColor, new Vector2(1f, 0f), new Vector2(652f, 104f));
            SetAnchored(itemDock.GetComponent<RectTransform>(), new Vector2(1f, 0f), new Vector2(-24f, 24f));
            CreateText(itemDock.transform, "道具", 19, FontStyle.Bold, new Color(0.12f, 0.38f, 0.34f), new Vector2(-290f, 23f), new Vector2(72f, 30f));
            Button sellButton = CreateButton(itemDock.transform, "出售\nS", new Vector2(-204f, 12f), new Vector2(96f, 62f), new Color(0.84f, 0.44f, 0.36f), ToggleSellMode);
            RestyleCatalogButton(sellButton, new Color(0.84f, 0.44f, 0.36f), new Color(0.45f, 0.14f, 0.1f), 17);
            itemStormText = CreateItemButton(itemDock.transform, level.GetItem(ItemKind.InsulinStorm), new Vector2(-42f, 12f), "I", () => UseItem(ItemKind.InsulinStorm));
            itemFiberText = CreateItemButton(itemDock.transform, level.GetItem(ItemKind.FiberNet), new Vector2(176f, 12f), "F", () => UseItem(ItemKind.FiberNet));
        }

        private void CreateTowerButton(Transform parent, TowerDefinition tower, Vector2 position)
        {
            string shortcut = tower.Kind switch
            {
                TowerKind.BitterMelon => "1",
                TowerKind.Insulin => "2",
                TowerKind.Monitor => "3",
                _ => ""
            };
            string label = $"{shortcut}  {tower.DisplayName}\n{tower.Cost} 金币";
            Button button = CreateButton(parent, label, position, new Vector2(196f, 62f), tower.PrimaryColor, () =>
            {
                selectedTower = tower.Kind;
                sellMode = false;
                UpdateHud($"已选择 {tower.DisplayName}。点击空塔位建造。");
            });
            DecorateButtonWithIcon(button, GeneratedArtCatalog.Tower(tower.Kind), new Vector2(46f, 46f));
            RestyleCatalogButton(button, tower.PrimaryColor, new Color(0.06f, 0.29f, 0.27f), 17);
        }

        private Text CreateItemButton(Transform parent, ItemDefinition item, Vector2 position, string shortcut, UnityEngine.Events.UnityAction action)
        {
            Button button = CreateButton(parent, $"{shortcut}  {item.DisplayName}\n库存 x{inventory.GetStock(item.Kind)}", position, new Vector2(196f, 62f), item.PrimaryColor, action);
            DecorateButtonWithIcon(button, GeneratedArtCatalog.Item(item.Kind), new Vector2(46f, 46f));
            RestyleCatalogButton(button, item.PrimaryColor, new Color(0.06f, 0.29f, 0.27f), 16);
            return button.GetComponentInChildren<Text>();
        }

        private IEnumerator RunWaves()
        {
            yield return new WaitForSeconds(1f);
            for (int i = 0; i < level.Waves.Count; i++)
            {
                WaveDefinition wave = level.Waves[i];
                currentWave = wave.Number;
                enemiesSpawned = 0;
                UpdateHud($"第 {currentWave} 波开始。");
                for (int j = 0; j < wave.Count; j++)
                {
                    SpawnEnemy(level.GetEnemy(wave.EnemyKind), SelectRouteForSpawn(wave, j));
                    enemiesSpawned++;
                    UpdateHud();
                    yield return new WaitForSeconds(wave.SpawnInterval);
                }

                if (i < level.Waves.Count - 1)
                {
                    yield return new WaitForSeconds(wave.NextWaveDelay);
                }
            }

            allWavesSpawned = true;
            CheckBattleCompletion();
        }

        private IReadOnlyList<Vector2> SelectRouteForSpawn(WaveDefinition wave, int spawnIndex)
        {
            int routeCount = Mathf.Max(1, level.PathRoutes.Count);
            int routeIndex = RouteSpawnPlanner.ChooseRouteIndex(wave, spawnIndex, routeCount);
            return level.PathRoutes[routeIndex];
        }

        private void SpawnEnemy(EnemyDefinition enemyDefinition, IReadOnlyList<Vector2> route)
        {
            SpawnEnemy(enemyDefinition, route, 1, null);
        }

        private void SpawnEnemy(EnemyDefinition enemyDefinition, IReadOnlyList<Vector2> route, int startPathIndex, Vector2? startPosition)
        {
            GameObject enemyObject = CreateWorldObject(enemyDefinition.DisplayName);
            EnemyController enemy = enemyObject.AddComponent<EnemyController>();
            enemy.Initialize(enemyDefinition, route, startPathIndex, startPosition);
            enemy.Died += OnEnemyDied;
            enemy.Leaked += OnEnemyLeaked;
            activeEnemies.Add(enemy);
        }

        private void OnEnemyDied(EnemyController enemy)
        {
            activeEnemies.Remove(enemy);
            wallet.AddCoins(enemy.CoinReward);
            SpawnSplitEnemies(enemy);
            SugarDefenseAudio.Play(SugarDefenseSfx.EnemyDestroyed, 0.88f);
            UpdateHud($"击碎糖块，获得 {enemy.CoinReward} 金币。");
            CheckBattleCompletion();
        }

        private void SpawnSplitEnemies(EnemyController enemy)
        {
            if (!battleRunning || enemy.Definition.SplitEnemyKind == null || enemy.Definition.SplitCount <= 0)
            {
                return;
            }

            EnemyDefinition childDefinition = level.GetEnemy(enemy.Definition.SplitEnemyKind.Value);
            List<Vector2> route = enemy.Route.ToList();
            Vector2 origin = enemy.CurrentPosition;
            for (int i = 0; i < enemy.Definition.SplitCount; i++)
            {
                float angle = i == 0 ? -18f : 18f;
                Vector2 offset = (Vector2)(Quaternion.Euler(0f, 0f, angle) * Vector3.right) * 0.16f;
                SpawnEnemy(childDefinition, route, enemy.CurrentPathIndex, origin + offset);
            }
        }

        private void OnEnemyLeaked(EnemyController enemy)
        {
            activeEnemies.Remove(enemy);
            lives -= enemy.LeakDamage;
            UpdateHud($"有糖块突破防线，生命 -{enemy.LeakDamage}。");
            if (lives <= 0)
            {
                EndBattle(false);
                return;
            }

            CheckBattleCompletion();
        }

        private void CheckBattleCompletion()
        {
            if (!battleRunning || !allWavesSpawned || activeEnemies.Count > 0)
            {
                return;
            }

            EndBattle(true);
        }

        private void EndBattle(bool cleared)
        {
            battleRunning = false;
            levelCleared = cleared;
            Time.timeScale = battleSpeed.Reset();
            StopAllCoroutines();
            if (cleared)
            {
                ShowQuiz();
            }
            else
            {
                ShowResult(false);
            }
        }

        private void OnTowerSlotClicked(TowerSlotController slot)
        {
            if (lastTowerSlotClickFrame == Time.frameCount)
            {
                return;
            }

            lastTowerSlotClickFrame = Time.frameCount;
            if (!battleRunning)
            {
                return;
            }

            if (sellMode)
            {
                SellTower(slot);
                return;
            }

            if (!slot.HasTower)
            {
                TryBuildTowerAtSlot(slot);
                return;
            }

            TryUpgradeTower(slot.Tower);
        }

        private void OnTowerSlotPointerEntered(TowerSlotController slot)
        {
            if (!battleRunning || sellMode)
            {
                return;
            }

            TowerDefinition tower = slot.HasTower ? slot.Tower.Definition : level.GetTower(selectedTower);
            ShowRangePreview(slot.transform.position, tower);
        }

        private void OnTowerSlotPointerExited(TowerSlotController slot)
        {
            HideRangePreview();
        }

        private void BuildSelectedTowerAtNextSlot()
        {
            TowerDefinition tower = level.GetTower(selectedTower);
            TowerSlotController slot = FindBestEmptySlotForTower(tower);
            if (slot == null)
            {
                UpdateHud("所有塔位都已经建造。");
                return;
            }

            TryBuildTowerAtSlot(slot);
        }

        private void UpgradeFirstAvailableTower()
        {
            TowerController tower = slots
                .Where(slot => slot.HasTower)
                .Select(slot => slot.Tower)
                .FirstOrDefault(candidate => candidate.CanUpgrade() && wallet.CanAfford(candidate.Definition.UpgradeCost));

            if (tower == null)
            {
                UpdateHud("没有可升级且金币足够的炮塔。");
                return;
            }

            TryUpgradeTower(tower);
        }

        private void BuildRecommendedOpening()
        {
            selectedTower = TowerKind.BitterMelon;
            sellMode = false;
            int built = 0;
            while (built < 1 && wallet.CanAfford(level.GetTower(TowerKind.BitterMelon).Cost))
            {
                TowerSlotController slot = FindBestEmptySlotForTower(level.GetTower(TowerKind.BitterMelon));
                if (slot == null)
                {
                    break;
                }

                TryBuildTowerAtSlot(slot);
                built++;
            }

            UpdateHud(built > 0 ? "推荐开局已布置：一座苦瓜炮塔先稳住入口。" : "推荐开局无法布置：金币不足或塔位已满。");
        }

        private TowerSlotController FindBestEmptySlotForTower(TowerDefinition tower)
        {
            bool[] occupiedSlots = slots.Select(slot => slot == null || slot.HasTower).ToArray();
            int slotIndex = TowerPlacementPlanner.ChooseBestSlotIndex(level.TowerSlots, level.PathRoutes, tower.Range, occupiedSlots);
            if (slotIndex >= 0 && slotIndex < slots.Count)
            {
                return slots[slotIndex];
            }

            return slots.FirstOrDefault(candidate => !candidate.HasTower);
        }

        private void TryBuildTowerAtSlot(TowerSlotController slot)
        {
            TowerDefinition tower = level.GetTower(selectedTower);
            if (!wallet.TrySpend(tower.Cost))
            {
                UpdateHud($"金币不足，建造 {tower.DisplayName} 需要 {tower.Cost}。");
                return;
            }

            GameObject towerObject = CreateWorldObject(tower.DisplayName);
            TowerController towerController = towerObject.AddComponent<TowerController>();
            towerController.Initialize(tower, activeEnemies, towerRewardEnhanced);
            slot.PlaceTower(towerController);
            SugarDefenseAudio.Play(SugarDefenseSfx.TowerBuild);
            UpdateHud($"已建造 {tower.DisplayName}。快捷键：1/2/3 选塔，B 建塔，U 升级。");
        }

        private void TryUpgradeTower(TowerController existing)
        {
            if (!existing.CanUpgrade())
            {
                UpdateHud($"{existing.Definition.DisplayName} 已满级。");
                return;
            }

            if (!wallet.TrySpend(existing.Definition.UpgradeCost))
            {
                UpdateHud($"金币不足，升级需要 {existing.Definition.UpgradeCost}。");
                return;
            }

            existing.Upgrade();
            SugarDefenseAudio.Play(SugarDefenseSfx.TowerUpgrade);
            UpdateHud($"{existing.Definition.DisplayName} 升至 {existing.Level} 级。");
        }

        private void SellTower(TowerSlotController slot)
        {
            if (!slot.HasTower)
            {
                UpdateHud("出售模式下点击已有炮塔可以回收金币。");
                return;
            }

            TowerController tower = slot.RemoveTower();
            int refund = tower.Definition.SellValueAtLevel(tower.Level);
            wallet.AddCoins(refund);
            RuntimeObjectCleanup.DestroyObject(tower.gameObject);
            sellMode = false;
            UpdateHud($"已出售炮塔，回收 {refund} 金币。");
        }

        private void UseItem(ItemKind kind)
        {
            if (!battleRunning)
            {
                return;
            }

            ItemDefinition item = level.GetItem(kind);
            if (!inventory.TryUse(kind))
            {
                UpdateHud($"{item.DisplayName} 已用完。");
                return;
            }

            if (item.Effect == ItemEffect.GlobalDamage)
            {
                foreach (EnemyController enemy in activeEnemies.ToList())
                {
                    if (enemy != null)
                    {
                        enemy.TakeDamage(item.Power);
                    }
                }

                CreateWorldPulse(new Color(0.25f, 0.62f, 1f, 0.28f), 5.8f, 0.45f);
                SugarDefenseAudio.Play(SugarDefenseSfx.InsulinStorm);
                UpdateHud("胰岛素风暴发动：场上糖块受到冲击。");
            }
            else if (item.Effect == ItemEffect.PathSlow)
            {
                foreach (EnemyController enemy in activeEnemies)
                {
                    if (enemy != null)
                    {
                        enemy.ApplySlow(item.Power, item.Duration);
                    }
                }

                ShowSlowOverlay(item.Duration);
                SugarDefenseAudio.Play(SugarDefenseSfx.FiberNet);
                UpdateHud("膳食纤维网展开：糖块移动速度下降。");
            }
        }

        private void TogglePause()
        {
            if (!battleRunning)
            {
                return;
            }

            Time.timeScale = battleSpeed.TogglePause();
            UpdateHud(battleSpeed.IsPaused ? "已暂停。" : $"继续战斗：{battleSpeed.ResumeScale:0} 倍速。");
        }

        private void ToggleSpeed()
        {
            if (!battleRunning)
            {
                return;
            }

            Time.timeScale = battleSpeed.ToggleSpeed();
            UpdateHud(battleSpeed.IsPaused
                ? $"已设为 {battleSpeed.ResumeScale:0} 倍速，解除暂停后生效。"
                : $"已切换为 {battleSpeed.ResumeScale:0} 倍速。");
        }

        private void ToggleSellMode()
        {
            sellMode = !sellMode;
            UpdateHud(sellMode ? "出售模式：点击已有炮塔回收金币。" : "已退出出售模式。");
        }

        private void ShowQuiz()
        {
            SetScreen(GameScreen.Quiz);
            CreateDimOverlay();
            quizProgress = new QuizProgress(level.QuizQuestions.Count);
            ShowQuizQuestion(0);
        }

        private void ShowQuizQuestion(int questionIndex)
        {
            ClearPanelOnly();
            currentQuizQuestionIndex = questionIndex;
            quizAwaitingContinue = false;
            quizAwaitingReward = false;
            currentPanel = CreatePanel("QuizPanel", root, new Color(0.96f, 1f, 0.98f, 0.97f), new Vector2(0.5f, 0.5f), new Vector2(1120f, 760f));
            QuizQuestion question = level.QuizQuestions[questionIndex];
            CreateText(currentPanel.transform, "本关健康小测", 46, FontStyle.Bold, new Color(0.06f, 0.32f, 0.29f), new Vector2(0f, 288f), new Vector2(900f, 70f));
            CreateText(currentPanel.transform, $"Q{questionIndex + 1}：{question.Prompt}", 34, FontStyle.Bold, new Color(0.11f, 0.36f, 0.33f), new Vector2(0f, 198f), new Vector2(940f, 100f));

            for (int i = 0; i < question.Options.Length; i++)
            {
                int answerIndex = i;
                CreateButton(
                    currentPanel.transform,
                    $"{(char)('A' + i)}. {question.Options[i]}",
                    new Vector2(0f, 82f - i * 92f),
                    new Vector2(840f, 72f),
                    new Color(0.28f, 0.7f, 0.63f),
                    () => AnswerQuestion(questionIndex, answerIndex));
            }

            CreateText(currentPanel.transform, "快捷键：A / B / C 作答", 24, FontStyle.Bold, new Color(0.23f, 0.45f, 0.41f), new Vector2(0f, -248f), new Vector2(800f, 48f));
        }

        private void AnswerQuestion(int questionIndex, int answerIndex)
        {
            QuizQuestion question = level.QuizQuestions[questionIndex];
            bool correct = answerIndex == question.CorrectIndex;
            quizProgress.RecordAnswer(correct);
            currentQuizQuestionIndex = questionIndex;
            quizAwaitingContinue = true;

            ClearPanelOnly();
            currentPanel = CreatePanel("FeedbackPanel", root, new Color(0.96f, 1f, 0.98f, 0.97f), new Vector2(0.5f, 0.5f), new Vector2(1120f, 700f));
            CreateText(currentPanel.transform, correct ? "回答正确" : "继续加油", 52, FontStyle.Bold, correct ? new Color(0.1f, 0.55f, 0.36f) : new Color(0.78f, 0.43f, 0.18f), new Vector2(0f, 220f), new Vector2(900f, 80f));
            CreateText(currentPanel.transform, question.Explanation, 32, FontStyle.Normal, new Color(0.12f, 0.34f, 0.31f), new Vector2(0f, 52f), new Vector2(860f, 220f));

            if (questionIndex + 1 < level.QuizQuestions.Count)
            {
                CreateButton(currentPanel.transform, "下一题", new Vector2(0f, -210f), new Vector2(260f, 76f), new Color(0.16f, 0.67f, 0.55f), ContinueAfterQuizFeedback);
            }
            else
            {
                string buttonLabel = ShouldOfferPostQuizReward(level.Number, levels.Count) ? "选择奖励" : "查看结果";
                CreateButton(currentPanel.transform, buttonLabel, new Vector2(0f, -210f), new Vector2(300f, 76f), new Color(0.16f, 0.67f, 0.55f), ContinueAfterQuizFeedback);
            }
            CreateText(currentPanel.transform, "快捷键：Space / Enter 继续", 24, FontStyle.Bold, new Color(0.23f, 0.45f, 0.41f), new Vector2(0f, -292f), new Vector2(800f, 48f));
        }

        private void ContinueAfterQuizFeedback()
        {
            quizAwaitingContinue = false;
            if (currentQuizQuestionIndex + 1 < level.QuizQuestions.Count)
            {
                ShowQuizQuestion(currentQuizQuestionIndex + 1);
            }
            else
            {
                if (ShouldOfferPostQuizReward(level.Number, levels.Count))
                {
                    ShowRewardChoice();
                }
                else
                {
                    ShowResult(true);
                }
            }
        }

        private static bool ShouldOfferPostQuizReward(int levelNumber, int totalLevelCount)
        {
            return levelNumber < totalLevelCount;
        }

        private void ShowRewardChoice()
        {
            ClearPanelOnly();
            quizAwaitingReward = true;
            currentPanel = CreatePanel("RewardPanel", root, new Color(0.96f, 1f, 0.98f, 0.97f), new Vector2(0.5f, 0.5f), new Vector2(1120f, 700f));
            CreateText(currentPanel.transform, "选择通关奖励", 52, FontStyle.Bold, new Color(0.06f, 0.32f, 0.29f), new Vector2(0f, 220f), new Vector2(900f, 80f));
            CreateText(currentPanel.transform, $"本关答对 {quizProgress.CorrectAnswers}/{quizProgress.TotalQuestions} 题。奖励会保留到后续关卡。", 30, FontStyle.Normal, new Color(0.12f, 0.34f, 0.31f), new Vector2(0f, 130f), new Vector2(900f, 70f));

            CreateButton(currentPanel.transform, "炮塔强化\n后续炮塔伤害 +20%", new Vector2(-260f, -40f), new Vector2(360f, 150f), new Color(0.94f, 0.74f, 0.23f), () =>
            {
                ChooseTowerReward();
            });

            CreateButton(currentPanel.transform, "道具补给\n两种道具各 +1", new Vector2(260f, -40f), new Vector2(360f, 150f), new Color(0.34f, 0.74f, 0.68f), () =>
            {
                ChooseItemReward();
            });
            CreateText(currentPanel.transform, "快捷键：T 选择炮塔强化，Y 选择道具补给", 24, FontStyle.Bold, new Color(0.23f, 0.45f, 0.41f), new Vector2(0f, -235f), new Vector2(900f, 48f));
        }

        private void ChooseTowerReward()
        {
            towerRewardEnhanced = true;
            quizProgress.ChooseReward(RewardKind.TowerEnhancement);
            quizAwaitingReward = false;
            ShowResult(true);
        }

        private void ChooseItemReward()
        {
            bonusStormStock++;
            bonusFiberStock++;
            inventory.AddStock(ItemKind.InsulinStorm, 1);
            inventory.AddStock(ItemKind.FiberNet, 1);
            quizProgress.ChooseReward(RewardKind.ItemSupply);
            quizAwaitingReward = false;
            ShowResult(true);
        }

        private void ShowResult(bool cleared)
        {
            SetScreen(GameScreen.Result);
            CreateDimOverlay();
            ClearPanelOnly();
            currentPanel = CreatePanel("ResultPanel", root, new Color(0.96f, 1f, 0.98f, 0.97f), new Vector2(0.5f, 0.5f), new Vector2(1060f, 690f));
            string title = cleared ? $"{level.DisplayName}通关" : "血糖防线失守";
            string rewardLine = quizProgress.SelectedReward == RewardKind.None ? string.Empty : $"\n奖励：{RewardLabel(quizProgress.SelectedReward)}";
            string body = cleared
                ? $"你守住了{level.DisplayName}。\n剩余生命：{lives}\n健康小测：{quizProgress.CorrectAnswers}/{quizProgress.TotalQuestions}{rewardLine}"
                : "糖块突破过多，血糖防线暂时失守。\n重新挑战时，可以先用苦瓜炮塔铺场，再升级关键位置。";

            CreateText(currentPanel.transform, title, 58, FontStyle.Bold, cleared ? new Color(0.1f, 0.55f, 0.36f) : new Color(0.76f, 0.27f, 0.22f), new Vector2(0f, 212f), new Vector2(860f, 90f));
            CreateText(currentPanel.transform, body, 32, FontStyle.Normal, new Color(0.12f, 0.34f, 0.31f), new Vector2(0f, 42f), new Vector2(860f, 230f));
            if (cleared && level.Number < levels.Count)
            {
                CreateButton(currentPanel.transform, "下一关", new Vector2(-260f, -230f), new Vector2(230f, 78f), new Color(0.16f, 0.67f, 0.55f), StartNextLevel);
                CreateButton(currentPanel.transform, "重玩本关", new Vector2(0f, -230f), new Vector2(230f, 78f), new Color(0.72f, 0.64f, 0.24f), RestartCurrentLevel);
                CreateButton(currentPanel.transform, "返回菜单", new Vector2(260f, -230f), new Vector2(230f, 78f), new Color(0.34f, 0.67f, 0.78f), ShowMenu);
            }
            else
            {
                CreateButton(currentPanel.transform, "重玩本关", new Vector2(-190f, -230f), new Vector2(260f, 78f), new Color(0.16f, 0.67f, 0.55f), RestartCurrentLevel);
                CreateButton(currentPanel.transform, "返回菜单", new Vector2(190f, -230f), new Vector2(260f, 78f), new Color(0.34f, 0.67f, 0.78f), ShowMenu);
            }
        }

        private string RewardLabel(RewardKind reward)
        {
            return reward switch
            {
                RewardKind.TowerEnhancement => "炮塔强化",
                RewardKind.ItemSupply => "道具补给",
                _ => "未选择"
            };
        }

        private void UpdateHud(string hint = null)
        {
            if (livesText != null)
            {
                livesText.text = $"生命 {Mathf.Max(0, lives)}";
            }

            if (coinsText != null && wallet != null)
            {
                coinsText.text = $"金币 {wallet.Coins}";
            }

            if (waveText != null)
            {
                waveText.text = $"第 {Mathf.Max(1, currentWave)}/{level.Waves.Count} 波";
            }

            if (selectedText != null)
            {
                TowerDefinition tower = level.GetTower(selectedTower);
                selectedText.text = sellMode
                    ? "当前：出售模式  |  S 切换"
                    : $"当前：{tower.DisplayName}  |  1/2/3选塔  B建塔  U升级  D推荐";
            }

            if (itemStormText != null && inventory != null)
            {
                itemStormText.text = $"I  胰岛素风暴\n库存 x{inventory.GetStock(ItemKind.InsulinStorm)}";
            }

            if (itemFiberText != null && inventory != null)
            {
                itemFiberText.text = $"F  膳食纤维网\n库存 x{inventory.GetStock(ItemKind.FiberNet)}";
            }

            if (hint != null && hintText != null)
            {
                hintText.text = hint;
            }
        }

        private void SetScreen(GameScreen screen)
        {
            activeScreen = screen;
            Time.timeScale = battleSpeed.Reset();
            if (root != null)
            {
                RuntimeObjectCleanup.ClearChildren(root);
                currentPanel = null;
            }
            else if (currentPanel != null)
            {
                RuntimeObjectCleanup.DestroyObject(currentPanel);
                currentPanel = null;
            }
        }

        private void ClearPanelOnly()
        {
            if (currentPanel != null)
            {
                RuntimeObjectCleanup.DestroyObject(currentPanel);
                currentPanel = null;
            }
        }

        private void ClearWorld()
        {
            StopAllCoroutines();
            foreach (ProjectileController projectile in FindObjectsByType<ProjectileController>(FindObjectsInactive.Exclude))
            {
                if (projectile != null)
                {
                    RuntimeObjectCleanup.DestroyObject(projectile.gameObject);
                }
            }

            foreach (GameObject worldObject in worldObjects)
            {
                if (worldObject != null)
                {
                    RuntimeObjectCleanup.DestroyObject(worldObject);
                }
            }

            worldObjects.Clear();
            activeEnemies.Clear();
            slots.Clear();
            previewedTowerSlot = null;
            rangePreview = null;
            rangePreviewFill = null;
            rangePreviewRing = null;
            slowOverlay = null;
            slowOverlayTimer = 0f;
        }

        private GameObject CreateWorldObject(string objectName)
        {
            GameObject gameObject = new GameObject(objectName);
            worldObjects.Add(gameObject);
            return gameObject;
        }

        private void DrawPath(IReadOnlyList<Vector2> points, float width, Color color, string objectName, float z)
        {
            GameObject lineObject = CreateWorldObject(objectName);
            LineRenderer line = lineObject.AddComponent<LineRenderer>();
            line.positionCount = points.Count;
            line.useWorldSpace = true;
            line.startWidth = width;
            line.endWidth = width;
            line.numCapVertices = 18;
            line.numCornerVertices = 18;
            line.material = new Material(Shader.Find("Sprites/Default"));
            line.startColor = color;
            line.endColor = color;
            line.sortingOrder = -8;
            for (int i = 0; i < points.Count; i++)
            {
                line.SetPosition(i, new Vector3(points[i].x, points[i].y, z));
            }
        }

        private void CreateDecorations()
        {
            Vector2[] redCells =
            {
                new Vector2(-7.4f, 2.3f),
                new Vector2(-5.2f, 1.8f),
                new Vector2(-2.8f, 2.8f),
                new Vector2(1.1f, 2.3f),
                new Vector2(3.4f, 2.65f),
                new Vector2(6.8f, 2.75f),
                new Vector2(-7.8f, -3.75f),
                new Vector2(-1.0f, -3.2f),
                new Vector2(5.3f, -3.4f)
            };

            foreach (Vector2 position in redCells)
            {
                GameObject cell = CreateWorldObject("RedBloodCell");
                cell.transform.position = new Vector3(position.x, position.y, 0.3f);
                cell.transform.localScale = new Vector3(0.62f, 0.36f, 1f);
                cell.transform.rotation = Quaternion.Euler(0f, 0f, Random.Range(-28f, 28f));
                SpriteRenderer renderer = cell.AddComponent<SpriteRenderer>();
                renderer.sprite = RuntimeSpriteFactory.Circle;
                renderer.color = new Color(0.95f, 0.28f, 0.28f, 0.28f);
                renderer.sortingOrder = -18;
            }
        }

        private void CreateWorldPulse(Color color, float scale, float lifetime)
        {
            GameObject pulse = CreateWorldObject("Pulse");
            pulse.transform.position = new Vector3(0f, 0f, -0.5f);
            pulse.transform.localScale = new Vector3(scale, scale, 1f);
            SpriteRenderer renderer = pulse.AddComponent<SpriteRenderer>();
            renderer.sprite = RuntimeSpriteFactory.Circle;
            renderer.color = color;
            Destroy(pulse, lifetime);
        }

        private void ShowSlowOverlay(float duration)
        {
            if (slowOverlay == null)
            {
                slowOverlay = CreateWorldObject("FiberNetOverlay");
                slowOverlay.transform.position = new Vector3(0f, 0f, -0.45f);
                slowOverlay.transform.localScale = new Vector3(16f, 8.4f, 1f);
                SpriteRenderer renderer = slowOverlay.AddComponent<SpriteRenderer>();
                renderer.sprite = RuntimeSpriteFactory.Square;
                renderer.color = new Color(0.34f, 0.95f, 0.72f, 0.18f);
            }

            slowOverlayTimer = duration;
        }

        private void ShowRangePreview(Vector3 position, TowerDefinition tower)
        {
            if (rangePreview == null)
            {
                rangePreview = CreateWorldObject("RangePreview");
                rangePreview.transform.position = new Vector3(position.x, position.y, -0.25f);

                GameObject fillObject = new GameObject("Fill");
                fillObject.transform.SetParent(rangePreview.transform, false);
                rangePreviewFill = fillObject.AddComponent<SpriteRenderer>();
                rangePreviewFill.sprite = RuntimeSpriteFactory.Circle;
                rangePreviewFill.sortingOrder = 0;

                GameObject ringObject = new GameObject("Ring");
                ringObject.transform.SetParent(rangePreview.transform, false);
                ringObject.transform.localPosition = new Vector3(0f, 0f, -0.01f);
                rangePreviewRing = ringObject.AddComponent<SpriteRenderer>();
                rangePreviewRing.sprite = RuntimeSpriteFactory.Ring;
                rangePreviewRing.sortingOrder = 1;
            }

            RangePreviewStyle style = RangePreviewStyle.ForTower(tower);
            rangePreview.transform.position = new Vector3(position.x, position.y, -0.25f);
            rangePreview.transform.localScale = new Vector3(style.Diameter, style.Diameter, 1f);
            rangePreviewFill.color = style.FillColor;
            rangePreviewRing.color = style.RingColor;
            rangePreview.SetActive(true);
        }

        private void HideRangePreview()
        {
            if (rangePreview != null)
            {
                rangePreview.SetActive(false);
            }
        }

        private void CreateDimOverlay()
        {
            GameObject dim = new GameObject("DimOverlay");
            dim.transform.SetParent(root, false);
            RectTransform rect = dim.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            Image image = dim.AddComponent<Image>();
            image.color = new Color(0.04f, 0.16f, 0.14f, 0.32f);
            currentPanel = dim;
        }

        private GameObject CreatePanel(string objectName, Transform parent, Color color, Vector2 anchor, Vector2 size)
        {
            GameObject panel = new GameObject(objectName);
            panel.transform.SetParent(parent, false);
            RectTransform rect = panel.AddComponent<RectTransform>();
            rect.sizeDelta = size;
            SetAnchored(rect, anchor, Vector2.zero);
            Image image = panel.AddComponent<Image>();
            image.sprite = RuntimeSpriteFactory.RoundedRect;
            image.type = Image.Type.Sliced;
            image.color = color;
            Shadow shadow = panel.AddComponent<Shadow>();
            shadow.effectColor = new Color(0.03f, 0.16f, 0.14f, 0.14f);
            shadow.effectDistance = new Vector2(0f, -4f);
            return panel;
        }

        private Text CreateText(Transform parent, string text, int size, FontStyle style, Color color, Vector2 position, Vector2 dimensions, TextAnchor anchor = TextAnchor.MiddleCenter)
        {
            GameObject textObject = new GameObject("Text");
            textObject.transform.SetParent(parent, false);
            RectTransform rect = textObject.AddComponent<RectTransform>();
            rect.sizeDelta = dimensions;
            rect.anchoredPosition = position;
            Text textComponent = textObject.AddComponent<Text>();
            textComponent.text = text;
            textComponent.font = uiFont;
            textComponent.fontSize = size;
            textComponent.fontStyle = style;
            textComponent.alignment = anchor;
            textComponent.color = color;
            textComponent.horizontalOverflow = HorizontalWrapMode.Wrap;
            textComponent.verticalOverflow = VerticalWrapMode.Overflow;
            textComponent.resizeTextForBestFit = true;
            textComponent.resizeTextMinSize = Mathf.Max(12, size - 9);
            textComponent.resizeTextMaxSize = size;
            return textComponent;
        }

        private Button CreateButton(Transform parent, string label, Vector2 position, Vector2 size, Color color, UnityEngine.Events.UnityAction action)
        {
            GameObject buttonObject = new GameObject(label);
            buttonObject.transform.SetParent(parent, false);
            RectTransform rect = buttonObject.AddComponent<RectTransform>();
            rect.sizeDelta = size;
            rect.anchoredPosition = position;
            Image image = buttonObject.AddComponent<Image>();
            image.sprite = RuntimeSpriteFactory.RoundedRect;
            image.type = Image.Type.Sliced;
            image.color = color;
            Button button = buttonObject.AddComponent<Button>();
            ColorBlock colors = button.colors;
            colors.normalColor = color;
            colors.highlightedColor = Color.Lerp(color, Color.white, 0.18f);
            colors.pressedColor = Color.Lerp(color, Color.black, 0.12f);
            colors.selectedColor = colors.highlightedColor;
            button.colors = colors;
            button.onClick.AddListener(() =>
            {
                SugarDefenseAudio.Play(SugarDefenseSfx.UiClick, 0.75f);
                action?.Invoke();
            });

            Text text = CreateText(buttonObject.transform, label, 23, FontStyle.Bold, Color.white, Vector2.zero, size);
            text.raycastTarget = false;
            Shadow shadow = buttonObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0.02f, 0.14f, 0.12f, 0.18f);
            shadow.effectDistance = new Vector2(0f, -3f);
            return button;
        }

        private void RestyleCatalogButton(Button button, Color accent, Color textColor, int fontSize)
        {
            if (button == null)
            {
                return;
            }

            Color normal = Color.Lerp(new Color(0.96f, 1f, 0.98f, 0.93f), accent, 0.08f);
            Image image = button.GetComponent<Image>();
            if (image != null)
            {
                image.color = normal;
            }

            ColorBlock colors = button.colors;
            colors.normalColor = normal;
            colors.highlightedColor = Color.Lerp(normal, accent, 0.14f);
            colors.pressedColor = Color.Lerp(normal, accent, 0.26f);
            colors.selectedColor = colors.highlightedColor;
            button.colors = colors;

            Text text = button.GetComponentInChildren<Text>();
            if (text != null)
            {
                text.color = textColor;
                text.fontSize = fontSize;
                text.resizeTextMinSize = Mathf.Max(12, fontSize - 4);
                text.resizeTextMaxSize = fontSize;
            }

            Shadow shadow = button.GetComponent<Shadow>();
            if (shadow != null)
            {
                shadow.effectColor = new Color(0.03f, 0.16f, 0.14f, 0.10f);
                shadow.effectDistance = new Vector2(0f, -2f);
            }

            RectTransform buttonRect = button.GetComponent<RectTransform>();
            if (buttonRect == null)
            {
                return;
            }

            GameObject accentObject = new GameObject("Accent");
            accentObject.transform.SetParent(button.transform, false);
            RectTransform accentRect = accentObject.AddComponent<RectTransform>();
            accentRect.sizeDelta = new Vector2(5f, buttonRect.sizeDelta.y - 18f);
            accentRect.anchoredPosition = new Vector2(-buttonRect.sizeDelta.x * 0.5f + 9f, 0f);
            Image accentImage = accentObject.AddComponent<Image>();
            accentImage.sprite = RuntimeSpriteFactory.RoundedRect;
            accentImage.type = Image.Type.Sliced;
            accentImage.color = new Color(accent.r, accent.g, accent.b, 0.82f);
            accentImage.raycastTarget = false;
            accentObject.transform.SetAsFirstSibling();
        }

        private void DecorateButtonWithIcon(Button button, Sprite icon, Vector2 iconSize)
        {
            if (button == null)
            {
                return;
            }

            Text text = button.GetComponentInChildren<Text>();
            if (text != null)
            {
                RectTransform buttonRect = button.GetComponent<RectTransform>();
                RectTransform textRect = text.GetComponent<RectTransform>();
                float width = buttonRect != null ? buttonRect.sizeDelta.x : textRect.sizeDelta.x;
                float height = buttonRect != null ? buttonRect.sizeDelta.y : textRect.sizeDelta.y;
                textRect.sizeDelta = new Vector2(Mathf.Max(72f, width - 86f), height - 8f);
                textRect.anchoredPosition = new Vector2(36f, -1f);
                text.alignment = TextAnchor.MiddleLeft;
                text.fontSize = 18;
                text.resizeTextMinSize = 13;
                text.resizeTextMaxSize = 18;
            }

            if (icon == null)
            {
                return;
            }

            GameObject iconObject = new GameObject("Icon");
            iconObject.transform.SetParent(button.transform, false);
            RectTransform iconRect = iconObject.AddComponent<RectTransform>();
            iconRect.sizeDelta = iconSize;
            RectTransform sourceRect = button.GetComponent<RectTransform>();
            float buttonWidth = sourceRect != null ? sourceRect.sizeDelta.x : 220f;
            iconRect.anchoredPosition = new Vector2(-buttonWidth * 0.5f + 38f, 0f);
            Image iconImage = iconObject.AddComponent<Image>();
            iconImage.sprite = icon;
            iconImage.preserveAspect = true;
            iconImage.raycastTarget = false;
            iconImage.color = Color.white;
        }

        private void SetAnchored(RectTransform rect, Vector2 anchor, Vector2 position)
        {
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = anchor;
            rect.anchoredPosition = position;
        }

        private Font CreateUIFont()
        {
            string[] fontNames =
            {
                "PingFang SC",
                "Heiti SC",
                "Songti SC",
                "Arial Unicode MS",
                "Arial"
            };

            return Font.CreateDynamicFontFromOSFont(fontNames, 28);
        }
    }
}
