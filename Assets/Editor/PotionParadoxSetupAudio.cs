using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Menu: Potion Paradox > Setup Audio
// Membuat objek AudioManager (jika belum ada), mengisi efek suara dari folder Assets/Audio,
// memasang suara klik di semua tombol, dan mengisi musik dari berkas yang namanya memuat:
//   "menu", "game loop" atau "gameplay", "victory" (versi "short" untuk level biasa), "defeat"
// Slot yang sudah kamu isi sendiri tidak ditimpa. Aman dijalankan berulang kali.
public static class PotionParadoxSetupAudio
{
    private static readonly Sfx[] Types =
    {
        Sfx.Click, Sfx.Pickup, Sfx.PickupFail, Sfx.Brew, Sfx.BrewFail, Sfx.DeliverOk,
        Sfx.DeliverWrong, Sfx.Rewind, Sfx.Footstep, Sfx.TimerTick, Sfx.LevelStart
    };

    private static readonly string[][] ClipNames =
    {
        new[] { "sfx_click" },
        new[] { "sfx_pickup" },
        new[] { "sfx_pickup_fail" },
        new[] { "sfx_brew" },
        new[] { "sfx_brew_fail" },
        new[] { "sfx_deliver_ok" },
        new[] { "sfx_deliver_wrong" },
        new[] { "sfx_rewind" },
        new[] { "sfx_footstep_1", "sfx_footstep_2" },
        new[] { "sfx_timer_tick" },
        new[] { "sfx_level_start" }
    };

    private static readonly float[] Volumes = { 0.8f, 0.9f, 0.8f, 0.9f, 0.8f, 0.9f, 0.9f, 0.9f, 0.5f, 0.7f, 0.8f };

    [MenuItem("Potion Paradox/Setup Audio")]
    public static void Setup()
    {
        AudioManager am = Object.FindObjectOfType<AudioManager>();
        if (am == null)
        {
            GameObject go = new GameObject("AudioManager");
            Undo.RegisterCreatedObjectUndo(go, "Setup Audio");
            am = Undo.AddComponent<AudioManager>(go);
            AudioSource src = go.GetComponent<AudioSource>();
            if (src != null) src.playOnAwake = false;
        }

        SerializedObject so = new SerializedObject(am);
        string missing = "";

        // Efek suara.
        SerializedProperty sfxProp = so.FindProperty("sfx");
        if (sfxProp == null)
        {
            Debug.LogError("[Potion Paradox] Field 'sfx' tidak ditemukan. Pastikan AudioManager.cs versi terbaru sudah ter-compile.");
            return;
        }

        for (int i = 0; i < Types.Length; i++)
        {
            SerializedProperty entry = FindEntry(sfxProp, Types[i]);
            if (entry == null)
            {
                sfxProp.arraySize++;
                entry = sfxProp.GetArrayElementAtIndex(sfxProp.arraySize - 1);
                entry.FindPropertyRelative("type").enumValueIndex = (int)Types[i];
                entry.FindPropertyRelative("clips").arraySize = 0;
                entry.FindPropertyRelative("volume").floatValue = Volumes[i];
                entry.FindPropertyRelative("pitchRange").vector2Value = Types[i] == Sfx.Footstep
                    ? new Vector2(0.9f, 1.1f)
                    : new Vector2(0.95f, 1.05f);
            }

            SerializedProperty clips = entry.FindPropertyRelative("clips");
            bool filled = clips.arraySize > 0 && clips.GetArrayElementAtIndex(0).objectReferenceValue != null;
            if (filled) continue; // jangan timpa klip buatanmu sendiri

            string[] names = ClipNames[i];
            clips.arraySize = names.Length;
            for (int c = 0; c < names.Length; c++)
            {
                AudioClip clip = FindClip(names[c]);
                if (clip == null) missing += names[c] + "  ";
                clips.GetArrayElementAtIndex(c).objectReferenceValue = clip;
            }
        }

        // Suara latar dan musik (hanya mengisi slot yang masih kosong).
        FillIfEmpty(so, "ambientClip", "amb_room");
        // Musik dicocokkan lewat potongan nama berkas (huruf besar/kecil tidak berpengaruh), jadi tidak perlu diganti nama.
        FillMusic(so, "mainMenuMusic", new[] { new[] { "menu" } }, null);
        FillMusic(so, "gameLoopMusic", new[] { new[] { "game loop" }, new[] { "gameplay" } }, null);
        FillMusic(so, "victoryMusic", new[] { new[] { "victory", "short" }, new[] { "victory" } }, null);
        FillMusic(so, "finalVictoryMusic", new[] { new[] { "victory" } }, new[] { "short" });
        FillMusic(so, "defeatMusic", new[] { new[] { "defeat" } }, null);
        so.ApplyModifiedProperties();

        // Suara klik di semua tombol (termasuk yang nonaktif).
        int buttons = 0;
        foreach (Button b in Resources.FindObjectsOfTypeAll<Button>())
        {
            if (!b.gameObject.scene.IsValid() || b.gameObject.hideFlags != HideFlags.None) continue;
            if (b.GetComponent<ButtonClickSfx>() == null) Undo.AddComponent<ButtonClickSfx>(b.gameObject);
            buttons++;
        }

        EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());

