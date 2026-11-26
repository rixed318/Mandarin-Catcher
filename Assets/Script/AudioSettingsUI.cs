using UnityEngine;
using UnityEngine.UI;

public class AudioSettingsUI : MonoBehaviour
{
    [Header("Sliders")]
    [SerializeField] private Slider masterSlider;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    [Header("Optional Menu Music")]
    [SerializeField] private AudioSource menuMusicSource;

    private const string MasterVolumeKey = "MasterVolume";
    private const string MusicVolumeKey = "MusicVolume";
    private const string SFXVolumeKey = "SFXVolume";

    private void Start()
    {
        float master = PlayerPrefs.GetFloat(MasterVolumeKey, 1f);
        float music = PlayerPrefs.GetFloat(MusicVolumeKey, 0.8f);
        float sfx = PlayerPrefs.GetFloat(SFXVolumeKey, 1f);

        if (masterSlider != null)
        {
            masterSlider.value = master;
            masterSlider.onValueChanged.RemoveListener(OnMasterVolumeChanged);
            masterSlider.onValueChanged.AddListener(OnMasterVolumeChanged);
        }

        if (musicSlider != null)
        {
            musicSlider.value = music;
            musicSlider.onValueChanged.RemoveListener(OnMusicVolumeChanged);
            musicSlider.onValueChanged.AddListener(OnMusicVolumeChanged);
        }

        if (sfxSlider != null)
        {
            sfxSlider.value = sfx;
            sfxSlider.onValueChanged.RemoveListener(OnSFXVolumeChanged);
            sfxSlider.onValueChanged.AddListener(OnSFXVolumeChanged);
        }

        ApplyMenuMusicVolume(music, master);
    }

    public void OnMasterVolumeChanged(float value)
    {
        PlayerPrefs.SetFloat(MasterVolumeKey, value);
        PlayerPrefs.Save();

        if (GameManager2D.Instance != null)
            GameManager2D.Instance.SetMasterVolume(value);

        float music = PlayerPrefs.GetFloat(MusicVolumeKey, 0.8f);
        ApplyMenuMusicVolume(music, value);
    }

    public void OnMusicVolumeChanged(float value)
    {
        PlayerPrefs.SetFloat(MusicVolumeKey, value);
        PlayerPrefs.Save();

        if (GameManager2D.Instance != null)
            GameManager2D.Instance.SetMusicVolume(value);

        float master = PlayerPrefs.GetFloat(MasterVolumeKey, 1f);
        ApplyMenuMusicVolume(value, master);
    }

    public void OnSFXVolumeChanged(float value)
    {
        PlayerPrefs.SetFloat(SFXVolumeKey, value);
        PlayerPrefs.Save();

        if (GameManager2D.Instance != null)
            GameManager2D.Instance.SetSFXVolume(value);
    }

    private void ApplyMenuMusicVolume(float musicVol, float masterVol)
    {
        if (menuMusicSource != null)
            menuMusicSource.volume = musicVol * masterVol;
    }
}

