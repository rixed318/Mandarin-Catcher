using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.UI;

public static class MandarinPolishSetup
{
    private struct LevelConfig
    {
        public int level;
        public string artPath;
        public int unlockScore;
        public int pointsPerStage;
        public float speedMult;
        public float warnMult;
        public float goldBonus;
        public float rottenBonus;
        public float wind;
        public Color bgColor;
        public Color accentColor;
        public string lore;
    }

    private static readonly LevelConfig[] Configs = new LevelConfig[]
    {
        new LevelConfig
        {
            level = 1,
            artPath = "Assets/Sprite/Level1/intro_garden.jpg",
            unlockScore = 35,
            pointsPerStage = 4,
            speedMult = 0.88f,
            warnMult = 1.15f,
            goldBonus = 0.02f,
            rottenBonus = 0f,
            wind = 0f,
            bgColor = new Color(0.20f, 0.38f, 0.56f),
            accentColor = new Color(1f, 0.65f, 0.15f),
            lore = "Серая Пелена только начала поглощать мир ТАУ.\nТим приходит в старый мандариновый сад, где ещё сохранилось тепло солнца.\nСобери первые плоды Живого Света, чтобы пробудить Компас. Остерегайся гнилых плодов!"
        },
        new LevelConfig
        {
            level = 2,
            artPath = "Assets/Sprite/Level2/intro_alley.jpg",
            unlockScore = 45,
            pointsPerStage = 5,
            speedMult = 0.95f,
            warnMult = 1.05f,
            goldBonus = 0.03f,
            rottenBonus = 0f,
            wind = 0f,
            bgColor = new Color(0.36f, 0.28f, 0.20f),
            accentColor = new Color(0.98f, 0.68f, 0.22f),
            lore = "Компас ведёт Тима по Осенней аллее. Золотые листья кружатся в тёплом свете, но тени становятся длиннее.\nЛови плоды подряд, чтобы копить множитель комбо Живого Света!"
        },
        new LevelConfig
        {
            level = 3,
            artPath = "Assets/Sprite/Level3/intro_stream.jpg",
            unlockScore = 50,
            pointsPerStage = 5,
            speedMult = 1.00f,
            warnMult = 1.00f,
            goldBonus = 0.04f,
            rottenBonus = 0.02f,
            wind = 0f,
            bgColor = new Color(0.16f, 0.38f, 0.52f),
            accentColor = new Color(0.45f, 0.85f, 1f),
            lore = "У Хрустального ручья вода всё ещё поёт о прежнем мире.\nЗдесь впервые начинают падать редкие Золотые мандарины — они дают втрое больше очков и приближают рассвет."
        },
        new LevelConfig
        {
            level = 4,
            artPath = "Assets/Sprite/Level4/intro_grove.jpg",
            unlockScore = 55,
            pointsPerStage = 5,
            speedMult = 1.06f,
            warnMult = 0.95f,
            goldBonus = 0.06f,
            rottenBonus = 0.02f,
            wind = 0f,
            bgColor = new Color(0.24f, 0.44f, 0.26f),
            accentColor = new Color(1f, 0.78f, 0.22f),
            lore = "В Солнечной роще кроны деревьев полны спелых плодов, но дыхание Серой Пелены уже касается некоторых из них.\nИспользуй рывок (Shift), чтобы успевать за далёкими плодами!"
        },
        new LevelConfig
        {
            level = 5,
            artPath = "Assets/Sprite/Level5/intro_sprint.jpg",
            unlockScore = 60,
            pointsPerStage = 6,
            speedMult = 1.14f,
            warnMult = 0.90f,
            goldBonus = 0.05f,
            rottenBonus = 0.04f,
            wind = 0f,
            bgColor = new Color(0.32f, 0.24f, 0.34f),
            accentColor = new Color(1f, 0.55f, 0.25f),
            lore = "Садовый забег — испытание на скорость и реакцию. Плоды падают быстрее, а тени предупреждают всё короче.\nДержи ритм и не позволяй Пелене сбить твоё комбо!"
        },
        new LevelConfig
        {
            level = 6,
            artPath = "Assets/Sprite/Level6/intro_hills.jpg",
            unlockScore = 65,
            pointsPerStage = 6,
            speedMult = 1.12f,
            warnMult = 0.92f,
            goldBonus = 0.06f,
            rottenBonus = 0.04f,
            wind = 1.15f,
            bgColor = new Color(0.20f, 0.38f, 0.42f),
            accentColor = new Color(0.70f, 0.92f, 0.75f),
            lore = "На Ветреных холмах воздух звенит от порывов. Ветер сносит падающие мандарины в сторону — следи за тенью и корректируй путь на бегу!"
        },
        new LevelConfig
        {
            level = 7,
            artPath = "Assets/Sprite/Level7/intro_temple.jpg",
            unlockScore = 70,
            pointsPerStage = 6,
            speedMult = 1.20f,
            warnMult = 0.85f,
            goldBonus = 0.08f,
            rottenBonus = 0.06f,
            wind = 0f,
            bgColor = new Color(0.24f, 0.20f, 0.30f),
            accentColor = new Color(1f, 0.80f, 0.35f),
            lore = "Древний фруктовый храм хранит память о том, как Живой Свет защищал эти земли задолго до истории Драконьего Пика.\nЗолотых плодов здесь больше, но и испорченные встречаются чаще."
        },
        new LevelConfig
        {
            level = 8,
            artPath = "Assets/Sprite/Level8/intro_bazaar.jpg",
            unlockScore = 75,
            pointsPerStage = 7,
            speedMult = 1.25f,
            warnMult = 0.84f,
            goldBonus = 0.14f,
            rottenBonus = 0.07f,
            wind = 0.35f,
            bgColor = new Color(0.10f, 0.12f, 0.24f),
            accentColor = new Color(1f, 0.72f, 0.22f),
            lore = "Ночной цитрусовый базар сияет сотнями тёплых фонариков. Здесь собраны самые редкие золотые плоды.\nЛёгкий ночной бриз колышет мандарины — отличное место для нового рекорда!"
        },
        new LevelConfig
        {
            level = 9,
            artPath = "Assets/Sprite/Level9/intro_storm.jpg",
            unlockScore = 85,
            pointsPerStage = 7,
            speedMult = 1.32f,
            warnMult = 0.78f,
            goldBonus = 0.10f,
            rottenBonus = 0.10f,
            wind = 1.85f,
            bgColor = new Color(0.12f, 0.14f, 0.22f),
            accentColor = new Color(0.65f, 0.78f, 1f),
            lore = "Последний рубеж перед вершиной: Грозовой сад. Серая Пелена обрушивает шквальный ветер.\nТолько быстрые рывки и верный расчёт помогут удержать свет."
        },
        new LevelConfig
        {
            level = 10,
            artPath = "Assets/Sprite/Level10/intro_summit.jpg",
            unlockScore = 100,
            pointsPerStage = 8,
            speedMult = 1.40f,
            warnMult = 0.75f,
            goldBonus = 0.16f,
            rottenBonus = 0.08f,
            wind = 0.90f,
            bgColor = new Color(0.28f, 0.22f, 0.32f),
            accentColor = new Color(1f, 0.88f, 0.42f),
            lore = "Золотая вершина! Лучи рассвета пробивают Серую Пелену, а Компас Живого Света готов вспыхнуть в полную силу.\nНабери 100 очков, чтобы завершить путь Тима и вернуть тепло миру ТАУ!"
        }
    };

