using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using TMPro;
using Cobra.UI;

namespace Cobra.Editor
{
    /// <summary>
    /// Editor utility to generate all screen prefabs with proper hierarchy and components
    /// </summary>
    public class ScreenPrefabFactory
    {
        private const string SCREENS_PREFAB_PATH = "Assets/Resources/Prefabs/Screens/";
        private const string FELT_900_NAME = "felt900";
        private const string IVORY_100_NAME = "ivory100";
        private const string GOLD_500_NAME = "gold500";

        [MenuItem("Cobra/Create Prefabs/Generate All Screen Prefabs")]
        public static void GenerateAllScreenPrefabs()
        {
            // Ensure folder exists
            if (!AssetDatabase.IsValidFolder(SCREENS_PREFAB_PATH))
            {
                string parentPath = "Assets/_Cobra/Prefabs";
                if (!AssetDatabase.IsValidFolder(parentPath))
                {
                    AssetDatabase.CreateFolder("Assets/_Cobra", "Prefabs");
                }
                AssetDatabase.CreateFolder(parentPath, "Screens");
            }

            // Generate each screen prefab
            GenerateSplashScreen();
            GenerateHomeScreen();
            GenerateMatchmakingScreen();
            GenerateCreateTableScreen();
            GenerateLobbyScreen();
            GenerateDealingScreen();
            GenerateGameScreen();
            GenerateDeclareScreen();
            GenerateResultsScreen();
            GenerateTournamentScreen();
            GenerateRulesScreen();
            GenerateProfileScreen();
            GenerateStoreScreen();
            GenerateFriendsScreen();
            GenerateSettingsScreen();

            Debug.Log("✅ All screen prefabs generated successfully!");
            AssetDatabase.Refresh();
        }

        private static void GenerateSplashScreen()
        {
            var root = CreateScreenRoot("SplashScreen");
            root.name = "SplashScreen";

            // Add CanvasGroup for fade animations
            root.AddComponent<CanvasGroup>();

            // Add screen script component
            root.AddComponent<SplashScreen>();

            // Felt background
            var felt = CreateImageChild(root, "Felt", Color.black, new Vector2(540, 960), Vector2.zero);
            SetImageColor(felt, FELT_900_NAME);

            // Safe area container
            var safeArea = new GameObject("SafeArea").AddComponent<RectTransform>();
            safeArea.SetParent(root.GetComponent<RectTransform>(), false);
            safeArea.anchorMin = Vector2.zero;
            safeArea.anchorMax = Vector2.one;
            safeArea.offsetMin = Vector2.zero;
            safeArea.offsetMax = Vector2.zero;
            safeArea.gameObject.AddComponent<SafeAreaFitter>();

            // Eyebrow text
            var eyebrow = CreateTextChild(safeArea.gameObject, "Eyebrow", "LEAST COUNT · SINCE 2024", 10);
            eyebrow.rectTransform.anchoredPosition = new Vector2(0, 850);
            SetTextColor(eyebrow, GOLD_500_NAME);
            eyebrow.alignment = TextAlignmentOptions.Center;

            // Cobra logo (placeholder)
            var logo = CreateImageChild(safeArea.gameObject, "CobraLogo", Color.white);
            logo.rectTransform.sizeDelta = new Vector2(180, 180);
            logo.rectTransform.anchoredPosition = new Vector2(0, 300);

            // Wordmark
            var wordmark = CreateTextChild(safeArea.gameObject, "Wordmark", "COBRA", 72);
            wordmark.rectTransform.anchoredPosition = new Vector2(0, 100);
            SetTextColor(wordmark, GOLD_500_NAME);
            wordmark.alignment = TextAlignmentOptions.Center;
            wordmark.fontStyle = FontStyles.Bold;

            // Tagline
            var tagline = CreateTextChild(safeArea.gameObject, "Tagline", "Know when to fold. Strike when it counts.", 18);
            tagline.rectTransform.anchoredPosition = new Vector2(0, -100);
            tagline.rectTransform.sizeDelta = new Vector2(800, 100);
            SetTextColor(tagline, IVORY_100_NAME);
            tagline.alignment = TextAlignmentOptions.Center;
            tagline.fontStyle = FontStyles.Italic;

            // Enter button
            var enterBtn = CreateButtonChild(safeArea.gameObject, "EnterButton", "ENTER");
            enterBtn.anchoredPosition = new Vector2(0, -500);

            SavePrefab(root, "SplashScreen");
        }

