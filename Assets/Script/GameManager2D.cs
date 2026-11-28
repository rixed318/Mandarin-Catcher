using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

public class GameManager2D : MonoBehaviour
{
    public static GameManager2D Instance { get; private set; }

    [Header("Level Data")]
    [SerializeField] private LevelData levelData;

    public LevelData CurrentLevelData => levelData;

    [Header("Scenes")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    [Header("UI")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text livesText;
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private TMP_Text messageText;

    [Header("Game Over UI")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TMP_Text gameOverText;
    [SerializeField] private Button nextLevelButton;

    [Header("Pause UI (Optional)")]
    [SerializeField] private GameObject pausePanel;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Sound Effects (SFX)")]
    [SerializeField] private AudioClip jumpSound;
    [SerializeField] private AudioClip normalMandarinSound;
    [SerializeField] private AudioClip goldMandarinSound;
    [SerializeField] private AudioClip rottenMandarinSound;
    [SerializeField] private AudioClip stoneHitSound;
    [SerializeField] private AudioClip gameOverSound;
    [SerializeField] private AudioClip dashSound;
    [SerializeField] private AudioClip comboUpSound;
    [SerializeField] private AudioClip levelUnlockSound;

    [Header("Audio Settings Sliders (Optional)")]
    [SerializeField] private Slider masterVolumeSlider;
    [SerializeField] private Slider musicVolumeSlider;
    [SerializeField] private Slider sfxVolumeSlider;

    [Header("Locations")]
    [SerializeField] private int totalLocations = 10;

    [Tooltip("Сколько сцен уровней реально создано и добавлено в Build Profiles.")]
    [SerializeField] private int availableLocations = 10;

    [Header("Main Rules")]
    [SerializeField] private int startLives = 3;
    [SerializeField] private int maxStage = 10;
    [SerializeField] private int pointsPerStage = 5;

    [Header("Mandarin Difficulty")]
    [SerializeField] private float startMandarinSpeed = 3f;
    [SerializeField] private float mandarinSpeedPerStage = 0.35f;
    [SerializeField] private float maxMandarinSpeed = 6.4f;

    [Header("Warning Shadow Difficulty")]
    [SerializeField] private float startWarningDuration = 3f;
    [SerializeField] private float warningDecreasePerStage = 0.15f;
    [SerializeField] private float minWarningDuration = 1.65f;

    [Header("Player Progression")]
    [SerializeField] private float startPlayerSpeed = 5f;
    [SerializeField] private float playerSpeedPerStage = 0.35f;
    [SerializeField] private float maxPlayerSpeed = 8.5f;

    public bool IsGameOver { get; private set; }
    public bool IsPaused { get; private set; }
    public int Score { get; private set; }
    public int Lives { get; private set; }
    public int Location { get; private set; }
    public int Level { get; private set; }
    public int Combo { get; private set; }
    public int BestCombo { get; private set; }

    public int ComboMultiplier =>
        Combo >= 15 ? 4 :
        Combo >= 8 ? 3 :
        Combo >= 3 ? 2 : 1;

    public int UnlockScore =>
        levelData != null ? levelData.unlockScore : maxStage * pointsPerStage;

    private int EffectiveMaxStage =>
        levelData != null ? levelData.maxStage : maxStage;

    private int EffectivePointsPerStage =>
        levelData != null ? levelData.pointsPerStage : pointsPerStage;

    public float MandarinSpeed
    {
        get
        {
            float baseSpeed = Mathf.Min(startMandarinSpeed + (Level - 1) * mandarinSpeedPerStage, maxMandarinSpeed);
            float mult = levelData != null ? levelData.speedMultiplier : 1f;
            float diffMult = Difficulty == GameDifficulty.Tourist ? 0.80f : (Difficulty == GameDifficulty.Hard ? 1.22f : 1f);
            return baseSpeed * mult * diffMult;
        }
    }

    public float PlayerSpeed
    {
        get
        {
            float baseSpeed = Mathf.Min(startPlayerSpeed + (Level - 1) * playerSpeedPerStage, maxPlayerSpeed);
            float mult = levelData != null ? Mathf.Lerp(1f, levelData.speedMultiplier, 0.75f) : 1f;
            return baseSpeed * mult;
        }
    }

    public float WarningDuration
    {
        get
        {
            float baseWarn = Mathf.Max(minWarningDuration, startWarningDuration - (Level - 1) * warningDecreasePerStage);
            float mult = levelData != null ? levelData.warningMultiplier : 1f;
            float diffMult = Difficulty == GameDifficulty.Tourist ? 1.20f : (Difficulty == GameDifficulty.Hard ? 0.85f : 1f);
            return Mathf.Max(0.85f, baseWarn * mult * diffMult);
        }
    }

    public float WindStrength => levelData != null ? levelData.windStrength : 0f;

    public const string DifficultyKey = "GameDifficulty";
    public GameDifficulty Difficulty => (GameDifficulty)Mathf.Clamp(PlayerPrefs.GetInt(DifficultyKey, (int)GameDifficulty.Normal), 0, 2);

    private const string MaxUnlockedLocationKey = "MaxUnlockedLocation";
    private const string SelectedLocationKey = "SelectedLocation";
    private const string BestScorePrefix = "BestScore_Level_";

    public const string MasterVolumeKey = "MasterVolume";
    public const string MusicVolumeKey = "MusicVolume";
    public const string SFXVolumeKey = "SFXVolume";

    public float MasterVolume { get; private set; } = 1f;
    public float MusicVolume { get; private set; } = 0.8f;
    public float SFXVolume { get; private set; } = 1f;

    private bool nextLocationUnlockedThisRun;
    private Coroutine temporaryMessageRoutine;
    private Coroutine cameraShakeRoutine;
    private LevelIntroUI introUI;
    private runIgrok playerController;
    private Vector3 initialCameraPos;
    private float windEffectTimer;
    private float uiRefreshTimer;
    private static Sprite softCircleSprite;

    private void Awake()
    {
        Instance = this;

        if (musicSource == null)
            musicSource = gameObject.AddComponent<AudioSource>();

        if (sfxSource == null)
            sfxSource = gameObject.AddComponent<AudioSource>();
    }

    private void Start()
    {
        introUI = FindAnyObjectByType<LevelIntroUI>();
        playerController = FindAnyObjectByType<runIgrok>();
        if (Camera.main != null)
        {
            Camera.main.orthographicSize = 5.0f;
            initialCameraPos = Camera.main.transform.position;
            FitWallsToCameraBounds();
        }

        InitializeLocation();
        InitializeGameState();
        LoadVolumeSettings();
        ApplyLevelData();
        UpdateUI();

        if (Location == 1)
            ShowTemporaryMessage("A/D — бег  |  Пробел — прыжок  |  Shift — рывок");
    }

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        if (introUI != null && introUI.IsIntroOpen)
            return;

        if (IsGameOver)
        {
            if (Keyboard.current.rKey.wasPressedThisFrame)
                RestartGame();

            if (Keyboard.current.mKey.wasPressedThisFrame || Keyboard.current.escapeKey.wasPressedThisFrame)
                ReturnToMainMenu();

            if (Keyboard.current.nKey.wasPressedThisFrame && CanGoToNextLevel())
                LoadNextLevel();

            return;
        }

        if (Keyboard.current.escapeKey.wasPressedThisFrame || Keyboard.current.pKey.wasPressedThisFrame)
            TogglePause();

        if (IsPaused && Keyboard.current.rKey.wasPressedThisFrame)
            RestartGame();

        if (!IsPaused && Difficulty == GameDifficulty.Tourist && Keyboard.current.nKey.wasPressedThisFrame && CanGoToNextLevel())
            LoadNextLevel();

        if (!IsPaused)
        {
            UpdateWindParticles();
            UpdateDashCooldownUI();
        }
    }

    private void InitializeLocation()
    {
        if (levelData != null)
        {
            Location = levelData.locationNumber;
            PlayerPrefs.SetInt(SelectedLocationKey, Location);
            PlayerPrefs.Save();
        }
        else
        {
            Location = PlayerPrefs.GetInt(SelectedLocationKey, 1);
        }

        Location = Mathf.Clamp(Location, 1, totalLocations);
    }

    private void InitializeGameState()
    {
        Score = 0;
        Lives = startLives;
        Level = 1;
        Combo = 0;
        BestCombo = 0;
        IsGameOver = false;
        IsPaused = false;
        nextLocationUnlockedThisRun = false;

        if (messageText != null)
            messageText.gameObject.SetActive(false);

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        if (pausePanel != null)
            pausePanel.SetActive(false);
    }

    private void ApplyLevelData()
    {
        if (levelData == null)
            return;

        if (Camera.main != null)
            Camera.main.backgroundColor = levelData.cameraBackgroundColor;

        if (musicSource != null && levelData.levelMusic != null)
        {
            musicSource.clip = levelData.levelMusic;
            musicSource.loop = true;
            musicSource.volume = MusicVolume * MasterVolume;
            musicSource.Play();
        }

        ApplyEnvironmentSprites();
    }

    private void FitWallsToCameraBounds()
    {
        if (Camera.main == null)
            return;

        float halfWidth = Camera.main.orthographicSize * Camera.main.aspect;
        PositionWallToEdge("WallLeft", -halfWidth);
        PositionWallToEdge("WallRight", halfWidth);
    }

    private static void PositionWallToEdge(string wallName, float edgeX)
    {
        GameObject wall = GameObject.Find(wallName);
        if (wall == null)
            return;

        float halfThickness = 0.15f;
        BoxCollider2D box = wall.GetComponent<BoxCollider2D>();
        if (box != null)
            halfThickness = box.size.x * 0.5f * Mathf.Abs(wall.transform.lossyScale.x);

        float sign = edgeX < 0f ? -1f : 1f;
        Vector3 pos = wall.transform.position;
        pos.x = edgeX + sign * halfThickness;
        wall.transform.position = pos;
    }

    private void ApplyEnvironmentSprites()
    {
        if (levelData == null)
            return;

        if (levelData.groundSprite != null)
        {
            GameObject[] finishes = GameObject.FindGameObjectsWithTag("Finish");
            foreach (GameObject go in finishes)
            {
                SpriteRenderer sr = go.GetComponent<SpriteRenderer>();
                if (sr != null)
                {
                    sr.sprite = levelData.groundSprite;
                    sr.drawMode = SpriteDrawMode.Tiled;
                    sr.tileMode = SpriteTileMode.Continuous;
                    sr.size = new Vector2(24f, 1.0f);
                }
            }
        }

        if (levelData.introImage != null)
        {
            GameObject bgObj = GameObject.Find("LevelBackground");
            if (bgObj == null)
                bgObj = new GameObject("LevelBackground");

            bgObj.transform.position = new Vector3(0f, 0f, 2f);

            SpriteRenderer bgSr = bgObj.GetComponent<SpriteRenderer>();
            if (bgSr == null)
                bgSr = bgObj.AddComponent<SpriteRenderer>();

            bgSr.sprite = levelData.introImage;
            bgSr.sortingOrder = -50;
            bgSr.color = new Color(0.58f, 0.59f, 0.66f, 1f);

            Camera cam = Camera.main;
            float camH = cam != null ? cam.orthographicSize * 2f : 10f;
            float camW = cam != null ? camH * cam.aspect : 17.8f;

            float sw = Mathf.Max(0.1f, levelData.introImage.bounds.size.x);
            float sh = Mathf.Max(0.1f, levelData.introImage.bounds.size.y);
            float scale = Mathf.Max(camW / sw, camH / sh) * 1.02f;
            bgObj.transform.localScale = new Vector3(scale, scale, 1f);
        }
    }

    private static void ApplyWallSprite(string wallName, Sprite wallSprite)
    {
        GameObject wall = GameObject.Find(wallName);
        if (wall == null)
            return;

        SpriteRenderer sr = wall.GetComponentInChildren<SpriteRenderer>();
        if (sr != null)
            sr.sprite = wallSprite;
    }

    public void MandarinCaught(MandarinType type)
    {
        MandarinCaught(type, Vector3.zero);
    }

    public void MandarinCaught(MandarinType type, Vector3 worldPos)
    {
        if (IsGameOver)
            return;

        if (type == MandarinType.Normal)
        {
            int prevMult = ComboMultiplier;
            Combo++;
            if (Combo > BestCombo) BestCombo = Combo;

            int gained = 1 * ComboMultiplier;
            Score += gained;
            PlayNormalMandarinSound();

            SpawnParticles(worldPos, new Color(1f, 0.58f, 0.12f, 1f), 10);
            SpawnFloatingText(worldPos, ComboMultiplier > 1 ? $"+{gained} (x{ComboMultiplier})" : $"+{gained}", new Color(1f, 0.78f, 0.25f));

            if (ComboMultiplier > prevMult)
                OnComboMultiplierUp();
        }
        else if (type == MandarinType.Gold)
        {
            int prevMult = ComboMultiplier;
            Combo++;
            if (Combo > BestCombo) BestCombo = Combo;

            int gained = 3 * ComboMultiplier;
            Score += gained;
            PlayGoldMandarinSound();

            SpawnParticles(worldPos, new Color(1f, 0.92f, 0.3f, 1f), 18);
            SpawnFloatingText(worldPos, $"+{gained} ЗОЛОТО!", new Color(1f, 0.95f, 0.35f));

            if (ComboMultiplier > prevMult)
                OnComboMultiplierUp();
        }
        else if (type == MandarinType.Rotten)
        {
            Combo = 0;
            PlayRottenMandarinSound();
            SpawnParticles(worldPos, new Color(0.45f, 0.65f, 0.28f, 1f), 14);
            SpawnFloatingText(worldPos, "-1 ЖИЗНЬ", new Color(1f, 0.35f, 0.35f));
            TriggerCameraShake(0.22f, 0.16f);
            LoseLife();
        }

        UpdateStage();
        SaveBestScoreIfNeeded();
        TryUnlockNextLocation();
        UpdateUI();
    }

    public void MandarinMissed(MandarinType type)
    {
        MandarinMissed(type, Vector3.zero);
    }

    public void MandarinMissed(MandarinType type, Vector3 worldPos)
    {
        if (IsGameOver)
            return;

        if (type == MandarinType.Normal || type == MandarinType.Gold)
        {
            Combo = 0;
            SpawnParticles(worldPos, new Color(0.6f, 0.6f, 0.65f, 0.75f), 8);
            SpawnFloatingText(worldPos + Vector3.up * 0.4f, "ПРОМАХ!", new Color(0.95f, 0.4f, 0.4f));
            TriggerCameraShake(0.18f, 0.12f);
            LoseLife();
        }

        UpdateUI();
    }

    private void OnComboMultiplierUp()
    {
        PlaySFX(comboUpSound, 1.05f);
        ShowTemporaryMessage($"Живой Свет: Комбо x{ComboMultiplier}!");
    }

    private void LoseLife()
    {
        Lives--;

        if (Lives <= 0)
        {
            Lives = 0;
            GameOver();
        }
    }

    private void UpdateStage()
    {
        Level = Mathf.Clamp((Score / EffectivePointsPerStage) + 1, 1, EffectiveMaxStage);
    }

    private void TryUnlockNextLocation()
    {
        if (nextLocationUnlockedThisRun)
            return;

        if (Score < UnlockScore)
            return;

        nextLocationUnlockedThisRun = true;

        if (Location >= totalLocations)
        {
            PlaySFX(levelUnlockSound, 1.15f);
            ShowTemporaryMessage("Триумф Живого Света! Финал пройден!");
            return;
        }

        int nextLocation = Location + 1;

        if (nextLocation > availableLocations)
            return;

        int maxUnlockedLocation = PlayerPrefs.GetInt(MaxUnlockedLocationKey, 1);

        if (nextLocation > maxUnlockedLocation)
        {
            PlayerPrefs.SetInt(MaxUnlockedLocationKey, nextLocation);
            PlayerPrefs.Save();

            PlaySFX(levelUnlockSound, 1.1f);
            ShowTemporaryMessage($"Открыт уровень {nextLocation}!");
        }
    }

    private void SaveBestScoreIfNeeded()
    {
        string key = GetBestScoreKey(Location);
        int currentBest = PlayerPrefs.GetInt(key, 0);

        if (Score > currentBest)
        {
            PlayerPrefs.SetInt(key, Score);
            PlayerPrefs.Save();
        }
    }

    private void GameOver()
    {
        IsGameOver = true;
        IsPaused = false;
        Time.timeScale = 1f;

        SaveBestScoreIfNeeded();
        UpdateUI();
        PlayGameOverSound();

        if (temporaryMessageRoutine != null)
            StopCoroutine(temporaryMessageRoutine);

        if (messageText != null)
            messageText.gameObject.SetActive(false);

        if (pausePanel != null)
            pausePanel.SetActive(false);

        bool canNext = CanGoToNextLevel();

        if (nextLevelButton != null)
            nextLevelButton.gameObject.SetActive(canNext);

        if (gameOverText != null)
        {
            string nextHint = canNext ? "\nN — следующий уровень" : "";
            string unlockBanner = nextLocationUnlockedThisRun
                ? (Location >= totalLocations ? "\n* Свет победил Серую Пелену! *" : $"\n* Открыт уровень {Location + 1}! *")
                : "";

            gameOverText.text =
                "Игра окончена" + unlockBanner + "\n" +
                $"Очки: {Score}  |  Рекорд: {GetBestScore()}\n" +
                $"Макс. комбо: {BestCombo}\n\n" +
                "R — заново\n" +
                "M / Esc — меню" + nextHint;
        }

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);
    }

    public bool CanGoToNextLevel()
    {
        int nextLocation = Location + 1;
        if (nextLocation > totalLocations || nextLocation > availableLocations)
            return false;

        if (Difficulty == GameDifficulty.Tourist)
            return true;

        int maxUnlocked = PlayerPrefs.GetInt(MaxUnlockedLocationKey, 1);
        return nextLocation <= maxUnlocked;
    }

    public void LoadNextLevel()
    {
        if (!CanGoToNextLevel())
            return;

        int nextLocation = Location + 1;
        PlayerPrefs.SetInt(SelectedLocationKey, nextLocation);
        PlayerPrefs.Save();

        Time.timeScale = 1f;
        SceneManager.LoadScene($"Level {nextLocation}");
    }

    public void TogglePause()
    {
        SetPaused(!IsPaused);
    }

    public void SetPaused(bool paused)
    {
        if (IsGameOver)
            return;

        IsPaused = paused;
        Time.timeScale = paused ? 0f : 1f;

        if (pausePanel != null)
            pausePanel.SetActive(paused);
    }

    private void ShowTemporaryMessage(string text)
    {
        if (messageText == null || IsGameOver)
            return;

        if (temporaryMessageRoutine != null)
            StopCoroutine(temporaryMessageRoutine);

        temporaryMessageRoutine = StartCoroutine(TemporaryMessageRoutine(text));
    }

    private IEnumerator TemporaryMessageRoutine(string text)
    {
        messageText.text = text;
        messageText.gameObject.SetActive(true);

        yield return new WaitForSeconds(1.8f);

        if (!IsGameOver)
            messageText.gameObject.SetActive(false);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }

    private void UpdateUI()
    {
        if (scoreText != null)
        {
            string comboLine = ComboMultiplier > 1 ? $"\nКомбо: {Combo} (x{ComboMultiplier})" : (Combo > 0 ? $"\nСерия: {Combo}" : "");
            scoreText.text =
                $"Очки: {Score}\nРекорд: {GetBestScore()}{comboLine}";
        }

        if (livesText != null)
            livesText.text = $"Жизни: {Lives}";

        if (levelText != null)
        {
            levelText.overflowMode = TextOverflowModes.Overflow;
            string progressText = Difficulty == GameDifficulty.Tourist
                ? "Турист (N — след. уровень)"
                : (Score >= UnlockScore
                    ? "Бесконечный режим"
                    : $"До открытия: {Score}/{UnlockScore}");

            string dashStatus = "Рывок [Shift]: Готов";
            if (playerController != null && !playerController.IsDashReady)
            {
                int pct = Mathf.RoundToInt(playerController.DashCooldownProgress * 100f);
                dashStatus = $"Рывок [Shift]: {pct}%";
            }

            string windNote = WindStrength > 0.05f ? "\nВетер: активен" : "";

            levelText.text =
                $"Уровень: {Location}\n" +
                $"Этап: {Level}/{EffectiveMaxStage}\n" +
                $"{progressText}\n" +
                $"{dashStatus}\n" +
                $"Скорость: {PlayerSpeed:0.0}{windNote}";
        }
    }

    private void UpdateDashCooldownUI()
    {
        if (playerController == null)
            return;

        if (!playerController.IsDashReady)
        {
            uiRefreshTimer += Time.deltaTime;
            if (uiRefreshTimer >= 0.1f)
            {
                uiRefreshTimer = 0f;
                UpdateUI();
            }
        }
        else if (uiRefreshTimer > 0f)
        {
            uiRefreshTimer = 0f;
            UpdateUI();
        }
    }

    private void UpdateWindParticles()
    {
        if (WindStrength <= 0.05f)
            return;

        windEffectTimer -= Time.deltaTime;
        if (windEffectTimer > 0f)
            return;

        windEffectTimer = Mathf.Lerp(0.32f, 0.12f, Mathf.Clamp01(WindStrength / 2.2f));
        SpawnWindStreak();
    }

    private void SpawnWindStreak()
    {
        GameObject streak = new GameObject("WindStreakFX");
        bool fromLeft = Random.value > 0.5f;
        float startX = fromLeft ? -7.5f : 7.5f;
        float y = Random.Range(-1.8f, 3.8f);
        streak.transform.position = new Vector3(startX, y, -0.3f);

        SpriteRenderer sr = streak.AddComponent<SpriteRenderer>();
        sr.sprite = GetSoftCircleSprite();
        sr.color = new Color(0.85f, 0.94f, 1f, 0.28f);
        sr.sortingOrder = 15;
        streak.transform.localScale = new Vector3(0.95f, 0.06f, 1f);

        float dir = fromLeft ? 1f : -1f;
        float speed = Random.Range(7f, 11f) * Mathf.Max(1f, WindStrength * 0.7f);
        StartCoroutine(AnimateWindStreak(streak, sr, dir * speed));
    }

    private IEnumerator AnimateWindStreak(GameObject go, SpriteRenderer sr, float speedX)
    {
        float life = 1.1f;
        float t = 0f;
        Color baseColor = sr.color;

        while (t < life && go != null)
        {
            t += Time.deltaTime;
            float n = Mathf.Clamp01(t / life);
            go.transform.position += new Vector3(speedX * Time.deltaTime, Mathf.Sin(t * 6f) * 0.35f * Time.deltaTime, 0f);
            Color c = baseColor;
            c.a = baseColor.a * Mathf.Sin(n * Mathf.PI);
            sr.color = c;
            yield return null;
        }

        if (go != null)
            Destroy(go);
    }

    private int GetBestScore()
    {
        return PlayerPrefs.GetInt(GetBestScoreKey(Location), 0);
    }

    private string GetBestScoreKey(int locationNumber)
    {
        return BestScorePrefix + locationNumber;
    }

    #region Juice (Camera Shake, Particles, Floating Text)

    public void TriggerCameraShake(float duration, float magnitude)
    {
        if (Camera.main == null)
            return;

        if (cameraShakeRoutine != null)
            StopCoroutine(cameraShakeRoutine);

        cameraShakeRoutine = StartCoroutine(CameraShakeRoutine(duration, magnitude));
    }

    private IEnumerator CameraShakeRoutine(float duration, float magnitude)
    {
        Transform cam = Camera.main.transform;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float damper = 1f - Mathf.Clamp01(elapsed / duration);
            Vector2 offset = Random.insideUnitCircle * (magnitude * damper);
            cam.position = initialCameraPos + new Vector3(offset.x, offset.y, 0f);
            yield return null;
        }

        cam.position = initialCameraPos;
    }