    [MenuItem("Tools/Mandarin Catcher/Auto-Wire All Scenes & Levels")]
    public static void AutoWireEverything()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog("Mandarin Catcher", "Остановите Play Mode перед запуском Auto-Wire!", "Ок");
            return;
        }

        ConfigureSpriteImporters();
        AssetDatabase.Refresh();

        TMP_FontAsset liberation = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(
            "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        TMP_FontAsset displayFont = liberation;
        TMP_FontAsset bodyFont = liberation;

        Sprite normalSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprite/Mandarins/mandarin_normal.png");
        Sprite goldSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprite/Mandarins/mandarin_gold.png");
        Sprite rottenSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprite/Mandarins/mandarin_rotten.png");

        UpdateLevelDataAssets(normalSprite, goldSprite, rottenSprite);
        WireMainMenuScene(displayFont, bodyFont);
        WireAllScenes(normalSprite, goldSprite, rottenSprite, displayFont, bodyFont);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        EditorUtility.DisplayDialog(
            "Mandarin Catcher",
            "Готово!\n\n" +
            "• Настроены спрайты всех 10 артов, земли, стен, 2D-мандаринов и кнопок меню\n" +
            "• Обновлён баланс и лор в LevelData_Level1..10\n" +
            "• Добавлена кнопка выбора сложности в MainMenu\n" +
            "• Привязаны все 9 SFX, земля, видимые стены, мандарины и UI во всех 10 сценах.",
            "Отлично!");
    }

    private static void ConfigureSpriteImporters()
    {
        for (int i = 0; i < Configs.Length; i++)
        {
            SetSpriteImport(Configs[i].artPath, 100f);
            SetSpriteImport($"Assets/Sprite/Environment/ground_L{Configs[i].level}.png", 128f, fullRect: true);
            SetSpriteImport($"Assets/Sprite/Environment/wall_L{Configs[i].level}.png", 128f);
        }

        SetSpriteImport("Assets/Sprite/Mandarins/mandarin_normal.png", 256f);
        SetSpriteImport("Assets/Sprite/Mandarins/mandarin_gold.png", 256f);
        SetSpriteImport("Assets/Sprite/Mandarins/mandarin_rotten.png", 256f);

        SetSpriteImport("Assets/Sprite/UI/btn_play.png", 100f);
        SetSpriteImport("Assets/Sprite/UI/btn_locations.png", 100f);
        SetSpriteImport("Assets/Sprite/UI/btn_difficulty.png", 100f);
        SetSpriteImport("Assets/Sprite/UI/btn_settings.png", 100f);
        SetSpriteImport("Assets/Sprite/UI/btn_exit.png", 100f);
    }

    private static void SetSpriteImport(string assetPath, float ppu, bool fullRect = false)
    {
        if (!File.Exists(assetPath))
            return;

        var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
        if (importer == null)
        {
            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.Default);
            importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer == null)
                return;
        }

        bool changed = false;
        if (importer.textureType != TextureImporterType.Sprite)
        {
            importer.textureType = TextureImporterType.Sprite;
            changed = true;
        }
        if (importer.spriteImportMode != SpriteImportMode.Single)
        {
            importer.spriteImportMode = SpriteImportMode.Single;
            changed = true;
        }
        if (Mathf.Abs(importer.spritePixelsPerUnit - ppu) > 0.1f)
        {
            importer.spritePixelsPerUnit = ppu;
            changed = true;
        }

        if (fullRect)
        {
            TextureImporterSettings tis = new TextureImporterSettings();
            importer.ReadTextureSettings(tis);
            if (tis.spriteMeshType != SpriteMeshType.FullRect)
            {
                tis.spriteMeshType = SpriteMeshType.FullRect;
                importer.SetTextureSettings(tis);
                changed = true;
            }
        }

        if (changed)
            importer.SaveAndReimport();
    }

    private static void UpdateLevelDataAssets(Sprite normalSprite, Sprite goldSprite, Sprite rottenSprite)
    {
        for (int i = 0; i < Configs.Length; i++)
        {
            LevelConfig cfg = Configs[i];
            string path = $"Assets/Data/Levels/LevelData_Level{cfg.level}.asset";
            LevelData data = AssetDatabase.LoadAssetAtPath<LevelData>(path);
            if (data == null)
            {
                Debug.LogWarning($"[MandarinPolishSetup] Не найден {path}");
                continue;
            }

            Sprite art = AssetDatabase.LoadAssetAtPath<Sprite>(cfg.artPath);
            if (art != null)
            {
                data.introImage = art;
                data.menuPreviewImage = art;
            }

            data.normalSprite = normalSprite;
            data.goldSprite = goldSprite;
            data.rottenSprite = rottenSprite;
            data.groundSprite = AssetDatabase.LoadAssetAtPath<Sprite>($"Assets/Sprite/Environment/ground_L{cfg.level}.png");
            data.wallSprite = AssetDatabase.LoadAssetAtPath<Sprite>($"Assets/Sprite/Environment/wall_L{cfg.level}.png");

            data.unlockScore = cfg.unlockScore;
            data.pointsPerStage = cfg.pointsPerStage;
            data.maxStage = 10;
            data.speedMultiplier = cfg.speedMult;
            data.warningMultiplier = cfg.warnMult;
            data.goldChanceBonus = cfg.goldBonus;
            data.rottenChanceBonus = cfg.rottenBonus;
            data.windStrength = cfg.wind;
            data.cameraBackgroundColor = cfg.bgColor;
            data.accentColor = cfg.accentColor;
            data.levelLore = cfg.lore;

            EditorUtility.SetDirty(data);
        }
    }

    private static TMP_FontAsset GetOrCreateGameFont(string ttfPath, string assetPath, TMP_FontAsset fallback)
    {
        TMP_FontAsset existing = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(assetPath);
        if (existing != null)
        {
            if (existing.HasCharacter('А') && existing.HasCharacter('я') && existing.atlasTextures != null && existing.atlasTextures.Length > 0 && existing.atlasTextures[0] != null)
                return existing;

            AssetDatabase.DeleteAsset(assetPath);
        }

        Font sourceFont = AssetDatabase.LoadAssetAtPath<Font>(ttfPath);
        if (sourceFont == null)
            return fallback;

        TMP_FontAsset fontAsset = TMP_FontAsset.CreateFontAsset(
            sourceFont, 64, 6, GlyphRenderMode.SDFAA, 1024, 1024, AtlasPopulationMode.Dynamic);

        if (fontAsset == null)
            return fallback;

        fontAsset.name = Path.GetFileNameWithoutExtension(assetPath);
        string dir = Path.GetDirectoryName(assetPath);
        if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            Directory.CreateDirectory(dir);

        AssetDatabase.CreateAsset(fontAsset, assetPath);

        if (fontAsset.atlasTextures != null && fontAsset.atlasTextures.Length > 0 && fontAsset.atlasTextures[0] != null)
        {
            fontAsset.atlasTextures[0].name = fontAsset.name + " Atlas";
            AssetDatabase.AddObjectToAsset(fontAsset.atlasTextures[0], fontAsset);
        }

        if (fontAsset.material != null)
        {
            fontAsset.material.name = fontAsset.name + " Material";
            AssetDatabase.AddObjectToAsset(fontAsset.material, fontAsset);
        }

        const string chars =
            "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz" +
            "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯабвгдеёжзийклмнопрстуфхцчшщъыьэюя" +
            "0123456789.,!?:;-—+*/()[]<>\"'% ";
        fontAsset.TryAddCharacters(chars, out _);
        fontAsset.ReadFontAssetDefinition();

        if (!fontAsset.HasCharacter('А') || !fontAsset.HasCharacter('я'))
        {
            AssetDatabase.DeleteAsset(assetPath);
            return fallback;
        }

        EditorUtility.SetDirty(fontAsset);
        AssetDatabase.SaveAssets();
        return fontAsset;
    }

    private static void ApplyFontsToScene(TMP_FontAsset displayFont, TMP_FontAsset bodyFont)
    {
        if (displayFont == null && bodyFont == null)
            return;

        foreach (TMP_Text tmp in Resources.FindObjectsOfTypeAll<TMP_Text>())
        {
            if (!tmp.gameObject.scene.IsValid() || !tmp.gameObject.scene.isLoaded || EditorUtility.IsPersistent(tmp.gameObject))
                continue;

            bool isBody = tmp.name.ToLowerInvariant().Contains("lore") ||
                          tmp.name.ToLowerInvariant().Contains("description") ||
                          tmp.name.ToLowerInvariant().Contains("title") ||
                          tmp.name.ToLowerInvariant().Contains("subtitle");
            TMP_FontAsset target = isBody ? (bodyFont != null ? bodyFont : displayFont) : (displayFont != null ? displayFont : bodyFont);
            if (target != null)
                tmp.font = target;

            if (tmp.name.ToLowerInvariant().Contains("title"))
                tmp.color = new Color(1f, 0.91f, 0.68f, 1f);
            else if (tmp.color == Color.white)
                tmp.color = new Color(1f, 0.97f, 0.90f, 1f);

            tmp.outlineColor = new Color32(14, 12, 22, 235);
            tmp.outlineWidth = 0.14f;
            if (tmp.name == "LevelText" || tmp.name == "ScoreText" || tmp.name == "LivesText")
                tmp.overflowMode = TextOverflowModes.Overflow;
            EditorUtility.SetDirty(tmp);
        }
    }

    private static void WireMainMenuScene(TMP_FontAsset displayFont, TMP_FontAsset bodyFont)
    {
        string menuPath = "Assets/Scenes/MainMenu.unity";
        if (!File.Exists(menuPath))
            return;

        Scene scene = EditorSceneManager.OpenScene(menuPath, OpenSceneMode.Single);
        MainMenu menu = Object.FindAnyObjectByType<MainMenu>();
        if (menu != null)
        {
            SerializedObject so = new SerializedObject(menu);
            SerializedProperty levelsProp = so.FindProperty("levels");
            if (levelsProp != null)
            {
                levelsProp.arraySize = 10;
                for (int i = 0; i < 10; i++)
                {
                    LevelData data = AssetDatabase.LoadAssetAtPath<LevelData>($"Assets/Data/Levels/LevelData_Level{i + 1}.asset");
                    levelsProp.GetArrayElementAtIndex(i).objectReferenceValue = data;
                }
            }

            ApplyMenuButtonSprite("PlayButton", "Assets/Sprite/UI/btn_play.png");
            ApplyMenuButtonSprite("LocationsButton", "Assets/Sprite/UI/btn_locations.png");
            ApplyMenuButtonSprite("SettingsButton", "Assets/Sprite/UI/btn_settings.png");
            ApplyMenuButtonSprite("ExitButton", "Assets/Sprite/UI/btn_exit.png");
            ApplyMenuButtonSprite("BackFromLocationsButton", "Assets/Sprite/UI/btn_exit.png");

            EnsureDifficultyButton(menu, so);
            ArrangeMainMenuLayout();
            ArrangeLocationsPanelLayout();
            ApplyFontsToScene(displayFont, bodyFont);

            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(menu);
        }

        EditorSceneManager.SaveScene(scene);
    }

    private static void ArrangeMainMenuLayout()
    {
        SetRect("PlayButton", new Vector2(0f, 175f), new Vector2(420f, 90f));
        SetRect("LocationsButton", new Vector2(0f, 65f), new Vector2(420f, 90f));
        SetRect("DifficultyButton", new Vector2(0f, -45f), new Vector2(420f, 90f));
        SetRect("DifficultyDescriptionText", new Vector2(0f, -122f), new Vector2(720f, 56f));
        SetRect("ExitButton", new Vector2(0f, -215f), new Vector2(420f, 90f));
    }

    private static void ArrangeLocationsPanelLayout()
    {
        SetRect("LocationsTitleText", new Vector2(0f, 390f), new Vector2(800f, 70f));

        Vector2 cardSize = new Vector2(380f, 138f);
        float[] xs = { -430f, 0f, 430f };
        float[] ys = { 250f, 90f, -70f };

        for (int i = 0; i < 9; i++)
        {
            int row = i / 3;
            int col = i % 3;
            SetRect($"Location{i + 1}Button", new Vector2(xs[col], ys[row]), cardSize);
        }

        SetRect("Location10Button", new Vector2(0f, -230f), new Vector2(540f, 130f));
        SetRect("BackFromLocationsButton", new Vector2(0f, -365f), new Vector2(360f, 72f));
    }

    private static GameObject FindInScene(string objectName)
    {
        foreach (GameObject go in Resources.FindObjectsOfTypeAll<GameObject>())
        {
            if (go.name == objectName && go.scene.IsValid() && go.scene.isLoaded && !EditorUtility.IsPersistent(go))
                return go;
        }
        return null;
    }

    private static void SetRect(string objectName, Vector2 pos, Vector2 size)
    {
        GameObject go = FindInScene(objectName);
        if (go == null)
            return;

        RectTransform rt = go.GetComponent<RectTransform>();
        if (rt == null)
            return;

        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        EditorUtility.SetDirty(rt);
    }

    private static void ApplyMenuButtonSprite(string buttonName, string spritePath)
    {
        GameObject go = FindInScene(buttonName);
        if (go == null)
            return;

        Image img = go.GetComponent<Image>();
        Sprite sp = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
        if (img != null && sp != null)
        {
            img.sprite = sp;
            img.type = Image.Type.Simple;
            img.color = Color.white;
        }
    }

    private static void EnsureDifficultyButton(MainMenu menu, SerializedObject menuSo)
    {
        SerializedProperty diffTextProp = menuSo.FindProperty("difficultyButtonText");
        SerializedProperty diffDescProp = menuSo.FindProperty("difficultyDescriptionText");

        TMP_FontAsset font = Object.FindAnyObjectByType<TMP_Text>()?.font;

        SerializedProperty mainPanelProp = menuSo.FindProperty("mainPanel");
        GameObject mainPanel = mainPanelProp != null ? mainPanelProp.objectReferenceValue as GameObject : null;

        GameObject existing = FindInScene("DifficultyButton");
        if (existing != null)
        {
            ApplyMenuButtonSprite("DifficultyButton", "Assets/Sprite/UI/btn_difficulty.png");
            RectTransform ert = existing.GetComponent<RectTransform>();
            if (ert != null)
                ert.sizeDelta = new Vector2(420f, 90f);
            if (diffTextProp != null && diffTextProp.objectReferenceValue == null)
                diffTextProp.objectReferenceValue = existing.GetComponentInChildren<TMP_Text>();
        }
        else if (mainPanel != null)
        {
            GameObject go = new GameObject("DifficultyButton", typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(mainPanel.transform, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(420f, 90f);
            rt.anchoredPosition = new Vector2(0f, -45f);

            Image img = go.GetComponent<Image>();
            Sprite diffSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprite/UI/btn_difficulty.png");
            if (diffSprite != null)
            {
                img.sprite = diffSprite;
                img.color = Color.white;
            }
            else
            {
                img.color = new Color(0.45f, 0.35f, 0.72f, 1f);
            }

            Button btn = go.GetComponent<Button>();
            var method = typeof(MainMenu).GetMethod("CycleDifficulty");
            if (method != null)
            {
                var action = (UnityEngine.Events.UnityAction)System.Delegate.CreateDelegate(typeof(UnityEngine.Events.UnityAction), menu, method);
                UnityEditor.Events.UnityEventTools.AddPersistentListener(btn.onClick, action);
            }

            GameObject txtGo = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
            txtGo.transform.SetParent(go.transform, false);
            RectTransform trt = txtGo.GetComponent<RectTransform>();
            trt.anchorMin = Vector2.zero;
            trt.anchorMax = Vector2.one;
            trt.offsetMin = new Vector2(56f, 0f);
            trt.offsetMax = new Vector2(-14f, 0f);

            TMP_Text tmp = txtGo.GetComponent<TextMeshProUGUI>();
            tmp.text = "Сложность: Обычная";
            tmp.fontSize = 24;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = Color.white;
            if (font != null)
                tmp.font = font;

            if (diffTextProp != null)
                diffTextProp.objectReferenceValue = tmp;
        }

        if (mainPanel != null)
        {
            GameObject descGo = FindInScene("DifficultyDescriptionText");
            if (descGo == null)
            {
                descGo = new GameObject("DifficultyDescriptionText", typeof(RectTransform), typeof(TextMeshProUGUI));
                descGo.transform.SetParent(mainPanel.transform, false);
            }

            RectTransform drt = descGo.GetComponent<RectTransform>();
            drt.sizeDelta = new Vector2(720f, 56f);
            drt.anchoredPosition = new Vector2(0f, -122f);

            TMP_Text dtmp = descGo.GetComponent<TextMeshProUGUI>();
            dtmp.text = "Классический баланс: открывай локации за очки и собирай комбо Живого Света.";
            dtmp.fontSize = 20;
            dtmp.alignment = TextAlignmentOptions.Center;
            dtmp.color = new Color(1f, 0.95f, 0.82f, 1f);
            dtmp.outlineColor = new Color32(10, 10, 16, 235);
            dtmp.outlineWidth = 0.22f;
            dtmp.textWrappingMode = TextWrappingModes.Normal;
            if (font != null)
                dtmp.font = font;

            if (diffDescProp != null)
                diffDescProp.objectReferenceValue = dtmp;
        }
    }

    private static void WireAllScenes(Sprite normalSprite, Sprite goldSprite, Sprite rottenSprite, TMP_FontAsset displayFont, TMP_FontAsset bodyFont)
    {
        string currentScenePath = SceneManager.GetActiveScene().path;

        AudioClip jumpClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX/sfx_jump.wav");
        AudioClip dashClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX/sfx_dash.wav");
        AudioClip normalClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX/sfx_catch_normal.wav");
        AudioClip goldClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX/sfx_catch_gold.wav");
        AudioClip rottenClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX/sfx_catch_rotten.wav");
        AudioClip stoneClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX/sfx_stone_hit.wav");
        AudioClip comboClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX/sfx_combo_up.wav");
        AudioClip unlockClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX/sfx_level_unlock.wav");
        AudioClip gameOverClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX/sfx_game_over.wav");

        for (int lvl = 1; lvl <= 10; lvl++)
        {
            string scenePath = $"Assets/Scenes/Level {lvl}.unity";
            if (!File.Exists(scenePath))
                continue;

            Scene scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);

            GameManager2D gm = Object.FindAnyObjectByType<GameManager2D>();
            if (gm != null)
            {
                SerializedObject so = new SerializedObject(gm);
                SetClip(so, "jumpSound", jumpClip);
                SetClip(so, "dashSound", dashClip);
                SetClip(so, "normalMandarinSound", normalClip);
                SetClip(so, "goldMandarinSound", goldClip);
                SetClip(so, "rottenMandarinSound", rottenClip);
                SetClip(so, "stoneHitSound", stoneClip);
                SetClip(so, "comboUpSound", comboClip);
                SetClip(so, "levelUnlockSound", unlockClip);
                SetClip(so, "gameOverSound", gameOverClip);

                EnsurePausePanel(gm, so);
                EnsureNextLevelButton(gm, so);

                so.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(gm);
            }

            Sprite groundSprite = AssetDatabase.LoadAssetAtPath<Sprite>($"Assets/Sprite/Environment/ground_L{lvl}.png");
            Sprite wallSprite = AssetDatabase.LoadAssetAtPath<Sprite>($"Assets/Sprite/Environment/wall_L{lvl}.png");

            if (groundSprite != null)
            {
                GameObject[] finishes = GameObject.FindGameObjectsWithTag("Finish");
                foreach (GameObject f in finishes)
                {
                    f.transform.localScale = Vector3.one;
                    f.transform.position = new Vector3(0f, -4.55f, 0f);

                    BoxCollider2D box = f.GetComponent<BoxCollider2D>();
                    if (box != null)
                    {
                        box.isTrigger = false;
                        box.offset = Vector2.zero;
                        box.size = new Vector2(24f, 1.0f);
                        EditorUtility.SetDirty(box);
                    }

                    SpriteRenderer fsr = f.GetComponent<SpriteRenderer>();
                    if (fsr != null)
                    {
                        fsr.sprite = groundSprite;
                        fsr.drawMode = SpriteDrawMode.Tiled;
                        fsr.tileMode = SpriteTileMode.Continuous;
                        fsr.size = new Vector2(24f, 1.0f);
                        fsr.sortingOrder = 1;
                        EditorUtility.SetDirty(fsr);
                    }

                    EditorUtility.SetDirty(f.transform);
                }
            }

            RemoveWallVisualAndPosition("WallLeft", -9.15f);
            RemoveWallVisualAndPosition("WallRight", 9.15f);

            Sprite bgArt = AssetDatabase.LoadAssetAtPath<Sprite>(Configs[lvl - 1].artPath);
            if (bgArt != null)
            {
                GameObject bgObj = GameObject.Find("LevelBackground");
                if (bgObj == null)
                    bgObj = new GameObject("LevelBackground");

                bgObj.transform.position = new Vector3(0f, 0f, 2f);

                SpriteRenderer bgSr = bgObj.GetComponent<SpriteRenderer>();
                if (bgSr == null)
                    bgSr = bgObj.AddComponent<SpriteRenderer>();

                bgSr.sprite = bgArt;
                bgSr.sortingOrder = -50;
                bgSr.color = new Color(0.58f, 0.59f, 0.66f, 1f);

                float sw = Mathf.Max(0.1f, bgArt.bounds.size.x);
                float sh = Mathf.Max(0.1f, bgArt.bounds.size.y);
                float scale = Mathf.Max(18.2f / sw, 10.2f / sh);
                bgObj.transform.localScale = new Vector3(scale, scale, 1f);
                EditorUtility.SetDirty(bgObj.transform);
                EditorUtility.SetDirty(bgSr);
            }

            ApplyFontsToScene(displayFont, bodyFont);

            scrMandarin[] mandarins = Object.FindObjectsByType<scrMandarin>();
            foreach (scrMandarin m in mandarins)
            {
                MeshRenderer mr = m.GetComponent<MeshRenderer>();
                if (mr != null)
                    Object.DestroyImmediate(mr);

                MeshFilter mf = m.GetComponent<MeshFilter>();
                if (mf != null)
                    Object.DestroyImmediate(mf);

                SpriteRenderer sr = m.GetComponent<SpriteRenderer>();
                if (sr == null)
                    sr = m.gameObject.AddComponent<SpriteRenderer>();

                if (sr != null)
                    sr.sortingOrder = 10;

                SerializedObject mso = new SerializedObject(m);
                mso.FindProperty("normalSprite").objectReferenceValue = normalSprite;
                mso.FindProperty("goldSprite").objectReferenceValue = goldSprite;
                mso.FindProperty("rottenSprite").objectReferenceValue = rottenSprite;
                mso.FindProperty("minX").floatValue = -8.2f;
                mso.FindProperty("maxX").floatValue = 8.2f;
                mso.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(m);
            }

            EditorSceneManager.SaveScene(scene);
        }

        if (!string.IsNullOrEmpty(currentScenePath) && File.Exists(currentScenePath))
            EditorSceneManager.OpenScene(currentScenePath, OpenSceneMode.Single);
    }

    private static void RemoveWallVisualAndPosition(string wallName, float wallX)
    {
        GameObject wall = GameObject.Find(wallName);
        if (wall == null)
            return;

        wall.transform.position = new Vector3(wallX, 0f, 0f);
        EditorUtility.SetDirty(wall.transform);

        SpriteRenderer ownSr = wall.GetComponent<SpriteRenderer>();
        if (ownSr != null)
            Object.DestroyImmediate(ownSr);

        Transform visTransform = wall.transform.Find("WallVisual");
        if (visTransform != null)
            Object.DestroyImmediate(visTransform.gameObject);
    }

    private static void SetClip(SerializedObject so, string propName, AudioClip clip)
    {
        SerializedProperty prop = so.FindProperty(propName);
        if (prop != null && clip != null)
            prop.objectReferenceValue = clip;
    }

    private static void EnsurePausePanel(GameManager2D gm, SerializedObject gmSo)
    {
        SerializedProperty pauseProp = gmSo.FindProperty("pausePanel");
        if (pauseProp == null || pauseProp.objectReferenceValue != null)
            return;

        Canvas canvas = Object.FindAnyObjectByType<Canvas>();
        if (canvas == null)
            return;

        TMP_FontAsset font = FindSceneFont(gmSo);

        GameObject panel = new GameObject("PausePanel", typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(canvas.transform, false);
        RectTransform rt = panel.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        Image bg = panel.GetComponent<Image>();
        bg.color = new Color(0.05f, 0.06f, 0.10f, 0.78f);

        CreateLabel(panel.transform, "PauseTitle", "ПАУЗА", 44, new Vector2(0f, 110f), font);
        CreateButton(panel.transform, "ResumeButton", "Продолжить (Esc)", new Vector2(0f, 20f), font, gm, "TogglePause");
        CreateButton(panel.transform, "RestartButton", "Заново (R)", new Vector2(0f, -55f), font, gm, "RestartGame");
        CreateButton(panel.transform, "MenuButton", "В главное меню", new Vector2(0f, -130f), font, gm, "ReturnToMainMenu");

        panel.SetActive(false);
        pauseProp.objectReferenceValue = panel;
    }

    private static void EnsureNextLevelButton(GameManager2D gm, SerializedObject gmSo)
    {
        SerializedProperty nextBtnProp = gmSo.FindProperty("nextLevelButton");
        if (nextBtnProp == null || nextBtnProp.objectReferenceValue != null)
            return;

        SerializedProperty goPanelProp = gmSo.FindProperty("gameOverPanel");
        if (goPanelProp == null || goPanelProp.objectReferenceValue == null)
            return;

        GameObject goPanel = goPanelProp.objectReferenceValue as GameObject;
        if (goPanel == null)
            return;

        TMP_FontAsset font = FindSceneFont(gmSo);
        Button btn = CreateButton(goPanel.transform, "NextLevelButton", "Следующий уровень (N)", new Vector2(0f, -185f), font, gm, "LoadNextLevel");
        btn.gameObject.SetActive(false);
        nextBtnProp.objectReferenceValue = btn;
    }

    private static TMP_FontAsset FindSceneFont(SerializedObject gmSo)
    {
        SerializedProperty scoreProp = gmSo.FindProperty("scoreText");
        if (scoreProp != null && scoreProp.objectReferenceValue is TMP_Text t && t.font != null)
            return t.font;

        TMP_Text any = Object.FindAnyObjectByType<TMP_Text>();
        return any != null ? any.font : null;
    }

    private static void CreateLabel(Transform parent, string name, string text, float size, Vector2 pos, TMP_FontAsset font)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(480f, 80f);
        rt.anchoredPosition = pos;

        TMP_Text tmp = go.GetComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = size;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;
        if (font != null)
            tmp.font = font;
    }

    private static Button CreateButton(Transform parent, string name, string caption, Vector2 pos, TMP_FontAsset font, GameManager2D target, string methodName)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(300f, 54f);
        rt.anchoredPosition = pos;

        Image img = go.GetComponent<Image>();
        img.color = new Color(0.95f, 0.56f, 0.14f, 1f);

        Button btn = go.GetComponent<Button>();
        var method = typeof(GameManager2D).GetMethod(methodName);
        if (method != null)
        {
            var action = (UnityEngine.Events.UnityAction)System.Delegate.CreateDelegate(typeof(UnityEngine.Events.UnityAction), target, method);
            UnityEditor.Events.UnityEventTools.AddPersistentListener(btn.onClick, action);
        }

        GameObject txtGo = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
        txtGo.transform.SetParent(go.transform, false);
        RectTransform trt = txtGo.GetComponent<RectTransform>();
        trt.anchorMin = Vector2.zero;
        trt.anchorMax = Vector2.one;
        trt.offsetMin = Vector2.zero;
        trt.offsetMax = Vector2.zero;

        TMP_Text tmp = txtGo.GetComponent<TextMeshProUGUI>();
        tmp.text = caption;
        tmp.fontSize = 22;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;
        if (font != null)
            tmp.font = font;

        return btn;
    }
}
