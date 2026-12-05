using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Menu: Potion Paradox > Add Ambience
// Membuat ruangan terasa hidup dan menyatu:
//  - latar gradasi gelap menggantikan lantai batu datar di luar ruangan,
//  - bayangan lembut di bawah ruangan (ruangan "melayang" seperti diorama),
//  - cahaya berkedip di rak botol, tong, dan lentera,
//  - cahaya hangat di lantai dan genangan cahaya biru di bawah Cauldron,
//  - butiran debu bercahaya yang melayang.
// Jalankan setelah Setup Room. Aman dijalankan berulang kali.
public static class PotionParadoxAmbience
{
    private const float ImgW = 804f;
    private const float ImgH = 553f;
    private const float RoomHeightUnits = 8.4f;
    private const float RoomCenterY = 0.7f;
    private const float ShadowPad = 90f; // sama dengan padding saat gambar room_shadow dibuat

    [MenuItem("Potion Paradox/Add Ambience")]
    public static void Build()
    {
        Sprite backdrop = FindSprite("backdrop_void");
        Sprite shadow = FindSprite("room_shadow");
        Sprite glow = FindSprite("glow_blob");
        if (backdrop == null || shadow == null || glow == null)
        {
            EditorUtility.DisplayDialog("Sprite tidak ditemukan",
                "Pastikan folder Ambience (backdrop_void, room_shadow) sudah ada di Assets/Sprites, begitu juga glow_blob dari folder Fx.", "OK");
            return;
        }

        float unit = RoomHeightUnits / ImgH;

        // 1. Latar gradasi menggantikan lantai batu datar.
        GameObject oldFloor = FindRoot("Floor");
        if (oldFloor != null) oldFloor.SetActive(false);

        GameObject back = GetOrCreate("Backdrop");
        SpriteRenderer backSr = GetSr(back);
        backSr.sprite = backdrop;
        backSr.sortingOrder = -40;
        back.transform.position = new Vector3(0f, 0.4f, 0f);
        back.transform.localScale = new Vector3(2.4f, 2.4f, 1f);

        // 2. Bayangan di bawah ruangan.
        GameObject sh = GetOrCreate("RoomShadow");
        SpriteRenderer shSr = GetSr(sh);
        shSr.sprite = shadow;
        shSr.sortingOrder = -25;
        float shadowHeightUnits = (ImgH + 2f * ShadowPad) * unit;
        float shScale = shadowHeightUnits / shadow.bounds.size.y;
        sh.transform.position = new Vector3(0f, RoomCenterY - 0.22f, 0f);
        sh.transform.localScale = new Vector3(shScale, shScale, 1f);

        // 3. Cahaya berkedip di dalam ruangan.
        GameObject root = GetOrCreate("Ambience");
        root.transform.position = Vector3.zero;

        //            nama              titik pada gambar         warna                                  ukuran  kedip   variasi
        AddGlow(root.transform, "Glow_ShelfL1", glow, ToWorld(new Vector2(105f, 185f), unit), new Color(0.75f, 0.45f, 1.00f, 0.40f), 0.55f, 1.3f, 0.35f);
        AddGlow(root.transform, "Glow_ShelfL2", glow, ToWorld(new Vector2(150f, 165f), unit), new Color(0.40f, 0.90f, 1.00f, 0.35f), 0.50f, 1.6f, 0.30f);
        AddGlow(root.transform, "Glow_ShelfL3", glow, ToWorld(new Vector2(205f, 138f), unit), new Color(0.80f, 0.50f, 1.00f, 0.35f), 0.55f, 1.2f, 0.35f);
        AddGlow(root.transform, "Glow_ShelfL4", glow, ToWorld(new Vector2(258f, 112f), unit), new Color(0.50f, 0.80f, 1.00f, 0.35f), 0.50f, 1.5f, 0.30f);
        AddGlow(root.transform, "Glow_Barrel", glow, ToWorld(new Vector2(353f, 153f), unit), new Color(0.40f, 0.90f, 1.00f, 0.35f), 0.50f, 1.8f, 0.30f);
        AddGlow(root.transform, "Glow_ShelfR", glow, ToWorld(new Vector2(437f, 117f), unit), new Color(0.40f, 0.85f, 1.00f, 0.30f), 0.50f, 1.4f, 0.30f);
        AddGlow(root.transform, "Glow_Lantern", glow, ToWorld(new Vector2(540f, 122f), unit), new Color(0.70f, 0.45f, 1.00f, 0.55f), 0.90f, 2.6f, 0.45f);
        AddGlow(root.transform, "Glow_ShelfR2", glow, ToWorld(new Vector2(738f, 225f), unit), new Color(0.40f, 1.00f, 0.80f, 0.30f), 0.50f, 1.3f, 0.30f);

        // Cahaya hangat besar di tengah lantai.
        Transform floorLight = AddGlow(root.transform, "FloorLight", glow, ToWorld(new Vector2(403f, 385f), unit),
            new Color(1.00f, 0.75f, 0.45f, 0.16f), 3.0f, 0.5f, 0.15f);
        floorLight.localScale = new Vector3(7.5f, 3.6f, 1f);
        floorLight.GetComponent<SpriteRenderer>().sortingOrder = -16;

        // 4. Genangan cahaya biru di lantai di bawah Cauldron.
        GameObject cauldron = GameObject.Find("Cauldron");
        if (cauldron != null)
        {
            Transform pool = cauldron.transform.Find("FloorPool");
            if (pool == null)
            {
                GameObject p = new GameObject("FloorPool");
                Undo.RegisterCreatedObjectUndo(p, "Add Ambience");
                p.transform.SetParent(cauldron.transform, false);
                pool = p.transform;
            }
            pool.localPosition = new Vector3(0f, -0.75f, 0f);
            pool.localScale = new Vector3(3.0f, 1.3f, 1f);

            SpriteRenderer psr = GetSr(pool.gameObject);
            psr.sprite = glow;
            psr.color = new Color(0.30f, 0.75f, 1.00f, 0.30f);
            psr.sortingOrder = -6;

            FlickerGlow fg = pool.GetComponent<FlickerGlow>();
            if (fg == null) fg = Undo.AddComponent<FlickerGlow>(pool.gameObject);
            ConfigureFlicker(fg, 1.8f, 0.30f, 0.06f);
        }
        else
        {
            Debug.LogWarning("[Potion Paradox] Objek 'Cauldron' tidak ditemukan, genangan cahaya dilewati.");
        }

        // 5. Butiran debu bercahaya.
        GameObject motesGo = GetOrCreate("AmbientMotes");
        AmbientMotes motes = motesGo.GetComponent<AmbientMotes>();
        if (motes == null) motes = Undo.AddComponent<AmbientMotes>(motesGo);
        SerializedObject so = new SerializedObject(motes);
        SerializedProperty sp = so.FindProperty("sprite");
        if (sp != null) sp.objectReferenceValue = glow;
        so.ApplyModifiedProperties();

        EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        Debug.Log("[Potion Paradox] Add Ambience selesai. Simpan scene dengan Ctrl+S. Jangan jalankan Setup Room lagi sesudahnya (akan menghidupkan lagi lantai batu lama), atau jalankan Add Ambience sekali lagi.");
    }

