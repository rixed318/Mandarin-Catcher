using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using TMPro;

namespace TAOM2D.Editor
{
    [InitializeOnLoad]
    public static class TMPPlaymodeCrashFix
    {
        private const string CyrillicCharacters =
            "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ" +
            "абвгдеёжзийклмнопрстуфхцчшщъыьэюя" +
            "0123456789.,!?:;\"'«»—–()[]{}/*+-=%$#@№~ " +
            "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";

        private static bool isInitialized = false;

        static TMPPlaymodeCrashFix()
        {
            EditorApplication.update += OnEditorFirstUpdate;
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
        }

        private static void OnEditorFirstUpdate()
        {
            if (isInitialized)
                return;

            isInitialized = true;
            EditorApplication.update -= OnEditorFirstUpdate;

            ApplyProtection();
            EnsureCyrillicBakedInEditMode();
        }

        private static void OnPlayModeChanged(PlayModeStateChange state)
        {
            ApplyProtection();

            if (state == PlayModeStateChange.ExitingEditMode || state == PlayModeStateChange.EnteredPlayMode)
            {
                ClearReimportQueue();
            }
        }

        [MenuItem("Tools/TextMeshPro/Pre-bake Cyrillic Glyphs")]
        public static void EnsureCyrillicBakedInEditMode()
        {
            if (EditorApplication.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode)
                return;

            bool anyModified = false;
            string[] guids = AssetDatabase.FindAssets("t:TMP_FontAsset");

            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                TMP_FontAsset font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);

                if (font != null)
                {
                    // Check if Russian 'я' or 'А' is missing
                    if (!font.HasCharacter('я') || !font.HasCharacter('А'))
                    {
                        if (font.atlasPopulationMode == AtlasPopulationMode.Dynamic ||
                            font.atlasPopulationMode == AtlasPopulationMode.DynamicOS)
                        {
                            bool success = font.TryAddCharacters(CyrillicCharacters);
                            if (success)
                            {
                                EditorUtility.SetDirty(font);
                                anyModified = true;
                                Debug.Log($"[TMPPlaymodeCrashFix] Pre-baked Cyrillic glyphs into: {font.name} at {path}");
                            }
                        }
                    }
                }
            }

            if (anyModified)
            {
                AssetDatabase.SaveAssets();
            }
        }

        public static void ApplyProtection()
        {
            try
            {
                FieldInfo field = typeof(TMP_FontAsset).GetField("RegisterResourceForReimport",
                    BindingFlags.Static | BindingFlags.NonPublic);

                if (field != null)
                {
                    var existingDelegate = field.GetValue(null) as Action<TMP_FontAsset>;

                    Action<TMP_FontAsset> safeCallback = (fontAsset) =>
                    {
                        // CRITICAL LINUX FIX:
                        // Calling AssetDatabase.ImportAsset mid-frame in Play mode crashes Unity 6 PreviewRenderUtility with SIGSEGV (0x290)!
                        if (EditorApplication.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode)
                        {
                            return;
                        }

                        existingDelegate?.Invoke(fontAsset);
                    };

                    field.SetValue(null, safeCallback);
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[TMPPlaymodeCrashFix] ApplyProtection exception: " + ex.Message);
            }
        }

        public static void ClearReimportQueue()
        {
            try
            {
                Type resourceManagerType = null;
                foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
                {
                    resourceManagerType = assembly.GetType("TMPro.TMP_EditorResourceManager");
                    if (resourceManagerType != null)
                        break;
                }

                if (resourceManagerType != null)
                {
                    PropertyInfo instanceProp = resourceManagerType.GetProperty("instance",
                        BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public);
                    object instance = instanceProp?.GetValue(null);

                    if (instance != null)
                    {
                        FieldInfo queueField = resourceManagerType.GetField("m_ObjectReImportQueue",
                            BindingFlags.Instance | BindingFlags.NonPublic);
                        if (queueField != null)
                        {
                            var queue = queueField.GetValue(instance) as IList;
                            queue?.Clear();
                        }

                        FieldInfo lookupField = resourceManagerType.GetField("m_ObjectReImportQueueLookup",
                            BindingFlags.Instance | BindingFlags.NonPublic);
                        if (lookupField != null)
                        {
                            object lookup = lookupField.GetValue(instance);
                            MethodInfo clearMethod = lookup?.GetType().GetMethod("Clear");
                            clearMethod?.Invoke(lookup, null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[TMPPlaymodeCrashFix] ClearReimportQueue exception: " + ex.Message);
            }
        }
    }
}

