// ==============================================================
//  ImageAnimationGenerator.cs
//  Letakkan file ini di folder: Assets/Editor/
// ==============================================================

#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.UI;

namespace LostMemories.Editor
{
    public class ImageAnimationGenerator : EditorWindow
    {
        // --- Konfigurasi ---
        private const string OutputFolder = "Assets/Animations/Generated";

        // Action keyword yang valid (suffix setelah prefix karakter)
        private static readonly string[] KnownActionSuffixes =
        {
            "idle", "hurt", "death", "walk", "movement",
            "attack", "attack01", "attack02", "attack03",
            "take_damage", "take damage",
            "Idle", "Hurt", "Death",
            "Attack", "Attack01", "Attack02", "Attack03",
        };

        private const string ImageSpriteProperty = "m_Sprite";

        // --- Window state ---
        private AnimatorController sourceController;
        private string             characterName   = "Soldier";   // prefix output file
        private string             clipPrefix      = "";           // prefix clip di Aseprite (kosong = pakai characterName)
        private bool               overwriteExisting = true;
        private bool               showAllClips    = false;        // preview semua clip di controller
        private Vector2            scrollPos;
        private readonly List<string> log = new List<string>();

        // -------------------------------------------------------
        // Menu entry
        // -------------------------------------------------------
        [MenuItem("Tools/Lost Memories/Generate Image Clips")]
        public static void OpenWindow()
        {
            var window = GetWindow<ImageAnimationGenerator>("Image Clip Generator");
            window.minSize = new Vector2(460, 420);
            window.Show();
        }

        // -------------------------------------------------------
        // GUI
        // -------------------------------------------------------
        private void OnGUI()
        {
            GUILayout.Label("Lost Memories — Image Animation Generator", EditorStyles.boldLabel);
            EditorGUILayout.Space(6);

            characterName = EditorGUILayout.TextField("Nama Karakter (prefix output)", characterName);

            // Field baru: prefix clip di Aseprite
            EditorGUILayout.BeginHorizontal();
            clipPrefix = EditorGUILayout.TextField(new GUIContent(
                "Prefix Clip di Aseprite",
                "Nama prefix clip di AnimatorController. Kosongkan untuk pakai Nama Karakter.\n" +
                "Contoh: 'skeleton2' akan menangkap skeleton2_idle, skeleton2_attack, dll.\n" +
                "Kosong = cocokkan berdasarkan action suffix saja (Idle, Attack, dll)"),
                clipPrefix);
            if (GUILayout.Button("Reset", GUILayout.Width(50)))
                clipPrefix = "";
            EditorGUILayout.EndHorizontal();

            // Info box tentang filter yang aktif
            string activePrefix = string.IsNullOrWhiteSpace(clipPrefix) ? characterName : clipPrefix;
            EditorGUILayout.HelpBox(
                $"Filter aktif: clip yang namanya mengandung \"{activePrefix.ToLower()}\" (case-insensitive)\n" +
                $"Output file: {characterName}_[clipname]_Image.anim",
                MessageType.Info);

            EditorGUILayout.Space(4);

            sourceController = (AnimatorController)EditorGUILayout.ObjectField(
                "Animator Controller Sumber",
                sourceController,
                typeof(AnimatorController),
                false
            );

            overwriteExisting = EditorGUILayout.Toggle("Timpa clip yang sudah ada", overwriteExisting);

            // Preview clips yang akan dideteksi
            if (sourceController != null)
            {
                showAllClips = EditorGUILayout.Foldout(showAllClips, "Preview clip di controller ini");
                if (showAllClips)
                {
                    EditorGUI.indentLevel++;
                    string filterKey = string.IsNullOrWhiteSpace(clipPrefix) ? characterName : clipPrefix;
                    foreach (var clip in sourceController.animationClips)
                    {
                        bool willMatch = ClipMatchesFilter(clip.name, filterKey);
                        string mark = willMatch ? "✓" : "✗";
                        Color prev = GUI.color;
                        GUI.color = willMatch ? Color.green : Color.gray;
                        GUILayout.Label($"  {mark} {clip.name}", EditorStyles.miniLabel);
                        GUI.color = prev;
                    }
                    EditorGUI.indentLevel--;
                }
            }

            EditorGUILayout.Space(8);

            bool ready = sourceController != null && !string.IsNullOrWhiteSpace(characterName);
            GUI.enabled = ready;

            if (GUILayout.Button("Generate Semua Image Clips", GUILayout.Height(36)))
            {
                log.Clear();
                RunGeneration();
            }

            GUI.enabled = true;

            if (!ready)
            {
                EditorGUILayout.HelpBox(
                    "Isi Nama Karakter dan pilih Animator Controller terlebih dahulu.",
                    MessageType.Info
                );
            }

            // Log area
            EditorGUILayout.Space(8);
            GUILayout.Label("Log:", EditorStyles.boldLabel);
            scrollPos = EditorGUILayout.BeginScrollView(scrollPos, GUILayout.Height(160));
            foreach (string line in log)
            {
                GUILayout.Label(line, EditorStyles.miniLabel);
            }
            EditorGUILayout.EndScrollView();
        }

