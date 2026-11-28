using UnityEngine;

public enum GameDifficulty
{
    Tourist = 0,
    Normal = 1,
    Hard = 2
}

[CreateAssetMenu(fileName = "LevelData", menuName = "Mandarin Catcher/Level Data")]
public class LevelData : ScriptableObject
{
    [Header("Scene")]
    public int locationNumber = 1;
    public string sceneName = "level 1";

    [Header("Menu")]
    public string menuName = "Мандариновый сад";
    public Sprite menuPreviewImage;

    [Header("Intro")]
    public string levelTitle = "Уровень 1 — Мандариновый сад";
    public string levelSubtitle = "Первый луч Живого Света";

    [TextArea(4, 12)]
    public string levelLore =
        "Серая Пелена только начала поглощать мир.\n" +
        "Тим приходит в старый мандариновый сад, где ещё сохранилось тепло солнца.\n" +
        "Здесь ему предстоит собрать первые плоды света и пробудить Компас, который укажет путь дальше.\n" +
        "Но будь осторожен: не все мандарины уцелели.";

    public Sprite introImage;

    [Header("Items")]
    public string normalItemName = "Мандарин";
    public string goldItemName = "Золотой мандарин";
    public string badItemName = "Гнилой мандарин";

    public Material normalMaterial;
    public Material goldMaterial;
    public Material rottenMaterial;

    [Header("2D Item Sprites (Optional)")]
    public Sprite normalSprite;
    public Sprite goldSprite;
    public Sprite rottenSprite;

    [Header("Environment Sprites")]
    public Sprite groundSprite;
    public Sprite wallSprite;

    [Header("Audio")]
    public AudioClip levelMusic;

    [Header("Visual")]
    public Color cameraBackgroundColor = new Color(0.2f, 0.35f, 0.55f);
    public Color accentColor = new Color(1f, 0.65f, 0.15f, 1f);

    [Header("Gameplay Balance")]
    [Min(10)] public int unlockScore = 50;
    [Min(1)] public int pointsPerStage = 5;
    [Min(1)] public int maxStage = 10;
    [Range(0.7f, 2f)] public float speedMultiplier = 1f;
    [Range(0.5f, 1.5f)] public float warningMultiplier = 1f;
    [Range(0f, 0.25f)] public float goldChanceBonus = 0f;
    [Range(0f, 0.25f)] public float rottenChanceBonus = 0f;
    [Tooltip("Горизонтальный ветер при падении (например, для уровней 6 и 9).")]
    [Range(0f, 2.5f)] public float windStrength = 0f;
}