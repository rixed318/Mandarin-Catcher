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
    public int Score { get; private set; }
    public int Lives { get; private set; }
    public int Location { get; private set; }
    public int Level { get; private set; }

    public int UnlockScore => maxStage * pointsPerStage;

    public float MandarinSpeed =>
        Mathf.Min(startMandarinSpeed + (Level - 1) * mandarinSpeedPerStage, maxMandarinSpeed);

    public float PlayerSpeed =>
        Mathf.Min(startPlayerSpeed + (Level - 1) * playerSpeedPerStage, maxPlayerSpeed);

    public float WarningDuration =>
        Mathf.Max(minWarningDuration, startWarningDuration - (Level - 1) * warningDecreasePerStage);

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
        InitializeLocation();
        InitializeGameState();
        LoadVolumeSettings();
        ApplyLevelData();
        UpdateUI();
    }

    private void Update()
    {
        if (!IsGameOver)
            return;

        if (Keyboard.current == null)
            return;

        if (Keyboard.current.rKey.wasPressedThisFrame)
            RestartGame();

        if (Keyboard.current.mKey.wasPressedThisFrame || Keyboard.current.escapeKey.wasPressedThisFrame)
            ReturnToMainMenu();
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
        IsGameOver = false;
        nextLocationUnlockedThisRun = false;

        if (messageText != null)
            messageText.gameObject.SetActive(false);

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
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
    }

    public void MandarinCaught(MandarinType type)
    {
        if (IsGameOver)
            return;

        if (type == MandarinType.Normal)
        {
            Score += 1;
            PlayNormalMandarinSound();
        }
        else if (type == MandarinType.Gold)
        {
            Score += 3;
            PlayGoldMandarinSound();
        }
        else if (type == MandarinType.Rotten)
        {
            PlayRottenMandarinSound();
            LoseLife();
        }

        UpdateStage();
        SaveBestScoreIfNeeded();
        TryUnlockNextLocation();
        UpdateUI();
    }

    public void MandarinMissed(MandarinType type)
    {
        if (IsGameOver)
            return;

        if (type == MandarinType.Normal || type == MandarinType.Gold)
            LoseLife();

        UpdateUI();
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
        Level = Mathf.Clamp((Score / pointsPerStage) + 1, 1, maxStage);
    }

    private void TryUnlockNextLocation()
    {
        if (nextLocationUnlockedThisRun)
            return;

        if (Score < UnlockScore)
            return;

        int nextLocation = Location + 1;

        if (nextLocation > totalLocations)
            return;

        if (nextLocation > availableLocations)
            return;

        int maxUnlockedLocation = PlayerPrefs.GetInt(MaxUnlockedLocationKey, 1);

        if (nextLocation > maxUnlockedLocation)
        {
            PlayerPrefs.SetInt(MaxUnlockedLocationKey, nextLocation);
            PlayerPrefs.Save();

            nextLocationUnlockedThisRun = true;

            ShowTemporaryMessage("Открыт уровень " + nextLocation + "!");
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
        SaveBestScoreIfNeeded();
        UpdateUI();
        PlayGameOverSound();

        if (temporaryMessageRoutine != null)
            StopCoroutine(temporaryMessageRoutine);

        if (messageText != null)
            messageText.gameObject.SetActive(false);

        if (gameOverText != null)
        {
            gameOverText.text =
                "Игра окончена\n" +
                "Очки: " + Score + "\n" +
                "Рекорд: " + GetBestScore() + "\n\n" +
                "R — заново\n" +
                "M / Esc — меню";
        }

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);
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

        yield return new WaitForSeconds(1.5f);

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
            scoreText.text =
                "Очки: " + Score +
                "\nРекорд: " + GetBestScore();
        }

        if (livesText != null)
            livesText.text = "Жизни: " + Lives;

        if (levelText != null)
        {
            string progressText = Score >= UnlockScore
                ? "∞ режим"
                : "До открытия: " + Score + "/" + UnlockScore;

            levelText.text =
                "Уровень: " + Location +
                "\nЭтап: " + Level + "/" + maxStage +
                "\n" + progressText +
                "\nСкорость: " + PlayerSpeed.ToString("0.0");
        }
    }

    private int GetBestScore()
    {
        return PlayerPrefs.GetInt(GetBestScoreKey(Location), 0);
    }

    private string GetBestScoreKey(int locationNumber)
    {
        return BestScorePrefix + locationNumber;
    }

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

    #endregion
}