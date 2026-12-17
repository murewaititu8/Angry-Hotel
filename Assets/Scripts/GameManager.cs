namespace LanternHollow
{
    using UnityEngine;
    using TMPro;

    public class GameManager : MonoBehaviour
    {
        public enum State { Menu, Playing, Won, Lost }

        [Header("Panels")]
        public GameObject MenuPanel;
        public GameObject HUD;
        public GameObject WinPanel;
        public GameObject LosePanel;

        [Header("Buttons")]
        public UnityEngine.UI.Button StartButton;
        public UnityEngine.UI.Button HUDReplayButton;
        public UnityEngine.UI.Button WinReplayButton;
        public UnityEngine.UI.Button LoseReplayButton;

        [Header("Text")]
        public TMPro.TextMeshProUGUI BirdsText;

        [Header("Prefabs")]
        public GameObject Level01Prefab;
        public GameObject BirdPrefab;

        [Header("Scene")]
        public Transform LaunchAnchor;

        [Header("Launcher")]
        public SlingshotLauncher SlingshotLauncher;

        public static GameManager Instance;

        public State state;
        private int score;
        private int maxScore;
        private TextMeshProUGUI scoreText;
        private AudioSource music;
        private GameObject levelInstance;
        public int birdsRemaining;
        private int targetsAlive;

        private void Awake()
        {
            Instance = this;
            StartButton.onClick.AddListener(StartGame);
            HUDReplayButton.onClick.AddListener(Replay);
            WinReplayButton.onClick.AddListener(Replay);
            LoseReplayButton.onClick.AddListener(Replay);

            CreateBorders();
            StartMusic();
            CreateScoreText();
            ShowMenu();
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        // Build the score text in code, at the top centre of the Canvas, in line with the birds counter.
        private void CreateScoreText()
        {
            Transform canvas = HUD.transform.parent;
            var go = new GameObject("ScoreText");
            go.transform.SetParent(canvas, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 1f);
            rect.anchorMax = new Vector2(0.5f, 1f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(Tuning.ScoreBoxWidth, Tuning.ScoreBoxHeight);
            rect.anchoredPosition = new Vector2(0f, -40f);

            scoreText = go.AddComponent<TextMeshProUGUI>();
            if (BirdsText != null && BirdsText.font != null)
                scoreText.font = BirdsText.font;
            scoreText.fontSize = Tuning.ScoreFontSize;
            scoreText.alignment = TextAlignmentOptions.Center;
            scoreText.richText = true;
            scoreText.raycastTarget = false;
            go.SetActive(false);
        }

        // Create the looping background music. The clip is Assets/Resources/Audio/music_loop.
        private void StartMusic()
        {
            music = gameObject.AddComponent<AudioSource>();
            music.clip = Resources.Load<AudioClip>("Audio/music_loop");
            music.loop = true;
            music.playOnAwake = false;
            music.volume = Tuning.MusicVolume;
            if (music.clip != null)
                music.Play();
            else
                Debug.LogWarning("Music clip not found at Resources/Audio/music_loop");
        }

        // Add points while a round is running. Planks and everything else give 0.
        public void AddScore(int points)
        {
            if (state != State.Playing || points <= 0) return;
            score += points;
            UpdateScoreText();
        }

        // Show the score; only the number is coloured, from dark green (0) to neon green (maxScore).
        private void UpdateScoreText()
        {
            if (scoreText == null) return;
            string hex = ColorUtility.ToHtmlStringRGB(Scoring.ShadeFor(score, maxScore));
            scoreText.text = "Score: <color=#" + hex + ">" + score + "</color>";
        }

        // Build invisible walls on the left, right and top edges of the camera view, so nothing can leave the screen.
        private void CreateBorders()
        {
            Camera cam = Camera.main;
            float halfH = cam.orthographicSize;
            float halfW = halfH * cam.aspect;
            float t = Tuning.BorderThickness;
            Vector2 c = cam.transform.position;

            var root = new GameObject("Borders");
            AddWall(root.transform, "WallLeft", new Vector2(c.x - halfW - t * 0.5f, c.y), new Vector2(t, 2f * halfH + 2f * t));
            AddWall(root.transform, "WallRight", new Vector2(c.x + halfW + t * 0.5f, c.y), new Vector2(t, 2f * halfH + 2f * t));
            AddWall(root.transform, "WallTop", new Vector2(c.x, c.y + halfH + t * 0.5f), new Vector2(2f * halfW + 2f * t, t));
        }

        // Create one static box collider wall under the given parent.
        private void AddWall(Transform parent, string wallName, Vector2 center, Vector2 size)
        {
            var wall = new GameObject(wallName);
            wall.transform.SetParent(parent, false);
            wall.transform.position = center;
            var box = wall.AddComponent<BoxCollider2D>();
            box.size = size;
        }

        private void ShowMenu()
        {
            state = State.Menu;
            MenuPanel.SetActive(true);
            HUD.SetActive(false);
            WinPanel.SetActive(false);
            LosePanel.SetActive(false);
        }

        public void StartGame()
        {
            MenuPanel.SetActive(false);
            WinPanel.SetActive(false);
            LosePanel.SetActive(false);
            HUD.SetActive(true);

            BeginRound();
        }

        // Create a fresh level and the first bird. Used by StartGame and Replay.
        private void BeginRound()
        {
            StopAllCoroutines();
            if (levelInstance != null)
                UnityEngine.Object.DestroyImmediate(levelInstance);
            levelInstance = null;

            state = State.Playing;
            birdsRemaining = (int)Tuning.BirdsPerLevel;
            UpdateHUD();

            levelInstance = UnityEngine.Object.Instantiate(Level01Prefab, UnityEngine.Vector3.zero, UnityEngine.Quaternion.identity);
            targetsAlive = levelInstance.GetComponentsInChildren<Target>().Length;

            // Highest possible score: every manager plus every trunk in this level.
            int trunks = 0;
            foreach (var b in levelInstance.GetComponentsInChildren<Breakable>())
                if (b.kind == Breakable.Kind.Trunk) trunks++;
            maxScore = Scoring.MaxScore(targetsAlive, trunks);
            score = 0;
            scoreText.gameObject.SetActive(true);
            scoreText.transform.SetAsLastSibling();
            UpdateScoreText();

            SlingshotLauncher.SpawnBird();
        }

        public void Replay()
        {
            MenuPanel.SetActive(false);
            WinPanel.SetActive(false);
            LosePanel.SetActive(false);
            HUD.SetActive(true);

            BeginRound();
        }

        public void OnBirdLaunched()
        {
            birdsRemaining--;
            UpdateHUD();
        }

        public void OnBirdFinished()
        {
            if (birdsRemaining > 0)
            {
                StartCoroutine(SpawnNextBirdAfterDelay());
            }
            else
            {
                StartCoroutine(CheckLoseCondition());
            }
        }

        private System.Collections.IEnumerator SpawnNextBirdAfterDelay()
        {
            yield return new WaitForSeconds(Tuning.NextBirdDelay);
            SlingshotLauncher.SpawnBird();
        }

        private System.Collections.IEnumerator CheckLoseCondition()
        {
            yield return new WaitForSeconds(Tuning.SettleMaxSeconds);
            if (state == State.Playing && targetsAlive > 0)
            {
                state = State.Lost;
                HUD.SetActive(false);
                WinPanel.SetActive(false);
                LosePanel.SetActive(true);
            }
        }

        public void TargetDestroyed()
        {
            targetsAlive--;
            AddScore(Tuning.TargetPoints);
            if (targetsAlive <= 0 && state == State.Playing)
            {
                StartCoroutine(WinAfterDelay());
            }
        }

        private System.Collections.IEnumerator WinAfterDelay()
        {
            yield return new WaitForSeconds(Tuning.WinDelay);
            state = State.Won;
            HUD.SetActive(false);
            MenuPanel.SetActive(false);
            LosePanel.SetActive(false);
            WinPanel.SetActive(true);
        }

        private void UpdateHUD()
        {
            if (BirdsText != null)
                BirdsText.text = "Birds: " + birdsRemaining;
        }

        [ContextMenu("Debug Win")]
        public void DebugWin()
        {
            state = State.Won;
            HUD.SetActive(false);
            MenuPanel.SetActive(false);
            LosePanel.SetActive(false);
            WinPanel.SetActive(true);
        }

        [ContextMenu("Debug Lose")]
        public void DebugLose()
        {
            state = State.Lost;
            HUD.SetActive(false);
            MenuPanel.SetActive(false);
            WinPanel.SetActive(false);
            LosePanel.SetActive(true);
        }

        [ContextMenu("Debug Kill All Targets")]
        public void DebugKillAllTargets()
        {
            var targets = UnityEngine.Object.FindObjectsByType<Target>(FindObjectsSortMode.None);
            foreach (var target in targets)
            {
                target.Die();
            }
        }
    }
}