        private static void GenerateHomeScreen()
        {
            var root = CreateScreenRoot("HomeScreen");
            root.name = "HomeScreen";
            root.AddComponent<CanvasGroup>();

            // Add screen script component
            root.AddComponent<HomeScreen>();

            // Felt background
            CreateImageChild(root, "Felt", Color.black, new Vector2(540, 960), Vector2.zero);

            // Safe area
            var safeArea = new GameObject("SafeArea").AddComponent<RectTransform>();
            safeArea.SetParent(root.GetComponent<RectTransform>(), false);
            safeArea.anchorMin = Vector2.zero;
            safeArea.anchorMax = Vector2.one;
            safeArea.offsetMin = Vector2.zero;
            safeArea.offsetMax = Vector2.zero;
            safeArea.gameObject.AddComponent<SafeAreaFitter>();

            // TopBar placeholder
            var topBar = new GameObject("TopBar").AddComponent<RectTransform>();
            topBar.SetParent(safeArea, false);
            topBar.anchorMin = new Vector2(0, 1);
            topBar.anchorMax = new Vector2(1, 1);
            topBar.sizeDelta = new Vector2(0, 56);
            topBar.anchoredPosition = new Vector2(0, -28);

            // Content scroll area (placeholder)
            var content = new GameObject("Content").AddComponent<RectTransform>();
            content.SetParent(safeArea, false);
            content.anchorMin = new Vector2(0, 0);
            content.anchorMax = new Vector2(1, 0.85f);
            content.offsetMin = new Vector2(16, 16);
            content.offsetMax = new Vector2(-16, -16);

            // Title
            var title = CreateTextChild(content.gameObject, "Title", "COBRA", 28);
            title.rectTransform.anchoredPosition = new Vector2(0, -50);

            // Mode grid placeholder
            var modeGrid = new GameObject("ModeGrid").AddComponent<GridLayoutGroup>();
            modeGrid.GetComponent<RectTransform>().SetParent(content, false);
            modeGrid.cellSize = new Vector2(480, 120);
            modeGrid.spacing = new Vector2(16, 16);

            SavePrefab(root, "HomeScreen");
        }

        private static void GenerateMatchmakingScreen()
        {
            var root = CreateScreenRoot("MatchmakingScreen");
            root.name = "MatchmakingScreen";
            root.AddComponent<CanvasGroup>();

            // Add screen script component
            root.AddComponent<MatchmakingScreen>();

            // Felt background
            CreateImageChild(root, "Felt", Color.black);

            // Safe area
            var safeArea = new GameObject("SafeArea").AddComponent<RectTransform>();
            safeArea.SetParent(root.GetComponent<RectTransform>(), false);
            safeArea.anchorMin = Vector2.zero;
            safeArea.anchorMax = Vector2.one;
            safeArea.offsetMin = Vector2.zero;
            safeArea.offsetMax = Vector2.zero;
            safeArea.gameObject.AddComponent<SafeAreaFitter>();

            // Content
            var content = new GameObject("Content").AddComponent<VerticalLayoutGroup>();
            content.GetComponent<RectTransform>().SetParent(safeArea, false);
            content.childForceExpandHeight = false;
            content.childForceExpandWidth = false;
            content.spacing = 24;
            content.padding = new RectOffset(24, 24, 24, 24);

            // Status label
            var statusLabel = CreateTextChild(content.gameObject, "StatusLabel", "Finding players...", 20);

            // Seat avatars
            var avatarsContainer = new GameObject("SeatAvatars").AddComponent<HorizontalLayoutGroup>();
            avatarsContainer.GetComponent<RectTransform>().SetParent(content.transform, false);
            avatarsContainer.spacing = 16;

            for (int i = 0; i < 4; i++)
            {
                var avatar = CreateImageChild(avatarsContainer.gameObject, $"Avatar{i}", Color.gray, new Vector2(64, 64), Vector2.zero);
            }

            // Cancel button
            var cancelBtn = CreateButtonChild(safeArea.gameObject, "CancelButton", "CANCEL");
            cancelBtn.anchorMin = new Vector2(0.5f, 0);
            cancelBtn.anchorMax = new Vector2(0.5f, 0);
            cancelBtn.anchoredPosition = new Vector2(0, 34);

            SavePrefab(root, "MatchmakingScreen");
        }