        // -------------------------------------------------------
        // Cek apakah nama clip cocok dengan filter
        // -------------------------------------------------------
        private bool ClipMatchesFilter(string clipName, string filterKey)
        {
            string nameLower = clipName.ToLower();
            string keyLower  = filterKey.ToLower();

            // 1. Nama clip mengandung filterKey (misal "skeleton2" ada di "skeleton2_idle")
            if (nameLower.Contains(keyLower))
                return true;

            // 2. Exact match dengan KnownActionSuffixes (untuk karakter single-word seperti Soldier)
            if (KnownActionSuffixes.Any(s => s.ToLower() == nameLower))
                return true;

            return false;
        }

        // -------------------------------------------------------
        // Generation
        // -------------------------------------------------------
        private void RunGeneration()
        {
            if (!AssetDatabase.IsValidFolder(OutputFolder))
            {
                string parent     = Path.GetDirectoryName(OutputFolder);
                string folderName = Path.GetFileName(OutputFolder);
                AssetDatabase.CreateFolder(parent, folderName);
                Log($"Folder dibuat: {OutputFolder}");
            }

            int generated = 0;
            int skipped   = 0;

            foreach (AnimationClip sourceClip in CollectSourceClips())
            {
                string outputPath = $"{OutputFolder}/{characterName}_{sourceClip.name}_Image.anim";

                if (!overwriteExisting && AssetDatabase.LoadAssetAtPath<AnimationClip>(outputPath) != null)
                {
                    Log($"[SKIP] {sourceClip.name} (sudah ada, overwrite=false)");
                    skipped++;
                    continue;
                }

                AnimationClip newClip = BuildImageClip(sourceClip);
                if (newClip == null)
                {
                    Log($"[GAGAL] {sourceClip.name} — tidak ada sprite binding yang bisa dibaca");
                    continue;
                }

                AssetDatabase.DeleteAsset(outputPath);
                AssetDatabase.CreateAsset(newClip, outputPath);
                Log($"[OK] {characterName}_{sourceClip.name}_Image.anim → {outputPath}");
                generated++;
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Log($"── Selesai. {generated} clip di-generate, {skipped} di-skip. ──");
        }

        private IEnumerable<AnimationClip> CollectSourceClips()
        {
            var found = new List<AnimationClip>();
            string filterKey = string.IsNullOrWhiteSpace(clipPrefix) ? characterName : clipPrefix;

            Log($"[FILTER] Mencari clip dengan keyword: \"{filterKey}\"");

            foreach (AnimationClip clip in sourceController.animationClips)
            {
                if (ClipMatchesFilter(clip.name, filterKey))
                {
                    found.Add(clip);
                    Log($"[DITEMUKAN] {clip.name} ({clip.frameRate} fps, {clip.length:F3}s)");
                }
                else
                {
                    Log($"[LEWATI] {clip.name}");
                }
            }

            if (found.Count == 0)
            {
                Log("[WARN] Tidak ada clip yang cocok. Periksa field 'Prefix Clip di Aseprite'.");
                Log("[WARN] Pastikan nama prefix sesuai dengan nama clip di AnimatorController.");
            }

            return found;
        }

        private AnimationClip BuildImageClip(AnimationClip source)
        {
            EditorCurveBinding[] bindings = AnimationUtility.GetObjectReferenceCurveBindings(source);

            EditorCurveBinding? spriteBinding = null;
            foreach (EditorCurveBinding b in bindings)
            {
                if (b.propertyName == ImageSpriteProperty)
                {
                    spriteBinding = b;
                    break;
                }
            }

            if (spriteBinding == null)
            {
                foreach (EditorCurveBinding b in bindings)
                {
                    if (b.propertyName.Contains("Sprite") || b.type == typeof(SpriteRenderer))
                    {
                        spriteBinding = b;
                        Log($"  [INFO] Binding fallback: {b.type.Name}.{b.propertyName}");
                        break;
                    }
                }
            }

            if (spriteBinding == null) return null;

            ObjectReferenceKeyframe[] sourceKeys =
                AnimationUtility.GetObjectReferenceCurve(source, spriteBinding.Value);

            if (sourceKeys == null || sourceKeys.Length == 0) return null;

            var newClip = new AnimationClip
            {
                frameRate = source.frameRate,
                name      = $"{characterName}_{source.name}_Image"
            };

            AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(source);
            AnimationUtility.SetAnimationClipSettings(newClip, settings);

            var imageBinding = new EditorCurveBinding
            {
                path         = "",
                type         = typeof(Image),
                propertyName = ImageSpriteProperty
            };

            AnimationUtility.SetObjectReferenceCurve(newClip, imageBinding, sourceKeys);

            Log($"  -> {sourceKeys.Length} keyframe, loop={settings.loopTime}");
            return newClip;
        }

        private void Log(string msg)
        {
            log.Add(msg);
            Debug.Log($"[ImageAnimGen] {msg}");
        }
    }
}
#endif