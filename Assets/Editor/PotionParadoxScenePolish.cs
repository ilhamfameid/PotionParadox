using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

// Menu: Potion Paradox > Polish Scene
// Menambah kedalaman visual dan fisika: lantai digelapkan, bayangan, cahaya, efek hidup (StationFx),
// collider padat kecil di stasiun,
// vignette di layar, dan urutan gambar berdasarkan posisi Y (karakter bisa lewat di belakang stasiun).
// Bisa dijalankan berulang kali dengan aman.
public static class PotionParadoxScenePolish
{
    [MenuItem("Potion Paradox/Polish Scene")]
    public static void Polish()
    {
        Sprite shadow = FindSprite("shadow_blob");
        Sprite glow = FindSprite("glow_blob");
        Sprite vignette = FindSprite("vignette");
        if (shadow == null || glow == null || vignette == null)
        {
            EditorUtility.DisplayDialog("Sprite efek tidak lengkap",
                "Pastikan folder Fx (glow_blob dan vignette) sudah dimasukkan ke Assets/Sprites, dan shadow_blob sudah ada di project.", "OK");
            return;
        }

        // 1. Lantai digelapkan sedikit dan didinginkan agar benda di atasnya menonjol.
        GameObject floor = GameObject.Find("floor_stone_1024");
        if (floor != null)
        {
            SpriteRenderer floorSr = floor.GetComponent<SpriteRenderer>();
            if (floorSr != null)
            {
                Undo.RecordObject(floorSr, "Polish Scene");
                // Lantai lama berfungsi sebagai latar gelap di belakang ruangan.
                floorSr.color = new Color(0.17f, 0.19f, 0.27f, 1f);
                floorSr.sortingOrder = -30;
            }
        }
        else
        {
            Debug.LogWarning("[Potion Paradox] Objek 'floor_stone_1024' tidak ditemukan, lantai dilewati.");
        }

        // 2. Bayangan di bawah stasiun dan cahaya berwarna di sekitarnya.
        //                          objek               warna cahaya                          warna partikel                         pusat partikel          area partikel           per detik  naik   ukuran
        ApplyStationFx("herb_station", shadow, glow, new Color(0.35f, 1f, 0.45f, 0.35f), new Color(0.55f, 1f, 0.55f, 0.9f), new Vector2(0.05f, 0.15f), new Vector2(0.50f, 0.10f), 4f, 0.55f, 0.11f);
        ApplyStationFx("crystal_station", shadow, glow, new Color(1f, 0.30f, 0.30f, 0.35f), new Color(1f, 0.45f, 0.45f, 0.9f), new Vector2(0.05f, 0.20f), new Vector2(0.50f, 0.12f), 3f, 0.35f, 0.10f);
        ApplyStationFx("Cauldron", shadow, glow, new Color(0.30f, 0.75f, 1f, 0.45f), new Color(0.55f, 0.88f, 1f, 0.9f), new Vector2(0f, 0.28f), new Vector2(0.45f, 0.06f), 5f, 0.60f, 0.10f);
        ApplyStationFx("delivery_station", shadow, glow, new Color(1f, 0.85f, 0.45f, 0.20f), new Color(1f, 0.90f, 0.50f, 0.85f), new Vector2(-0.30f, 0.35f), new Vector2(0.10f, 0.10f), 1.2f, 0.30f, 0.09f);

        // 2b. Collider padat (bukan trigger) kecil di dasar stasiun supaya karakter tidak tembus.
        //     Ukurannya sengaja kecil agar stasiun tetap mudah dijangkau.
        AddSolid("herb_station", new Vector2(1.1f, 0.5f), new Vector2(0f, -0.55f));
        AddSolid("crystal_station", new Vector2(1.1f, 0.5f), new Vector2(0f, -0.55f));
        AddSolid("Cauldron", new Vector2(1.2f, 0.6f), new Vector2(0f, -0.45f));
        AddSolid("delivery_station", new Vector2(1.4f, 0.6f), new Vector2(0f, -0.40f));
        RemoveRoomBounds();

        // 3. Urutan gambar berdasarkan Y: yang lebih bawah di layar digambar di depan.
        Camera cam = Camera.main;
        if (cam != null)
        {
            Undo.RecordObject(cam, "Polish Scene");
            cam.transparencySortMode = TransparencySortMode.CustomAxis;
            cam.transparencySortAxis = new Vector3(0f, 1f, 0f);
        }

        GameObject player = GameObject.Find("Player");
        if (player != null)
        {
            Transform visual = player.transform.Find("Visual");
            if (visual != null)
            {
                SpriteRenderer vsr = visual.GetComponent<SpriteRenderer>();
                if (vsr != null)
                {
                    Undo.RecordObject(vsr, "Polish Scene");
                    vsr.sortingOrder = 0;
                }
            }
            Transform pShadow = player.transform.Find("Shadow");
            if (pShadow != null)
            {
                SpriteRenderer ssr = pShadow.GetComponent<SpriteRenderer>();
                if (ssr != null)
                {
                    Undo.RecordObject(ssr, "Polish Scene");
                    ssr.sortingOrder = -5;
                }
            }
        }

        // 4. Vignette di Canvas (di belakang semua elemen UI).
        GameObject canvas = GameObject.Find("Canvas_PotionParadox");
        if (canvas != null)
        {
            Transform v = canvas.transform.Find("Vignette");
            GameObject vgo;
            if (v == null)
            {
                vgo = new GameObject("Vignette", typeof(RectTransform));
                Undo.RegisterCreatedObjectUndo(vgo, "Polish Scene");
                vgo.layer = LayerMask.NameToLayer("UI");
                vgo.transform.SetParent(canvas.transform, false);
            }
            else
            {
                vgo = v.gameObject;
            }

            RectTransform rt = vgo.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            Image img = vgo.GetComponent<Image>();
            if (img == null) img = vgo.AddComponent<Image>();
            img.sprite = vignette;
            img.type = Image.Type.Simple;
            img.raycastTarget = false;
            vgo.transform.SetAsFirstSibling();
        }
        else
        {
            Debug.LogWarning("[Potion Paradox] Canvas_PotionParadox tidak ditemukan. Jalankan Build UI dulu agar vignette terpasang.");
        }

        EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        Debug.Log("[Potion Paradox] Polish Scene selesai. Simpan scene dengan Ctrl+S.");
    }