    // ---------- Helper ----------

    private static Vector3 ToWorld(Vector2 px, float unit)
    {
        return new Vector3((px.x - ImgW * 0.5f) * unit, RoomCenterY - (px.y - ImgH * 0.5f) * unit, 0f);
    }

    private static GameObject GetOrCreate(string objectName)
    {
        GameObject go = FindAnywhere(objectName);
        if (go == null)
        {
            go = new GameObject(objectName);
            Undo.RegisterCreatedObjectUndo(go, "Add Ambience");
        }
        return go;
    }

    private static SpriteRenderer GetSr(GameObject go)
    {
        SpriteRenderer sr = go.GetComponent<SpriteRenderer>();
        if (sr == null) sr = go.AddComponent<SpriteRenderer>();
        return sr;
    }

    private static Transform AddGlow(Transform parent, string childName, Sprite glow, Vector3 worldPos, Color color, float scale, float speed, float variation)
    {
        Transform t = parent.Find(childName);
        if (t == null)
        {
            GameObject go = new GameObject(childName);
            Undo.RegisterCreatedObjectUndo(go, "Add Ambience");
            go.transform.SetParent(parent, false);
            t = go.transform;
        }

        t.position = worldPos;
        t.localScale = new Vector3(scale, scale, 1f);

        SpriteRenderer sr = GetSr(t.gameObject);
        sr.sprite = glow;
        sr.color = color;
        sr.sortingOrder = -15;

        FlickerGlow fg = t.GetComponent<FlickerGlow>();
        if (fg == null) fg = Undo.AddComponent<FlickerGlow>(t.gameObject);
        ConfigureFlicker(fg, speed, variation, 0.06f);
        return t;
    }

    private static void ConfigureFlicker(FlickerGlow fg, float speed, float alphaVariation, float scaleVariation)
    {
        SerializedObject so = new SerializedObject(fg);
        SerializedProperty a = so.FindProperty("speed");
        SerializedProperty b = so.FindProperty("alphaVariation");
        SerializedProperty c = so.FindProperty("scaleVariation");
        if (a != null) a.floatValue = speed;
        if (b != null) b.floatValue = alphaVariation;
        if (c != null) c.floatValue = scaleVariation;
        so.ApplyModifiedProperties();
    }

    // GameObject.Find tidak menemukan objek nonaktif, jadi cari lewat objek akar scene.
    private static GameObject FindRoot(string objectName)
    {
        foreach (GameObject root in UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects())
        {
            if (root.name == objectName) return root;
        }
        return null;
    }

    private static GameObject FindAnywhere(string objectName)
    {
        foreach (Transform t in Resources.FindObjectsOfTypeAll<Transform>())
        {
            if (t.name == objectName && t.gameObject.scene.IsValid() && t.gameObject.hideFlags == HideFlags.None)
                return t.gameObject;
        }
        return null;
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