        private static void GenerateLobbyScreen()
        {
            var root = CreateScreenRoot("LobbyScreen");
            root.name = "LobbyScreen";
            root.AddComponent<CanvasGroup>();

            // Add screen script component
            root.AddComponent<LobbyScreen>();

            // Felt background
            CreateImageChild(root, "Felt", Color.black);

            // Safe area
            var safeArea = new GameObject("SafeArea").AddComponent<RectTransform>();
            safeArea.SetParent(root.GetComponent<RectTransform>(), false);
            safeArea.anchorMin = Vector2.zero;
            safeArea.anchorMax = Vector2.one;
            safeArea.offsetMin = Vector2.zero;
            safeArea.offsetMax = Vector2.zero;
            safeArea.gameObject.AddComponent<SafeAreaFitter>();

            // Title
            var title = CreateTextChild(safeArea.gameObject, "Title", "Classic · 4 seats", 28);
            title.rectTransform.anchorMin = new Vector2(0.5f, 1);
            title.rectTransform.anchorMax = new Vector2(0.5f, 1);
            title.rectTransform.anchoredPosition = new Vector2(0, -100);

            // Seat rows container
            var seatsContainer = new GameObject("SeatsContainer").AddComponent<VerticalLayoutGroup>();
            seatsContainer.GetComponent<RectTransform>().SetParent(safeArea, false);
            seatsContainer.GetComponent<RectTransform>().anchorMin = new Vector2(0, 0.5f);
            seatsContainer.GetComponent<RectTransform>().anchorMax = new Vector2(1, 1);
            seatsContainer.spacing = 12;
            seatsContainer.padding = new RectOffset(24, 24, 200, 24);
            seatsContainer.childForceExpandWidth = false;
            seatsContainer.childForceExpandHeight = false;

            // Seat rows (placeholder - will be populated at runtime)
            for (int i = 0; i < 4; i++)
            {
                var row = new GameObject($"SeatRow{i}").AddComponent<HorizontalLayoutGroup>();
                row.GetComponent<RectTransform>().SetParent(seatsContainer.transform, false);
                row.GetComponent<RectTransform>().sizeDelta = new Vector2(480, 64);
            }

            // Start button
            var startBtn = CreateButtonChild(safeArea.gameObject, "StartButton", "START");
            startBtn.anchorMin = new Vector2(0.5f, 0);
            startBtn.anchorMax = new Vector2(0.5f, 0);
            startBtn.anchoredPosition = new Vector2(0, 60);

            SavePrefab(root, "LobbyScreen");
        }

        private static void GenerateDealingScreen()
        {
            var root = CreateScreenRoot("DealingScreen");
            root.name = "DealingScreen";
            root.AddComponent<CanvasGroup>();

            // Add screen script component
            root.AddComponent<DealingScreen>();

            // Felt background
            CreateImageChild(root, "Felt", Color.black);

            // Safe area
            var safeArea = new GameObject("SafeArea").AddComponent<RectTransform>();
            safeArea.SetParent(root.GetComponent<RectTransform>(), false);
            safeArea.anchorMin = Vector2.zero;
            safeArea.anchorMax = Vector2.one;
            safeArea.offsetMin = Vector2.zero;
            safeArea.offsetMax = Vector2.zero;
            safeArea.gameObject.AddComponent<SafeAreaFitter>();

            // Deck placeholder
            var deck = CreateImageChild(safeArea.gameObject, "Deck", Color.white, new Vector2(116, 164), Vector2.zero);
            deck.rectTransform.anchoredPosition = new Vector2(0, 200);

            // Caption
            var caption = CreateTextChild(safeArea.gameObject, "Caption", "Shuffling...", 20);
            caption.rectTransform.anchoredPosition = new Vector2(0, -800);
            SetTextColor(caption, IVORY_100_NAME);

            // Wild joker pill (will be animated)
            var wildPill = CreateImageChild(safeArea.gameObject, "WildJokerPill", Color.black, new Vector2(280, 48), Vector2.zero);
            wildPill.rectTransform.anchoredPosition = new Vector2(0, -400);

            SavePrefab(root, "DealingScreen");
        }