        string note = missing == "" ? "" : " Berkas tidak ditemukan: " + missing + "(pastikan folder Audio sudah ada di Assets).";
        Debug.Log("[Potion Paradox] Setup Audio selesai. Tombol bersuara: " + buttons + "." + note + " Simpan scene dengan Ctrl+S.");
    }

    private static SerializedProperty FindEntry(SerializedProperty array, Sfx type)
    {
        for (int i = 0; i < array.arraySize; i++)
        {
            SerializedProperty e = array.GetArrayElementAtIndex(i);
            SerializedProperty t = e.FindPropertyRelative("type");
            if (t != null && t.enumValueIndex == (int)type) return e;
        }
        return null;
    }

    private static void FillIfEmpty(SerializedObject so, string field, string clipName)
    {
        SerializedProperty p = so.FindProperty(field);
        if (p == null || p.objectReferenceValue != null) return;

        AudioClip clip = FindClip(clipName);
        if (clip != null) p.objectReferenceValue = clip;
    }

    // Mengisi slot musik jika masih kosong. Tiap kelompok kata kunci dicoba berurutan;
    // sebuah berkas cocok bila nama (huruf kecil) memuat semua kata kunci dan tidak memuat kata terlarang.
    private static void FillMusic(SerializedObject so, string field, string[][] keywordGroups, string[] excluded)
    {
        SerializedProperty p = so.FindProperty(field);
        if (p == null || p.objectReferenceValue != null) return;

        foreach (string[] group in keywordGroups)
        {
            foreach (string guid in AssetDatabase.FindAssets("t:AudioClip"))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                string name = System.IO.Path.GetFileNameWithoutExtension(path).ToLowerInvariant();
                if (name.StartsWith("sfx_") || name.StartsWith("amb_")) continue;

                bool ok = true;
                foreach (string keyword in group)
                {
                    if (!name.Contains(keyword)) { ok = false; break; }
                }
                if (ok && excluded != null)
                {
                    foreach (string bad in excluded)
                    {
                        if (name.Contains(bad)) { ok = false; break; }
                    }
                }

                if (ok)
                {
                    p.objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
                    return;
                }
            }
        }
    }

    private static AudioClip FindClip(string clipName)
    {
        foreach (string guid in AssetDatabase.FindAssets(clipName + " t:AudioClip"))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (System.IO.Path.GetFileNameWithoutExtension(path) == clipName)
                return AssetDatabase.LoadAssetAtPath<AudioClip>(path);
        }
        return null;
    }
}
