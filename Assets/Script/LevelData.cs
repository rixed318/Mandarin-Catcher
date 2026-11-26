using UnityEngine;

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

    [Header("Audio")]
    public AudioClip levelMusic;

    [Header("Visual")]
    public Color cameraBackgroundColor = new Color(0.2f, 0.35f, 0.55f);
}