        private static void GenerateGameScreen()
        {
            var root = CreateScreenRoot("GameScreen");
            root.name = "GameScreen";
            root.AddComponent<CanvasGroup>();

            // Add screen script component
            root.AddComponent<GameScreen>();

            // Felt background
            CreateImageChild(root, "Felt", Color.black);

            // Safe area
            var safeArea = new GameObject("SafeArea").AddComponent<RectTransform>();
            safeArea.SetParent(root.GetComponent<RectTransform>(), false);
            safeArea.anchorMin = Vector2.zero;
            safeArea.anchorMax = Vector2.one;
            safeArea.offsetMin = Vector2.zero;
            safeArea.offsetMax = Vector2.zero;
            safeArea.gameObject.AddComponent<SafeAreaFitter>();

            // Top HUD
            var hud = new GameObject("TopHUD").AddComponent<HorizontalLayoutGroup>();
            hud.GetComponent<RectTransform>().SetParent(safeArea, false);
            hud.GetComponent<RectTransform>().anchorMin = new Vector2(0, 1);
            hud.GetComponent<RectTransform>().anchorMax = new Vector2(1, 1);
            hud.GetComponent<RectTransform>().sizeDelta = new Vector2(1080, 56);
            hud.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -28);
            hud.padding = new RectOffset(16, 16, 8, 8);

            // Round label
            var roundLabel = CreateTextChild(hud.gameObject, "RoundLabel", "ROUND 3 · CLASSIC", 16);

            // Timer
            var timerLabel = CreateTextChild(hud.gameObject, "Timer", "00:24", 16);

            // Opponent cards
            var opponents = new GameObject("Opponents").AddComponent<HorizontalLayoutGroup>();
            opponents.GetComponent<RectTransform>().SetParent(safeArea, false);
            opponents.GetComponent<RectTransform>().anchorMin = new Vector2(0, 0.85f);
            opponents.GetComponent<RectTransform>().anchorMax = new Vector2(1, 1);
            opponents.spacing = 16;
            opponents.padding = new RectOffset(16, 16, 8, 8);

            for (int i = 0; i < 3; i++)
            {
                new GameObject($"OpponentCard{i}").AddComponent<RectTransform>().SetParent(opponents.transform, false);
            }

            // Table center (draw + discard piles)
            var tableCenter = new GameObject("TableCenter").AddComponent<RectTransform>();
            tableCenter.SetParent(safeArea, false);
            tableCenter.anchorMin = new Vector2(0, 0.3f);
            tableCenter.anchorMax = new Vector2(1, 0.7f);
            tableCenter.offsetMin = new Vector2(16, 16);
            tableCenter.offsetMax = new Vector2(-16, -16);

            var drawPile = CreateImageChild(tableCenter.gameObject, "DrawPile", Color.white, new Vector2(116, 164), Vector2.zero);
            var discardPile = CreateImageChild(tableCenter.gameObject, "DiscardPile", Color.white, new Vector2(116, 164), Vector2.zero);
            drawPile.rectTransform.anchoredPosition = new Vector2(-150, 0);
            discardPile.rectTransform.anchoredPosition = new Vector2(150, 0);

            // Hand container
            var hand = new GameObject("Hand").AddComponent<HorizontalLayoutGroup>();
            hand.GetComponent<RectTransform>().SetParent(safeArea, false);
            hand.GetComponent<RectTransform>().anchorMin = new Vector2(0, 0);
            hand.GetComponent<RectTransform>().anchorMax = new Vector2(1, 0.2f);
            hand.spacing = 8;
            hand.padding = new RectOffset(16, 16, 8, 8);

            // Action buttons
            var actionBar = new GameObject("ActionBar").AddComponent<HorizontalLayoutGroup>();
            actionBar.GetComponent<RectTransform>().SetParent(safeArea, false);
            actionBar.GetComponent<RectTransform>().anchorMin = new Vector2(0, 0);
            actionBar.GetComponent<RectTransform>().anchorMax = new Vector2(1, 0.15f);
            actionBar.spacing = 16;
            actionBar.padding = new RectOffset(16, 16, 8, 8);

            // Action buttons
            var discardBtn = CreateButtonChild(actionBar.gameObject, "DiscardButton", "DISCARD");
            var declareBtn = CreateButtonChild(actionBar.gameObject, "DeclareButton", "DECLARE");

            SavePrefab(root, "GameScreen");
        }