    private static void ApplyStationFx(string objectName, Sprite shadow, Sprite glow, Color glowColor,
        Color particleColor, Vector2 spawnCenter, Vector2 spawnArea, float perSecond, float rise, float size)
    {
        GameObject go = GameObject.Find(objectName);
        if (go == null)
        {
            Debug.LogWarning("[Potion Paradox] Objek '" + objectName + "' tidak ditemukan, dilewati.");
            return;
        }

        SpriteRenderer main = go.GetComponent<SpriteRenderer>();
        if (main != null)
        {
            Undo.RecordObject(main, "Polish Scene");
            main.sortingOrder = 0;
        }

        SpriteRenderer shadowSr = GetOrCreateChild(go.transform, "Shadow", shadow);
        shadowSr.sortingOrder = -5;
        shadowSr.transform.localPosition = new Vector3(0f, -0.78f, 0f);
        shadowSr.transform.localScale = new Vector3(0.75f, 0.75f, 1f);

        SpriteRenderer glowSr = GetOrCreateChild(go.transform, "Glow", glow);
        glowSr.sortingOrder = -4;
        glowSr.color = glowColor;
        glowSr.transform.localPosition = new Vector3(0f, 0.05f, 0f);
        glowSr.transform.localScale = new Vector3(1.6f, 1.6f, 1f);
        if (glowSr.GetComponent<GlowPulse>() == null) glowSr.gameObject.AddComponent<GlowPulse>();

        // Efek hidup: napas, partikel kecil, pop saat dipakai, dan petunjuk E.
        StationFx fx = go.GetComponent<StationFx>();
        if (fx == null) fx = Undo.AddComponent<StationFx>(go);
        SerializedObject so = new SerializedObject(fx);
        SetObject(so, "particleSprite", glow);
        SetColor(so, "particleColor", particleColor);
        SetVector2(so, "spawnCenter", spawnCenter);
        SetVector2(so, "spawnArea", spawnArea);
        SetFloat(so, "particlesPerSecond", perSecond);
        SetFloat(so, "riseSpeed", rise);
        SetFloat(so, "particleSize", size);
        so.ApplyModifiedProperties();
    }

    private static void SetObject(SerializedObject so, string field, Object value)
    {
        SerializedProperty p = so.FindProperty(field);
        if (p != null) p.objectReferenceValue = value;
    }

    private static void SetColor(SerializedObject so, string field, Color value)
    {
        SerializedProperty p = so.FindProperty(field);
        if (p != null) p.colorValue = value;
    }

    private static void SetVector2(SerializedObject so, string field, Vector2 value)
    {
        SerializedProperty p = so.FindProperty(field);
        if (p != null) p.vector2Value = value;
    }

    private static void SetFloat(SerializedObject so, string field, float value)
    {
        SerializedProperty p = so.FindProperty(field);
        if (p != null) p.floatValue = value;
    }

    // Menambah satu BoxCollider2D padat di dasar stasiun (hanya jika belum ada),
    // dan memastikan area trigger interaksi cukup lebar supaya tombol E tetap terdeteksi.
    private static void AddSolid(string objectName, Vector2 size, Vector2 offset)
    {
        GameObject go = GameObject.Find(objectName);
        if (go == null) return;

        BoxCollider2D solid = null;
        foreach (BoxCollider2D c in go.GetComponents<BoxCollider2D>())
        {
            if (c.isTrigger)
            {
                Undo.RecordObject(c, "Polish Scene");
                c.size = Vector2.Max(c.size, new Vector2(2.8f, 2.8f));
            }
            else
            {
                solid = c;
            }
        }

        if (solid == null) solid = Undo.AddComponent<BoxCollider2D>(go);
        Undo.RecordObject(solid, "Polish Scene");
        solid.isTrigger = false;
        solid.size = size;
        solid.offset = offset;
    }

    // Versi sebelumnya membuat objek RoomBounds yang bisa menghalangi karakter. Dihapus jika masih ada.
    private static void RemoveRoomBounds()
    {
        GameObject bounds = GameObject.Find("RoomBounds");
        if (bounds == null) return;

        Undo.DestroyObjectImmediate(bounds);
        Debug.Log("[Potion Paradox] Objek RoomBounds lama dihapus karena menghalangi karakter.");
    }

    private static SpriteRenderer GetOrCreateChild(Transform parent, string childName, Sprite sprite)
    {
        Transform t = parent.Find(childName);
        GameObject go;
        if (t == null)
        {
            go = new GameObject(childName);
            Undo.RegisterCreatedObjectUndo(go, "Polish Scene");
            go.transform.SetParent(parent, false);
        }
        else
        {
            go = t.gameObject;
        }

        SpriteRenderer sr = go.GetComponent<SpriteRenderer>();
        if (sr == null) sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        return sr;
    }

    private static Sprite FindSprite(string spriteName)
    {
        string[] guids = AssetDatabase.FindAssets(spriteName + " t:Texture2D");
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (System.IO.Path.GetFileNameWithoutExtension(path) != spriteName) continue;

            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer != null && importer.textureType != TextureImporterType.Sprite)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }
        return null;
    }
}
