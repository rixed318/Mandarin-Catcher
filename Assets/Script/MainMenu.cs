using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class MainMenu : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject locationsPanel;
    [SerializeField] private GameObject settingsPanel;

    [Header("Audio Settings (Sliders & Menu Music)")]
    [SerializeField] private Slider masterVolumeSlider;
    [SerializeField] private Slider musicVolumeSlider;
    [SerializeField] private Slider sfxVolumeSlider;
    [SerializeField] private AudioSource menuMusicSource;
    [SerializeField] private AudioClip menuMusic;

    [Header("Location Data")]
    [SerializeField] private LevelData[] levels;
    [SerializeField] private int totalLocations = 10;
    [SerializeField] private int availableLocations = 10;

    [Header("Location Buttons")]
    [SerializeField] private Button[] locationButtons;
    [SerializeField] private TMP_Text[] locationButtonTexts;

    [Header("Location Preview (Optional)")]
    [SerializeField] private Image locationPreviewImage;
    [SerializeField] private TMP_Text locationPreviewTitle;
    [SerializeField] private TMP_Text locationPreviewSubtitle;

    [Header("Difficulty")]
    [SerializeField] private TMP_Text difficultyButtonText;
    [SerializeField] private TMP_Text difficultyDescriptionText;

    private const string MaxUnlockedLocationKey = "MaxUnlockedLocation";
    private const string SelectedLocationKey = "SelectedLocation";
    private const string BestScorePrefix = "BestScore_Level_";

    public const string MasterVolumeKey = "MasterVolume";
    public const string MusicVolumeKey = "MusicVolume";
    public const string SFXVolumeKey = "SFXVolume";

    private void Start()
    {
        if (!PlayerPrefs.HasKey(MaxUnlockedLocationKey))
        {
            PlayerPrefs.SetInt(MaxUnlockedLocationKey, 1);
            PlayerPrefs.Save();
        }

        SetupLocationButtons();
        InitializeAudioSettings();
        UpdateDifficultyButtonText();
        ShowMainPanel();
        UpdateLocationButtons();
        UpdateLocationPreview(GetHighestPlayableLocation());
    }

    public GameDifficulty GetDifficulty()
    {
        return (GameDifficulty)Mathf.Clamp(PlayerPrefs.GetInt(GameManager2D.DifficultyKey, (int)GameDifficulty.Normal), 0, 2);
    }

    public void CycleDifficulty()
    {
        int next = ((int)GetDifficulty() + 1) % 3;
        PlayerPrefs.SetInt(GameManager2D.DifficultyKey, next);
        PlayerPrefs.Save();

        UpdateDifficultyButtonText();
        UpdateLocationButtons();
    }

    private void UpdateDifficultyButtonText()
    {
        GameDifficulty diff = GetDifficulty();

        if (difficultyButtonText != null)
        {
            switch (diff)
            {
                case GameDifficulty.Tourist:
                    difficultyButtonText.text = "Сложность: Турист (Сюжет)";
                    break;
                case GameDifficulty.Hard:
                    difficultyButtonText.text = "Сложность: Мастер ТАУ";
                    break;
                default:
                    difficultyButtonText.text = "Сложность: Обычная";
                    break;
            }
        }

        if (difficultyDescriptionText != null)
        {
            difficultyDescriptionText.outlineColor = new Color32(10, 10, 16, 235);
            difficultyDescriptionText.outlineWidth = 0.22f;

            switch (diff)
            {
                case GameDifficulty.Tourist:
                    difficultyDescriptionText.text = "Все 10 локаций открыты. Медленное падение (0.8x), переход на следующий уровень в любой момент (N).";
                    break;
                case GameDifficulty.Hard:
                    difficultyDescriptionText.text = "Высокая скорость (1.22x) и короткие предупреждения (0.85x) — испытание для быстрых рефлексов!";
                    break;
                default:
                    difficultyDescriptionText.text = "Классический баланс: открывай локации за очки и собирай комбо Живого Света.";
                    break;
            }
        }
    }

    private void InitializeAudioSettings()
    {
        float master = PlayerPrefs.GetFloat(MasterVolumeKey, 1f);
        float music = PlayerPrefs.GetFloat(MusicVolumeKey, 0.8f);
        float sfx = PlayerPrefs.GetFloat(SFXVolumeKey, 1f);

        if (masterVolumeSlider != null)
        {
            masterVolumeSlider.value = master;
            masterVolumeSlider.onValueChanged.RemoveListener(SetMasterVolume);
            masterVolumeSlider.onValueChanged.AddListener(SetMasterVolume);
        }

        if (musicVolumeSlider != null)
        {
            musicVolumeSlider.value = music;
            musicVolumeSlider.onValueChanged.RemoveListener(SetMusicVolume);
            musicVolumeSlider.onValueChanged.AddListener(SetMusicVolume);
        }

        if (sfxVolumeSlider != null)
        {
            sfxVolumeSlider.value = sfx;
            sfxVolumeSlider.onValueChanged.RemoveListener(SetSFXVolume);
            sfxVolumeSlider.onValueChanged.AddListener(SetSFXVolume);
        }

        if (menuMusicSource == null)
            menuMusicSource = gameObject.AddComponent<AudioSource>();

        if (menuMusicSource != null && menuMusic != null)
        {
            menuMusicSource.clip = menuMusic;
            menuMusicSource.loop = true;
            menuMusicSource.volume = music * master;
            menuMusicSource.Play();
        }
    }

    public void SetMasterVolume(float value)
    {
        PlayerPrefs.SetFloat(MasterVolumeKey, value);
        PlayerPrefs.Save();
        UpdateMenuMusicVolume();
    }

    public void SetMusicVolume(float value)
    {
        PlayerPrefs.SetFloat(MusicVolumeKey, value);
        PlayerPrefs.Save();
        UpdateMenuMusicVolume();
    }

    public void SetSFXVolume(float value)
    {
        PlayerPrefs.SetFloat(SFXVolumeKey, value);
        PlayerPrefs.Save();
    }

    private void UpdateMenuMusicVolume()
    {
        if (menuMusicSource != null)
        {
            float master = PlayerPrefs.GetFloat(MasterVolumeKey, 1f);
            float music = PlayerPrefs.GetFloat(MusicVolumeKey, 0.8f);
            menuMusicSource.volume = music * master;
        }
    }

    public void ShowSettingsPanel()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(true);

        if (mainPanel != null)
            mainPanel.SetActive(false);

        if (locationsPanel != null)
            locationsPanel.SetActive(false);
    }

    public void HideSettingsPanel()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        ShowMainPanel();
    }

    private void SetupLocationButtons()
    {
        for (int i = 0; i < locationButtons.Length; i++)
        {
            if (locationButtons[i] == null)
                continue;

            int locationNumber = i + 1;

            locationButtons[i].onClick.RemoveAllListeners();
            locationButtons[i].onClick.AddListener(() => SelectAndPlayLocation(locationNumber));
        }
    }

    public void ShowMainPanel()
    {
        if (mainPanel != null)
            mainPanel.SetActive(true);

        if (locationsPanel != null)
            locationsPanel.SetActive(false);

        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        UpdateLocationButtons();
        UpdateLocationPreview(GetHighestPlayableLocation());
    }

    public void ShowLocationsPanel()
    {
        if (mainPanel != null)
            mainPanel.SetActive(false);

        if (locationsPanel != null)
            locationsPanel.SetActive(true);

        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        UpdateLocationButtons();
        UpdateLocationPreview(GetHighestPlayableLocation());
    }

    public void PlaySelectedOrLastUnlockedLocation()
    {
        int highestPlayableLocation = GetHighestPlayableLocation();
        int selectedLocation = PlayerPrefs.GetInt(SelectedLocationKey, 0);

        if (!IsLocationPlayable(selectedLocation))
            selectedLocation = highestPlayableLocation;

        LoadLocation(selectedLocation);
    }

    public void SelectAndPlayLocation(int locationNumber)
    {
        if (!IsLocationPlayable(locationNumber))
            return;

        LoadLocation(locationNumber);
    }

    private void LoadLocation(int locationNumber)
    {
        LevelData data = GetLevelData(locationNumber);

        if (data == null)
            return;

        if (string.IsNullOrWhiteSpace(data.sceneName))
            return;

        PlayerPrefs.SetInt(SelectedLocationKey, locationNumber);
        PlayerPrefs.Save();

        SceneManager.LoadScene(data.sceneName);
    }

    private bool IsLocationPlayable(int locationNumber)
    {
        if (locationNumber < 1)
            return false;

        if (locationNumber > availableLocations)
            return false;

        if (GetDifficulty() != GameDifficulty.Tourist && locationNumber > GetMaxUnlockedLocation())
            return false;

        if (GetLevelData(locationNumber) == null)
            return false;

        return true;
    }

    private int GetHighestPlayableLocation()
    {
        int maxUnlocked = GetDifficulty() == GameDifficulty.Tourist ? availableLocations : GetMaxUnlockedLocation();

        int highest = Mathf.Min(maxUnlocked, availableLocations);

        if (levels != null)
            highest = Mathf.Min(highest, levels.Length);

        highest = Mathf.Clamp(highest, 1, totalLocations);

        for (int i = highest; i >= 1; i--)
        {
            if (IsLocationPlayable(i))
                return i;
        }

        return 1;
    }

    private int GetMaxUnlockedLocation()
    {
        return PlayerPrefs.GetInt(MaxUnlockedLocationKey, 1);
    }

    private LevelData GetLevelData(int locationNumber)
    {
        int index = locationNumber - 1;

        if (levels == null)
            return null;

        if (index < 0 || index >= levels.Length)
            return null;

        return levels[index];
    }

    private void UpdateLocationButtons()
    {
        int maxUnlockedLocation = GetDifficulty() == GameDifficulty.Tourist ? availableLocations : GetMaxUnlockedLocation();
        int selectedLocation = PlayerPrefs.GetInt(SelectedLocationKey, 0);

        for (int i = 0; i < locationButtons.Length; i++)
        {
            int locationNumber = i + 1;

            Button button = locationButtons[i];

            if (button == null)
                continue;

            LevelData data = GetLevelData(locationNumber);
            bool created = data != null && locationNumber <= availableLocations;
            bool unlocked = locationNumber <= maxUnlockedLocation;
            bool playable = created && unlocked;

            button.interactable = playable;

            if (button.image != null && data != null)
            {
                Sprite thumb = data.menuPreviewImage != null ? data.menuPreviewImage : data.introImage;
                if (thumb != null)
                {
                    button.image.sprite = thumb;
                    button.image.type = Image.Type.Simple;
                    button.image.preserveAspect = false;
                    button.image.color = playable
                        ? new Color(0.78f, 0.78f, 0.82f, 1f)
                        : new Color(0.32f, 0.32f, 0.36f, 0.9f);
                }
            }

            TMP_Text label = GetButtonText(i);

            if (label == null)
                continue;

            label.color = Color.white;
            label.outlineColor = new Color32(10, 10, 16, 235);
            label.outlineWidth = 0.22f;

            int bestScore = PlayerPrefs.GetInt(GetBestScoreKey(locationNumber), 0);

            if (!created)
            {
                label.text = "Уровень " + locationNumber + "\nСкоро";
            }
            else if (!unlocked)
            {
                label.text = "Уровень " + locationNumber + " [Закрыто]\nРекорд: " + bestScore;
            }
            else if (selectedLocation == locationNumber)
            {
                label.text = "> " + data.menuName + "\nРекорд: " + bestScore;
            }
            else
            {
                label.text = data.menuName + "\nРекорд: " + bestScore;
            }
        }

        int previewLocation = IsLocationPlayable(selectedLocation) ? selectedLocation : GetHighestPlayableLocation();
        UpdateLocationPreview(previewLocation);
    }

    public void UpdateLocationPreview(int locationNumber)
    {
        LevelData data = GetLevelData(locationNumber);
        if (data == null)
            return;

        if (locationPreviewImage != null)
        {
            Sprite preview = data.menuPreviewImage != null ? data.menuPreviewImage : data.introImage;
            if (preview != null)
            {
                locationPreviewImage.sprite = preview;
                locationPreviewImage.color = Color.white;
            }
        }

        if (locationPreviewTitle != null)
            locationPreviewTitle.text = data.levelTitle;

        if (locationPreviewSubtitle != null)
            locationPreviewSubtitle.text = data.levelSubtitle;
    }

    private TMP_Text GetButtonText(int index)
    {
        if (locationButtonTexts != null && index < locationButtonTexts.Length && locationButtonTexts[index] != null)
            return locationButtonTexts[index];

        if (locationButtons != null && index < locationButtons.Length && locationButtons[index] != null)
            return locationButtons[index].GetComponentInChildren<TMP_Text>();

        return null;
    }

    private string GetBestScoreKey(int locationNumber)
    {
        return BestScorePrefix + locationNumber;
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void ResetProgress()
    {
        PlayerPrefs.SetInt(MaxUnlockedLocationKey, 1);
        PlayerPrefs.DeleteKey(SelectedLocationKey);

        for (int i = 1; i <= totalLocations; i++)
            PlayerPrefs.DeleteKey(GetBestScoreKey(i));

        PlayerPrefs.Save();

        UpdateLocationButtons();
        UpdateLocationPreview(GetHighestPlayableLocation());
    }
}