        private static void GenerateDeclareScreen()
        {
            var root = CreateScreenRoot("DeclareScreen");
            root.name = "DeclareScreen";
            root.AddComponent<CanvasGroup>();

            // Add screen script component
            root.AddComponent<DeclareScreen>();

            // Dark felt background
            var felt = CreateImageChild(root, "Felt", Color.black);
            felt.color = new Color(0.02f, 0.05f, 0.03f, 0.95f);

            // Safe area
            var safeArea = new GameObject("SafeArea").AddComponent<RectTransform>();
            safeArea.SetParent(root.GetComponent<RectTransform>(), false);
            safeArea.anchorMin = Vector2.zero;
            safeArea.anchorMax = Vector2.one;
            safeArea.offsetMin = Vector2.zero;
            safeArea.offsetMax = Vector2.zero;
            safeArea.gameObject.AddComponent<SafeAreaFitter>();

            // Vignette
            var vignette = CreateImageChild(safeArea.gameObject, "Vignette", Color.black, new Vector2(1080, 1920), Vector2.zero);
            vignette.color = new Color(0, 0, 0, 0.75f);

            // Center content
            var center = new GameObject("CenterContent").AddComponent<RectTransform>();
            center.SetParent(safeArea, false);
            center.anchorMin = Vector2.zero;
            center.anchorMax = Vector2.one;

            // COBRA text
            var cobraText = CreateTextChild(center.gameObject, "CobraText", "COBRA!", 92);
            cobraText.rectTransform.anchoredPosition = new Vector2(0, 200);
            SetTextColor(cobraText, GOLD_500_NAME);
            cobraText.alignment = TextAlignmentOptions.Center;
            cobraText.fontStyle = FontStyles.Bold;

            // Hand pill
            var handPill = CreateTextChild(center.gameObject, "HandPill", "HAND · 8", 24);
            handPill.rectTransform.anchoredPosition = new Vector2(0, 0);
            SetTextColor(handPill, GOLD_500_NAME);
            handPill.alignment = TextAlignmentOptions.Center;

            // Buttons
            var confirmBtn = CreateButtonChild(center.gameObject, "ConfirmButton", "CONFIRM");
            confirmBtn.anchoredPosition = new Vector2(-150, -400);

            var cancelBtn = CreateButtonChild(center.gameObject, "CancelButton", "CANCEL");
            cancelBtn.anchoredPosition = new Vector2(150, -400);

            SavePrefab(root, "DeclareScreen");
        }

        private static void GenerateResultsScreen()
        {
            var root = CreateScreenRoot("ResultsScreen");
            root.name = "ResultsScreen";
            root.AddComponent<CanvasGroup>();

            // Add screen script component
            root.AddComponent<ResultsScreen>();

            // Felt background
            CreateImageChild(root, "Felt", Color.black);

            // Safe area
            var safeArea = new GameObject("SafeArea").AddComponent<RectTransform>();
            safeArea.SetParent(root.GetComponent<RectTransform>(), false);
            safeArea.anchorMin = Vector2.zero;
            safeArea.anchorMax = Vector2.one;
            safeArea.offsetMin = Vector2.zero;
            safeArea.offsetMax = Vector2.zero;
            safeArea.gameObject.AddComponent<SafeAreaFitter>();

            // Title
            var title = CreateTextChild(safeArea.gameObject, "Title", "Round 3", 28);
            title.rectTransform.anchorMin = new Vector2(0.5f, 1);
            title.rectTransform.anchorMax = new Vector2(0.5f, 1);
            title.rectTransform.anchoredPosition = new Vector2(0, -100);

            // Outcome banner
            var outcome = CreateTextChild(safeArea.gameObject, "OutcomeBanner", "You called COBRA — you won.", 20);
            outcome.rectTransform.anchorMin = new Vector2(0.5f, 0.9f);
            outcome.rectTransform.anchorMax = new Vector2(0.5f, 0.9f);
            outcome.rectTransform.anchoredPosition = new Vector2(0, -150);
            SetTextColor(outcome, GOLD_500_NAME);

            // Scoreboard
            var scoreboard = new GameObject("Scoreboard").AddComponent<VerticalLayoutGroup>();
            scoreboard.GetComponent<RectTransform>().SetParent(safeArea, false);
            scoreboard.GetComponent<RectTransform>().anchorMin = new Vector2(0, 0.3f);
            scoreboard.GetComponent<RectTransform>().anchorMax = new Vector2(1, 0.85f);
            scoreboard.spacing = 12;
            scoreboard.padding = new RectOffset(24, 24, 24, 24);
            scoreboard.childForceExpandWidth = false;
            scoreboard.childForceExpandHeight = false;

            for (int i = 0; i < 4; i++)
            {
                var row = new GameObject($"PlayerRow{i}").AddComponent<HorizontalLayoutGroup>();
                row.GetComponent<RectTransform>().SetParent(scoreboard.transform, false);
                row.GetComponent<RectTransform>().sizeDelta = new Vector2(480, 80);
            }

            // Next Round button
            var nextBtn = CreateButtonChild(safeArea.gameObject, "NextRoundButton", "NEXT");
            nextBtn.anchorMin = new Vector2(0.5f, 0);
            nextBtn.anchorMax = new Vector2(0.5f, 0);
            nextBtn.anchoredPosition = new Vector2(0, 60);

            SavePrefab(root, "ResultsScreen");
        }

