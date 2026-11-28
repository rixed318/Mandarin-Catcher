using UnityEngine;
using UnityEngine.InputSystem;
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

    private void Update()
    {
        if (!IsIntroOpen || Keyboard.current == null)
            return;

        if (Keyboard.current.spaceKey.wasPressedThisFrame ||
            Keyboard.current.enterKey.wasPressedThisFrame ||
            Keyboard.current.numpadEnterKey.wasPressedThisFrame)
        {
            StartLevel();
        }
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
        {
            titleText.text = levelData.levelTitle;
            StyleIntroText(titleText, new Color(1f, 0.94f, 0.76f, 1f));
        }

        if (subtitleText != null)
        {
            subtitleText.text = levelData.levelSubtitle;
            StyleIntroText(subtitleText, new Color(1f, 0.78f, 0.35f, 1f));
        }

        if (loreText != null)
        {
            loreText.text = levelData.levelLore;
            StyleIntroText(loreText, Color.white);
        }

        if (panelImage != null)
        {
            if (levelData.introImage != null)
            {
                panelImage.sprite = levelData.introImage;
                panelImage.color = new Color(0.55f, 0.55f, 0.62f, 1f);
            }
            else
            {
                panelImage.sprite = null;
                panelImage.color = new Color(0.05f, 0.05f, 0.08f, 0.92f);
            }
        }

        EnsureTextBackdrop();

        if (Camera.main != null)
            Camera.main.backgroundColor = levelData.cameraBackgroundColor;
    }

    private void EnsureTextBackdrop()
    {
        if (panel == null)
            return;

        Transform existing = panel.transform.Find("IntroTextBackdrop");
        GameObject backdrop;
        if (existing == null)
        {
            backdrop = new GameObject("IntroTextBackdrop", typeof(RectTransform), typeof(Image));
            backdrop.transform.SetParent(panel.transform, false);
        }
        else
        {
            backdrop = existing.gameObject;
        }

        // Place behind texts (above panelImage if panelImage is first child)
        int targetIndex = 0;
        if (panelImage != null && panelImage.transform.parent == panel.transform)
            targetIndex = panelImage.transform.GetSiblingIndex() + 1;
        backdrop.transform.SetSiblingIndex(targetIndex);

        RectTransform rt = backdrop.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(0f, 65f);
        rt.sizeDelta = new Vector2(1120f, 430f);

        Image img = backdrop.GetComponent<Image>();
        img.color = new Color(0.04f, 0.05f, 0.09f, 0.74f);
        img.raycastTarget = false;
    }

    private void StyleIntroText(TMP_Text tmp, Color textColor)
    {
        if (tmp == null)
            return;

        TMP_FontAsset safeFont = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
        if (safeFont != null)
            tmp.font = safeFont;
        else if (tmp != loreText && loreText != null && loreText.font != null)
            tmp.font = loreText.font;

        tmp.color = textColor;
        tmp.outlineColor = new Color32(8, 8, 14, 235);
        tmp.outlineWidth = 0.08f;
        tmp.textWrappingMode = TextWrappingModes.Normal;
        tmp.overflowMode = TextOverflowModes.Overflow;
        tmp.alignment = TextAlignmentOptions.Center;

        RectTransform rt = tmp.rectTransform;
        if (rt == null)
            return;

        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);

        if (tmp == titleText)
        {
            rt.anchoredPosition = new Vector2(0f, 195f);
            rt.sizeDelta = new Vector2(1020f, 75f);
            tmp.enableAutoSizing = true;
            tmp.fontSizeMin = 24f;
            tmp.fontSizeMax = 44f;
        }
        else if (tmp == subtitleText)
        {
            rt.anchoredPosition = new Vector2(0f, 125f);
            rt.sizeDelta = new Vector2(960f, 48f);
            tmp.enableAutoSizing = true;
            tmp.fontSizeMin = 18f;
            tmp.fontSizeMax = 28f;
        }
        else if (tmp == loreText)
        {
            rt.anchoredPosition = new Vector2(0f, -15f);
            rt.sizeDelta = new Vector2(960f, 210f);
            tmp.enableAutoSizing = true;
            tmp.fontSizeMin = 18f;
            tmp.fontSizeMax = 26f;
        }

        tmp.ForceMeshUpdate();
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;
    }
}