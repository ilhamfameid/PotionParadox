using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Menu: Potion Paradox > Setup Levels
// Menyiapkan resep dan perbedaan antar level:
//  - mengisi pengaturan 3 level (pesanan, waktu, rewind, penalti) di GameManager,
//  - membuat stasiun Jamur (aktif mulai Level 2),
//  - membuat rintangan (aktif di Level 3),
//  - mengisi ikon bahan di stasiun dan ikon di atas kepala Player,
//  - melebarkan bar inventori agar muat dua baris (inventori dan pesanan).
// Jalankan setelah Setup Room. Aman dijalankan berulang kali.
public static class PotionParadoxSetupLevels
{
    // Pemetaan titik lantai pada gambar ruangan ke dunia Unity (sama dengan Setup Room).
    private const float ImgW = 804f;
    private const float ImgH = 553f;
    private const float RoomHeightUnits = 8.4f;
    private const float RoomCenterY = 0.7f;

    [MenuItem("Potion Paradox/Setup Levels")]
    public static void Setup()
    {
        GameManager gm = Object.FindObjectOfType<GameManager>();
        if (gm == null)
        {
            EditorUtility.DisplayDialog("GameManager tidak ditemukan", "Pastikan objek GameManager ada di scene.", "OK");
            return;
        }

        string[] names =
        {
            "shadow_blob", "glow_blob", "crate_bottles", "barrel", "pillar_stone",
            "icon_herb", "icon_crystal_red", "icon_mushroom_extract",
            "icon_potion_blue", "icon_potion_purple", "icon_reagent"
        };
        Sprite[] sprites = new Sprite[names.Length];
        string missing = "";
        for (int i = 0; i < names.Length; i++)
        {
            sprites[i] = FindSprite(names[i]);
            if (sprites[i] == null) missing += names[i] + "  ";
        }
        if (missing != "")
        {
            EditorUtility.DisplayDialog("Sprite tidak ditemukan",
                "File berikut tidak ada di project: " + missing + "\nPastikan folder Fx, Icons, dan Environment sudah diimpor.", "OK");
            return;
        }

        Sprite shadow = sprites[0];
        Sprite glow = sprites[1];
        Sprite crate = sprites[2];
        Sprite barrel = sprites[3];
        Sprite pillar = sprites[4];
        Sprite iconHerb = sprites[5];
        Sprite iconCrystal = sprites[6];
        Sprite iconMushroom = sprites[7];
        Sprite iconBlue = sprites[8];
        Sprite iconPurple = sprites[9];
        Sprite iconGreen = sprites[10];

        // 1. Stasiun Jamur (aktif mulai Level 2).
        GameObject mushroom = FindAnywhere("mushroom_station");
        if (mushroom == null)
        {
            mushroom = new GameObject("mushroom_station");
            Undo.RegisterCreatedObjectUndo(mushroom, "Setup Levels");

            SpriteRenderer sr = mushroom.AddComponent<SpriteRenderer>();
            sr.sprite = crate;
            sr.sortingOrder = 0;

            BoxCollider2D trigger = mushroom.AddComponent<BoxCollider2D>();
            trigger.isTrigger = true;
            trigger.size = new Vector2(2.8f, 2.8f);

            BoxCollider2D solid = mushroom.AddComponent<BoxCollider2D>();
            solid.isTrigger = false;
            solid.size = new Vector2(1.0f, 0.5f);
            solid.offset = new Vector2(0f, -0.4f);

            IngredientStation station = mushroom.AddComponent<IngredientStation>();
            SerializedObject stationSo = new SerializedObject(station);
            SerializedProperty typeProp = stationSo.FindProperty("ingredientType");
            if (typeProp != null) typeProp.enumValueIndex = (int)IngredientType.Mushroom;
            stationSo.ApplyModifiedProperties();

            AddFxChild(mushroom.transform, "Shadow", shadow, new Vector3(0f, -0.55f, 0f), new Vector3(0.6f, 0.6f, 1f), -5, Color.white);
            SpriteRenderer glowSr = AddFxChild(mushroom.transform, "Glow", glow, new Vector3(0f, 0.05f, 0f), new Vector3(1.3f, 1.3f, 1f), -4, new Color(0.35f, 0.9f, 0.7f, 0.35f));
            glowSr.gameObject.AddComponent<GlowPulse>();

            StationFx fx = Undo.AddComponent<StationFx>(mushroom);
            ConfigureFx(fx, glow, iconMushroom, new Vector2(0f, 0.95f),
                new Color(0.5f, 1f, 0.8f, 0.9f), new Vector2(0f, 0.2f), new Vector2(0.4f, 0.1f), 3f, 0.5f, 0.10f);
        }
        mushroom.transform.localScale = new Vector3(1.05f, 1.05f, 1f);
        PlaceFoot(mushroom, new Vector2(500f, 450f), crate.bounds.extents.y * 0.9f * 1.05f);

        // 2. Rintangan Level 3.
        GameObject pillarObj = CreateObstacle("L3_Pillar", pillar, shadow, new Vector2(320f, 340f));
        GameObject barrelObj = CreateObstacle("L3_Barrel", barrel, shadow, new Vector2(500f, 362f));

        // 3. Ikon bahan di stasiun yang sudah ada.
        SetStationIcon("herb_station", iconHerb);
        SetStationIcon("crystal_station", iconCrystal);

        // 4. Ikon bawaan di atas kepala Player.
        GameObject player = GameObject.Find("Player");
        if (player != null)
        {
            PlayerCarryIndicator carry = player.GetComponent<PlayerCarryIndicator>();
            if (carry == null) carry = Undo.AddComponent<PlayerCarryIndicator>(player);

            SerializedObject carrySo = new SerializedObject(carry);
            SetObject(carrySo, "herbSprite", iconHerb);
            SetObject(carrySo, "crystalSprite", iconCrystal);
            SetObject(carrySo, "mushroomSprite", iconMushroom);
            SetObject(carrySo, "bluePotionSprite", iconBlue);
            SetObject(carrySo, "purplePotionSprite", iconPurple);
            SetObject(carrySo, "greenPotionSprite", iconGreen);
            carrySo.ApplyModifiedProperties();
        }
        else
        {
            Debug.LogWarning("[Potion Paradox] Objek 'Player' tidak ditemukan, ikon di atas kepala dilewati.");
        }

        // 5. Pengaturan level di GameManager.
        SerializedObject gso = new SerializedObject(gm);
        SerializedProperty levels = gso.FindProperty("levels");
        if (levels == null)
        {
            Debug.LogError("[Potion Paradox] Field 'levels' tidak ditemukan. Pastikan GameManager.cs versi terbaru sudah ter-compile.");
            return;
        }
        levels.arraySize = 3;
        SetLevel(levels.GetArrayElementAtIndex(0), "Level 1 - Mudah", 90f, 2, 10f, 5f,
            new PotionType[] { PotionType.Blue, PotionType.Blue },
            new GameObject[0]);
        SetLevel(levels.GetArrayElementAtIndex(1), "Level 2 - Sedang", 80f, 1, 6f, 5f,
            new PotionType[] { PotionType.Purple, PotionType.Blue, PotionType.Purple },
            new GameObject[] { mushroom });
        SetLevel(levels.GetArrayElementAtIndex(2), "Level 3 - Sulit", 75f, 1, 4f, 8f,
            new PotionType[] { PotionType.Green, PotionType.Purple, PotionType.Blue, PotionType.Green },
            new GameObject[] { mushroom, pillarObj, barrelObj });
        gso.ApplyModifiedProperties();

        // 6. Bar inventori dibuat lebih lebar dan tinggi (dua baris teks).
        GameObject invBar = FindAnywhere("InventoryBar");
        if (invBar != null)
        {
            RectTransform barRt = invBar.GetComponent<RectTransform>();
            Undo.RecordObject(barRt, "Setup Levels");
            barRt.sizeDelta = new Vector2(1100f, 130f);
        }
        GameObject invText = FindAnywhere("InventoryText");
        if (invText != null)
        {
            RectTransform textRt = invText.GetComponent<RectTransform>();
            Undo.RecordObject(textRt, "Setup Levels");
            textRt.sizeDelta = new Vector2(1000f, 110f);
            TextMeshProUGUI tmp = invText.GetComponent<TextMeshProUGUI>();
            if (tmp != null)
            {
                Undo.RecordObject(tmp, "Setup Levels");
                tmp.fontSize = 28f;
                tmp.richText = true;
            }
        }

        EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        Debug.Log("[Potion Paradox] Setup Levels selesai. Stasiun Jamur dan rintangan hanya muncul di level yang memintanya saat Play. Simpan scene dengan Ctrl+S.");
    }