        private static void GenerateCreateTableScreen()
        {
            var root = CreateScreenRoot("CreateTableScreen");
            root.name = "CreateTableScreen";
            root.AddComponent<CanvasGroup>();

            // Add screen script component
            root.AddComponent<CreateTableScreen>();

            // Felt background
            CreateImageChild(root, "Felt", Color.black);

            // Safe area
            var safeArea = new GameObject("SafeArea").AddComponent<RectTransform>();
            safeArea.SetParent(root.GetComponent<RectTransform>(), false);
            safeArea.anchorMin = Vector2.zero;
            safeArea.anchorMax = Vector2.one;
            safeArea.offsetMin = Vector2.zero;
            safeArea.offsetMax = Vector2.zero;
            safeArea.gameObject.AddComponent<SafeAreaFitter>();

            // Title
            var title = CreateTextChild(safeArea.gameObject, "Title", "Create Room", 28);
            title.rectTransform.anchorMin = new Vector2(0.5f, 1);
            title.rectTransform.anchorMax = new Vector2(0.5f, 1);
            title.rectTransform.anchoredPosition = new Vector2(0, -100);

            // Content
            var content = new GameObject("Content").AddComponent<VerticalLayoutGroup>();
            content.GetComponent<RectTransform>().SetParent(safeArea, false);
            content.GetComponent<RectTransform>().anchorMin = new Vector2(0, 0.2f);
            content.GetComponent<RectTransform>().anchorMax = new Vector2(1, 0.9f);
            content.spacing = 24;
            content.padding = new RectOffset(24, 24, 24, 24);
            content.childForceExpandWidth = false;
            content.childForceExpandHeight = false;

            SavePrefab(root, "CreateTableScreen");
        }

        private static void GenerateTournamentScreen()
        {
            var root = CreateScreenRoot("TournamentScreen");
            root.name = "TournamentScreen";
            root.AddComponent<CanvasGroup>();
            root.AddComponent<TournamentScreen>();

            CreateImageChild(root, "Felt", Color.black);

            var safeArea = new GameObject("SafeArea").AddComponent<RectTransform>();
            safeArea.SetParent(root.GetComponent<RectTransform>(), false);
            safeArea.anchorMin = Vector2.zero;
            safeArea.anchorMax = Vector2.one;
            safeArea.offsetMin = Vector2.zero;
            safeArea.offsetMax = Vector2.zero;
            safeArea.gameObject.AddComponent<SafeAreaFitter>();

            var title = CreateTextChild(safeArea.gameObject, "Title", "Tournament", 28);
            title.rectTransform.anchorMin = new Vector2(0.5f, 1);
            title.rectTransform.anchorMax = new Vector2(0.5f, 1);
            title.rectTransform.anchoredPosition = new Vector2(0, -100);

            SavePrefab(root, "TournamentScreen");
        }

