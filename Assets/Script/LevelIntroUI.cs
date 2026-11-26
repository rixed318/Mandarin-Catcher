using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LevelIntroUI : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] private LevelData levelData;

    [Header("UI")]
    [SerializeField] private GameObject panel;
    [SerializeField] private Image panelImage;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text subtitleText;
    [SerializeField] private TMP_Text loreText;

    public bool IsIntroOpen { get; private set; }

    private void Start()
    {
        ShowIntro();
    }

    public void ShowIntro()
    {
        IsIntroOpen = true;

        if (panel != null)
            panel.SetActive(true);

        ApplyLevelData();

        Time.timeScale = 0f;
    }

    public void StartLevel()
    {
        IsIntroOpen = false;

        if (panel != null)
            panel.SetActive(false);

        Time.timeScale = 1f;
    }

    private void ApplyLevelData()
    {
        if (levelData == null)
            return;

        if (titleText != null)
            titleText.text = levelData.levelTitle;

        if (subtitleText != null)
            subtitleText.text = levelData.levelSubtitle;

        if (loreText != null)
            loreText.text = levelData.levelLore;

        if (panelImage != null)
        {
            if (levelData.introImage != null)
            {
                panelImage.sprite = levelData.introImage;
                panelImage.color = Color.white;
            }
            else
            {
                panelImage.sprite = null;
                panelImage.color = new Color(0.05f, 0.05f, 0.08f, 0.92f);
            }
        }

        if (Camera.main != null)
            Camera.main.backgroundColor = levelData.cameraBackgroundColor;
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;
    }
}