    // ---------- Helper ----------

    private static Vector3 ToWorld(Vector2 px)
    {
        float unit = RoomHeightUnits / ImgH;
        return new Vector3((px.x - ImgW * 0.5f) * unit, RoomCenterY - (px.y - ImgH * 0.5f) * unit, 0f);
    }

    private static void PlaceFoot(GameObject go, Vector2 footPx, float baseOffset)
    {
        Undo.RecordObject(go.transform, "Setup Levels");
        Vector3 foot = ToWorld(footPx);
        go.transform.position = new Vector3(foot.x, foot.y + baseOffset, 0f);
    }

    private static GameObject CreateObstacle(string objectName, Sprite sprite, Sprite shadow, Vector2 footPx)
    {
        const float scale = 0.7f;

        GameObject go = FindAnywhere(objectName);
        if (go == null)
        {
            go = new GameObject(objectName);
            Undo.RegisterCreatedObjectUndo(go, "Setup Levels");

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = 0;

            BoxCollider2D solid = go.AddComponent<BoxCollider2D>();
            solid.isTrigger = false;
            solid.size = new Vector2(0.9f, 0.45f);
            solid.offset = new Vector2(0f, -0.42f);

            AddFxChild(go.transform, "Shadow", shadow, new Vector3(0f, -0.5f, 0f), new Vector3(0.45f, 0.45f, 1f), -5, Color.white);
        }

        go.transform.localScale = new Vector3(scale, scale, 1f);
        PlaceFoot(go, footPx, sprite.bounds.extents.y * 0.9f * scale);
        return go;
    }