        private static void GenerateRulesScreen()
        {
            var root = CreateScreenRoot("RulesScreen");
            root.name = "RulesScreen";
            root.AddComponent<CanvasGroup>();
            root.AddComponent<RulesScreen>();

            CreateImageChild(root, "Felt", Color.black);

            var safeArea = new GameObject("SafeArea").AddComponent<RectTransform>();
            safeArea.SetParent(root.GetComponent<RectTransform>(), false);
            safeArea.anchorMin = Vector2.zero;
            safeArea.anchorMax = Vector2.one;
            safeArea.offsetMin = Vector2.zero;
            safeArea.offsetMax = Vector2.zero;
            safeArea.gameObject.AddComponent<SafeAreaFitter>();

            var title = CreateTextChild(safeArea.gameObject, "Title", "Rules", 28);
            title.rectTransform.anchorMin = new Vector2(0.5f, 1);
            title.rectTransform.anchorMax = new Vector2(0.5f, 1);
            title.rectTransform.anchoredPosition = new Vector2(0, -100);

            SavePrefab(root, "RulesScreen");
        }

        private static void GenerateProfileScreen()
        {
            var root = CreateScreenRoot("ProfileScreen");
            root.name = "ProfileScreen";
            root.AddComponent<CanvasGroup>();
            root.AddComponent<ProfileScreen>();

            CreateImageChild(root, "Felt", Color.black);

            var safeArea = new GameObject("SafeArea").AddComponent<RectTransform>();
            safeArea.SetParent(root.GetComponent<RectTransform>(), false);
            safeArea.anchorMin = Vector2.zero;
            safeArea.anchorMax = Vector2.one;
            safeArea.offsetMin = Vector2.zero;
            safeArea.offsetMax = Vector2.zero;
            safeArea.gameObject.AddComponent<SafeAreaFitter>();

            var title = CreateTextChild(safeArea.gameObject, "Title", "Profile", 28);
            title.rectTransform.anchorMin = new Vector2(0.5f, 1);
            title.rectTransform.anchorMax = new Vector2(0.5f, 1);
            title.rectTransform.anchoredPosition = new Vector2(0, -100);

            SavePrefab(root, "ProfileScreen");
        }

        private static void GenerateStoreScreen()
        {
            var root = CreateScreenRoot("StoreScreen");
            root.name = "StoreScreen";
            root.AddComponent<CanvasGroup>();
            root.AddComponent<StoreScreen>();

            CreateImageChild(root, "Felt", Color.black);

            var safeArea = new GameObject("SafeArea").AddComponent<RectTransform>();
            safeArea.SetParent(root.GetComponent<RectTransform>(), false);
            safeArea.anchorMin = Vector2.zero;
            safeArea.anchorMax = Vector2.one;
            safeArea.offsetMin = Vector2.zero;
            safeArea.offsetMax = Vector2.zero;
            safeArea.gameObject.AddComponent<SafeAreaFitter>();

            var title = CreateTextChild(safeArea.gameObject, "Title", "Store", 28);
            title.rectTransform.anchorMin = new Vector2(0.5f, 1);
            title.rectTransform.anchorMax = new Vector2(0.5f, 1);
            title.rectTransform.anchoredPosition = new Vector2(0, -100);

            SavePrefab(root, "StoreScreen");
        }

        private static void GenerateFriendsScreen()
        {
            var root = CreateScreenRoot("FriendsScreen");
            root.name = "FriendsScreen";
            root.AddComponent<CanvasGroup>();
            root.AddComponent<FriendsScreen>();

            CreateImageChild(root, "Felt", Color.black);

            var safeArea = new GameObject("SafeArea").AddComponent<RectTransform>();
            safeArea.SetParent(root.GetComponent<RectTransform>(), false);
            safeArea.anchorMin = Vector2.zero;
            safeArea.anchorMax = Vector2.one;
            safeArea.offsetMin = Vector2.zero;
            safeArea.offsetMax = Vector2.zero;
            safeArea.gameObject.AddComponent<SafeAreaFitter>();

            var title = CreateTextChild(safeArea.gameObject, "Title", "Friends", 28);
            title.rectTransform.anchorMin = new Vector2(0.5f, 1);
            title.rectTransform.anchorMax = new Vector2(0.5f, 1);
            title.rectTransform.anchoredPosition = new Vector2(0, -100);

            SavePrefab(root, "FriendsScreen");
        }