    public void SpawnParticles(Vector3 worldPos, Color color, int count)
    {
        if (worldPos == Vector3.zero)
            return;

        Sprite sprite = GetSoftCircleSprite();

        for (int i = 0; i < count; i++)
        {
            GameObject p = new GameObject("SparkFX");
            p.transform.position = worldPos + new Vector3(Random.Range(-0.15f, 0.15f), Random.Range(-0.1f, 0.15f), -0.5f);

            SpriteRenderer sr = p.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.color = color;
            sr.sortingOrder = 25;

            float scale = Random.Range(0.10f, 0.24f);
            p.transform.localScale = new Vector3(scale, scale, 1f);

            Vector2 vel = new Vector2(Random.Range(-2.6f, 2.6f), Random.Range(1.2f, 4.2f));
            StartCoroutine(AnimateSpark(p, sr, vel, Random.Range(0.28f, 0.52f)));
        }
    }

    private IEnumerator AnimateSpark(GameObject obj, SpriteRenderer sr, Vector2 velocity, float lifetime)
    {
        float t = 0f;
        Color startColor = sr.color;
        Vector3 startScale = obj.transform.localScale;

        while (t < lifetime && obj != null)
        {
            t += Time.deltaTime;
            float n = Mathf.Clamp01(t / lifetime);
            velocity.y -= 9.5f * Time.deltaTime;
            obj.transform.position += new Vector3(velocity.x, velocity.y, 0f) * Time.deltaTime;
            obj.transform.localScale = startScale * (1f - n * 0.7f);

            Color c = startColor;
            c.a = startColor.a * (1f - n);
            sr.color = c;
            yield return null;
        }

        if (obj != null)
            Destroy(obj);
    }