    private static SpriteRenderer AddFxChild(Transform parent, string childName, Sprite sprite, Vector3 localPos, Vector3 localScale, int order, Color color)
    {
        GameObject child = new GameObject(childName);
        Undo.RegisterCreatedObjectUndo(child, "Setup Levels");
        child.transform.SetParent(parent, false);
        child.transform.localPosition = localPos;
        child.transform.localScale = localScale;

        SpriteRenderer sr = child.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = order;
        sr.color = color;
        return sr;
    }

    private static void ConfigureFx(StationFx fx, Sprite particle, Sprite icon, Vector2 iconOffset,
        Color particleColor, Vector2 spawnCenter, Vector2 spawnArea, float perSecond, float rise, float size)
    {
        SerializedObject so = new SerializedObject(fx);
        SetObject(so, "particleSprite", particle);
        SetObject(so, "iconSprite", icon);
        SetVector2(so, "iconOffset", iconOffset);
        SetColor(so, "particleColor", particleColor);
        SetVector2(so, "spawnCenter", spawnCenter);
        SetVector2(so, "spawnArea", spawnArea);
        SetFloat(so, "particlesPerSecond", perSecond);
        SetFloat(so, "riseSpeed", rise);
        SetFloat(so, "particleSize", size);
        so.ApplyModifiedProperties();
    }

    private static void SetStationIcon(string objectName, Sprite icon)
    {
        GameObject go = GameObject.Find(objectName);
        if (go == null)
        {
            Debug.LogWarning("[Potion Paradox] Objek '" + objectName + "' tidak ditemukan, ikon dilewati.");
            return;
        }

        StationFx fx = go.GetComponent<StationFx>();
        if (fx == null)
        {
            Debug.LogWarning("[Potion Paradox] '" + objectName + "' belum punya StationFx. Jalankan Potion Paradox > Polish Scene dulu, lalu Setup Levels lagi.");
            return;
        }

        SerializedObject so = new SerializedObject(fx);
        SetObject(so, "iconSprite", icon);
        so.ApplyModifiedProperties();
    }

    private static void SetLevel(SerializedProperty element, string levelName, float loopDuration, int rewinds,
        float timeBonus, float wrongPenalty, PotionType[] orders, GameObject[] objects)
    {
        SetString(element, "levelName", levelName);
        SetRelFloat(element, "loopDuration", loopDuration);
        SetRelInt(element, "startingRewinds", rewinds);
        SetRelFloat(element, "timeBonusPerOrder", timeBonus);
        SetRelFloat(element, "wrongPenalty", wrongPenalty);

        SerializedProperty ordersProp = element.FindPropertyRelative("orders");
        if (ordersProp != null)
        {
            ordersProp.arraySize = orders.Length;
            for (int i = 0; i < orders.Length; i++)
                ordersProp.GetArrayElementAtIndex(i).enumValueIndex = (int)orders[i];
        }

        SerializedProperty objectsProp = element.FindPropertyRelative("objectsToShow");
        if (objectsProp != null)
        {
            objectsProp.arraySize = objects.Length;
            for (int i = 0; i < objects.Length; i++)
                objectsProp.GetArrayElementAtIndex(i).objectReferenceValue = objects[i];
        }
    }

    private static void SetString(SerializedProperty parent, string field, string value)
    {
        SerializedProperty p = parent.FindPropertyRelative(field);
        if (p != null) p.stringValue = value;
    }

    private static void SetRelFloat(SerializedProperty parent, string field, float value)
    {
        SerializedProperty p = parent.FindPropertyRelative(field);
        if (p != null) p.floatValue = value;
    }

    private static void SetRelInt(SerializedProperty parent, string field, int value)
    {
        SerializedProperty p = parent.FindPropertyRelative(field);
        if (p != null) p.intValue = value;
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

    // Mencari objek di scene, termasuk yang nonaktif.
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