        private static void GenerateSettingsScreen()
        {
            var root = CreateScreenRoot("SettingsScreen");
            root.name = "SettingsScreen";
            root.AddComponent<CanvasGroup>();
            root.AddComponent<SettingsScreen>();

            CreateImageChild(root, "Felt", Color.black);

            var safeArea = new GameObject("SafeArea").AddComponent<RectTransform>();
            safeArea.SetParent(root.GetComponent<RectTransform>(), false);
            safeArea.anchorMin = Vector2.zero;
            safeArea.anchorMax = Vector2.one;
            safeArea.offsetMin = Vector2.zero;
            safeArea.offsetMax = Vector2.zero;
            safeArea.gameObject.AddComponent<SafeAreaFitter>();

            var title = CreateTextChild(safeArea.gameObject, "Title", "Settings", 28);
            title.rectTransform.anchorMin = new Vector2(0.5f, 1);
            title.rectTransform.anchorMax = new Vector2(0.5f, 1);
            title.rectTransform.anchoredPosition = new Vector2(0, -100);

            SavePrefab(root, "SettingsScreen");
        }

        // ===== Helper Methods =====

        private static GameObject CreateScreenRoot(string name)
        {
            var root = new GameObject(name);

            // Don't add Canvas component - screens are children of main Canvas
            // Add RectTransform and configure it to stretch to fill parent
            var rectTransform = root.AddComponent<RectTransform>();
            rectTransform.anchorMin = Vector2.zero;
            rectTransform.anchorMax = Vector2.one;
            rectTransform.offsetMin = Vector2.zero;
            rectTransform.offsetMax = Vector2.zero;

            return root;
        }

        private static Image CreateImageChild(
            GameObject parent,
            string name,
            Color color,
            Vector2? size = null,
            Vector2? position = null
        )
        {
            var obj = new GameObject(name);
            var image = obj.AddComponent<Image>();
            image.color = color;

            var rect = obj.GetComponent<RectTransform>();
            rect.SetParent(parent.transform, false);

            if (size.HasValue)
                rect.sizeDelta = size.Value;
            if (position.HasValue)
                rect.anchoredPosition = position.Value;

            return image;
        }

        private static TextMeshProUGUI CreateTextChild(
            GameObject parent,
            string name,
            string text,
            int fontSize = 16
        )
        {
            var obj = new GameObject(name);
            var textComp = obj.AddComponent<TextMeshProUGUI>();
            textComp.text = text;
            textComp.fontSize = fontSize;

            var rect = obj.GetComponent<RectTransform>();
            rect.SetParent(parent.transform, false);
            rect.sizeDelta = new Vector2(800, 100);

            return textComp;
        }

        private static void SetImageColor(Image image, string paletteName)
        {
            var palette = AssetDatabase.LoadAssetAtPath<Palette>("Assets/_Cobra/ScriptableObjects/Palette.asset");
            if (palette != null)
            {
                var field = typeof(Palette).GetField(paletteName);
                if (field != null)
                {
                    image.color = (Color)field.GetValue(palette);
                }
            }
        }

        private static void SetTextColor(TextMeshProUGUI text, string paletteName)
        {
            var palette = AssetDatabase.LoadAssetAtPath<Palette>("Assets/_Cobra/ScriptableObjects/Palette.asset");
            if (palette != null)
            {
                var field = typeof(Palette).GetField(paletteName);
                if (field != null)
                {
                    text.color = (Color)field.GetValue(palette);
                }
            }
        }

        private static RectTransform CreateButtonChild(GameObject parent, string name, string label)
        {
            // Create button container
            var buttonObj = new GameObject(name);
            var buttonRect = buttonObj.AddComponent<RectTransform>();
            buttonRect.SetParent(parent.transform, false);
            buttonRect.sizeDelta = new Vector2(260, 44);

            // Add Image for background
            var image = buttonObj.AddComponent<Image>();
            image.color = new Color(0.2f, 0.2f, 0.2f, 0.8f);

            // Add Button component
            var button = buttonObj.AddComponent<Button>();

            // Add text child
            var textObj = new GameObject("Text");
            var textRect = textObj.AddComponent<RectTransform>();
            textRect.SetParent(buttonRect, false);
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;

            var textComp = textObj.AddComponent<TextMeshProUGUI>();
            textComp.text = label;
            textComp.fontSize = 16;
            textComp.alignment = TextAlignmentOptions.Center;
            textComp.color = Color.white;

            return buttonRect;
        }

        private static void SavePrefab(GameObject root, string prefabName)
        {
            string path = SCREENS_PREFAB_PATH + prefabName + ".prefab";
            PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            Debug.Log($"✅ Created prefab: {path}");
        }
    }
}