    public void SpawnFloatingText(Vector3 worldPos, string text, Color color)
    {
        if (worldPos == Vector3.zero)
            return;

        GameObject go = new GameObject("FloatingTextFX");
        go.transform.position = worldPos + new Vector3(0f, 0.35f, -1f);

        TextMeshPro tmp = go.AddComponent<TextMeshPro>();
        tmp.text = text;
        tmp.fontSize = 3.8f;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = color;
        tmp.sortingOrder = 30;

        if (scoreText != null && scoreText.font != null)
            tmp.font = scoreText.font;

        StartCoroutine(AnimateFloatingText(go, tmp));
    }

    private IEnumerator AnimateFloatingText(GameObject go, TextMeshPro tmp)
    {
        float duration = 0.72f;
        float t = 0f;
        Color baseColor = tmp.color;

        while (t < duration && go != null)
        {
            t += Time.deltaTime;
            float n = Mathf.Clamp01(t / duration);
            go.transform.position += Vector3.up * (1.25f * Time.deltaTime);

            Color c = baseColor;
            c.a = 1f - (n * n);
            tmp.color = c;
            yield return null;
        }

        if (go != null)
            Destroy(go);
    }

    private static Sprite GetSoftCircleSprite()
    {
        if (softCircleSprite != null)
            return softCircleSprite;

        const int size = 32;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;

        float center = (size - 1) * 0.5f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = (x - center) / center;
                float dy = (y - center) / center;
                float dist = Mathf.Sqrt(dx * dx + dy * dy);
                float alpha = Mathf.Clamp01(1f - dist);
                alpha *= alpha;
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }
        }

        tex.Apply();
        softCircleSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 32f);
        return softCircleSprite;
    }

    #endregion

    #region Audio & Volume Management

    public void LoadVolumeSettings()
    {
        MasterVolume = PlayerPrefs.GetFloat(MasterVolumeKey, 1f);
        MusicVolume = PlayerPrefs.GetFloat(MusicVolumeKey, 0.8f);
        SFXVolume = PlayerPrefs.GetFloat(SFXVolumeKey, 1f);

        if (masterVolumeSlider != null)
        {
            masterVolumeSlider.value = MasterVolume;
            masterVolumeSlider.onValueChanged.RemoveListener(SetMasterVolume);
            masterVolumeSlider.onValueChanged.AddListener(SetMasterVolume);
        }

        if (musicVolumeSlider != null)
        {
            musicVolumeSlider.value = MusicVolume;
            musicVolumeSlider.onValueChanged.RemoveListener(SetMusicVolume);
            musicVolumeSlider.onValueChanged.AddListener(SetMusicVolume);
        }

        if (sfxVolumeSlider != null)
        {
            sfxVolumeSlider.value = SFXVolume;
            sfxVolumeSlider.onValueChanged.RemoveListener(SetSFXVolume);
            sfxVolumeSlider.onValueChanged.AddListener(SetSFXVolume);
        }

        ApplyVolumeSettings();
    }

    public void SetMasterVolume(float value)
    {
        MasterVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(MasterVolumeKey, MasterVolume);
        PlayerPrefs.Save();
        ApplyVolumeSettings();
    }

    public void SetMusicVolume(float value)
    {
        MusicVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(MusicVolumeKey, MusicVolume);
        PlayerPrefs.Save();
        ApplyVolumeSettings();
    }

    public void SetSFXVolume(float value)
    {
        SFXVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(SFXVolumeKey, SFXVolume);
        PlayerPrefs.Save();
        ApplyVolumeSettings();
    }

    public void ApplyVolumeSettings()
    {
        if (musicSource != null)
            musicSource.volume = MusicVolume * MasterVolume;

        if (sfxSource != null)
            sfxSource.volume = SFXVolume * MasterVolume;
    }

    public void PlaySFX(AudioClip clip, float volumeScale = 1f)
    {
        if (clip == null)
            return;

        float finalVolume = SFXVolume * MasterVolume * volumeScale;

        if (sfxSource != null)
        {
            sfxSource.volume = SFXVolume * MasterVolume;
            sfxSource.PlayOneShot(clip, volumeScale);
        }
        else if (musicSource != null)
        {
            musicSource.PlayOneShot(clip, finalVolume);
        }
    }

    public void PlayJumpSound() => PlaySFX(jumpSound);
    public void PlayNormalMandarinSound() => PlaySFX(normalMandarinSound);
    public void PlayGoldMandarinSound() => PlaySFX(goldMandarinSound, 1.2f);
    public void PlayRottenMandarinSound() => PlaySFX(rottenMandarinSound);
    public void PlayStoneHitSound() => PlaySFX(stoneHitSound);
    public void PlayGameOverSound() => PlaySFX(gameOverSound);
    public void PlayDashSound() => PlaySFX(dashSound, 0.9f);

    #endregion
}
