using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Menu: Potion Paradox > Build UI
// Membangun Canvas (menu, gameplay, hasil), tombol, dan teks, lalu menyambungkannya ke GameManager.
// Taruh file ini di folder Assets/Editor.
public static class PotionParadoxUIBuilder
{
    private const string UiDir = "Assets/Sprites/UI/";
    private static readonly Color Cream = new Color(0.98f, 0.92f, 0.78f, 1f);
    private static readonly Color Gold = new Color(1f, 0.82f, 0.30f, 1f);

    [MenuItem("Potion Paradox/Build UI")]
    public static void Build()
    {
        if (TMP_Settings.instance == null || TMP_Settings.defaultFontAsset == null)
        {
            EditorUtility.DisplayDialog("TextMeshPro belum siap",
                "Import dulu lewat: Window > TextMeshPro > Import TMP Essential Resources. Lalu jalankan menu ini lagi.", "OK");
            return;
        }

        GameManager gm = Object.FindObjectOfType<GameManager>();
        if (gm == null)
        {
            EditorUtility.DisplayDialog("GameManager tidak ditemukan",
                "Buat dulu objek GameManager di scene (Create Empty, lalu Add Component GameManager).", "OK");
            return;
        }
        PlayerInventory inventory = Object.FindObjectOfType<PlayerInventory>();

        Sprite panelSprite = LoadSprite("ui_panel", new Vector4(190, 190, 190, 190));
        Sprite buttonSprite = LoadSprite("ui_button", new Vector4(55, 55, 55, 55));
        Sprite barSprite = LoadSprite("ui_bar_empty", new Vector4(90, 40, 90, 40));
        Sprite rewindSprite = LoadSprite("ui_button_rewind", Vector4.zero);
        Sprite hourglassSprite = LoadSprite("ui_timer_hourglass", Vector4.zero);

        if (panelSprite == null || buttonSprite == null || barSprite == null || rewindSprite == null || hourglassSprite == null)
        {
            EditorUtility.DisplayDialog("Sprite UI tidak lengkap",
                "Pastikan folder Assets/Sprites/UI berisi: ui_panel, ui_button, ui_bar_empty, ui_button_rewind, ui_timer_hourglass.", "OK");
            return;
        }

        GameObject old = GameObject.Find("Canvas_PotionParadox");
        if (old != null) Undo.DestroyObjectImmediate(old);

        if (Object.FindObjectOfType<EventSystem>() == null)
        {
            GameObject es = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            Undo.RegisterCreatedObjectUndo(es, "Build UI");
        }

        GameObject canvasGO = new GameObject("Canvas_PotionParadox", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasGO.layer = LayerMask.NameToLayer("UI");
        Undo.RegisterCreatedObjectUndo(canvasGO, "Build UI");
        Canvas canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasGO.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;
        RectTransform canvasRt = canvasGO.GetComponent<RectTransform>();

        Vector2 center = new Vector2(0.5f, 0.5f);
        Vector2 topCenter = new Vector2(0.5f, 1f);
        Vector2 bottomCenter = new Vector2(0.5f, 0f);
        Vector2 bottomRight = new Vector2(1f, 0f);

        // ---------------- MAIN MENU ----------------
        RectTransform menu = NewRect("MainMenuPanel", canvasRt);
        Stretch(menu);
        RectTransform dim = NewRect("Dim", menu);
        Stretch(dim);
        dim.gameObject.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.65f);

        RectTransform menuPanel = NewRect("Panel", menu);
        Place(menuPanel, center, new Vector2(1000f, 900f), Vector2.zero);
        AddImage(menuPanel.gameObject, panelSprite, true, 3.5f);

        TextMeshProUGUI title = NewText("Title", menuPanel, "POTION PARADOX", 84f, Gold);
        Place(title.rectTransform, topCenter, new Vector2(900f, 110f), new Vector2(0f, -80f));

        TextMeshProUGUI desc = NewText("Deskripsi", menuPanel,
            "Ambil Herb dan Crystal, racik di Cauldron, lalu kirim semua pesanan sebelum waktu habis!", 36f, Cream);
        Place(desc.rectTransform, topCenter, new Vector2(850f, 150f), new Vector2(0f, -205f));

        TextMeshProUGUI controls = NewText("Kontrol", menuPanel,
            "WASD / Panah: bergerak   |   E: interaksi   |   R: rewind (ulangi waktu)", 30f, Cream);
        Place(controls.rectTransform, topCenter, new Vector2(850f, 110f), new Vector2(0f, -350f));

        // Pilih level langsung (berguna untuk demo): index 0, 1, 2.
        for (int i = 0; i < 3; i++)
        {
            Button lv = NewButton("Btn_Level" + (i + 1), menuPanel, buttonSprite, true, 2.5f, "LEVEL " + (i + 1), 38f,
                bottomCenter, new Vector2(-290f + 290f * i, 330f), new Vector2(260f, 90f), null);
            UnityEventTools.AddIntPersistentListener(lv.onClick, new UnityAction<int>(gm.StartLevel), i);
        }

        Button start = NewButton("Btn_Start", menuPanel, buttonSprite, true, 2.5f, "MULAI", 52f,
            bottomCenter, new Vector2(0f, 190f), new Vector2(440f, 110f), null);
        UnityEventTools.AddIntPersistentListener(start.onClick, new UnityAction<int>(gm.StartLevel), 0);

        NewButton("Btn_Quit", menuPanel, buttonSprite, true, 2.5f, "KELUAR", 44f,
            bottomCenter, new Vector2(0f, 50f), new Vector2(440f, 100f), new UnityAction(gm.QuitGame));

        // ---------------- GAMEPLAY ----------------
        RectTransform gameplay = NewRect("GameplayPanel", canvasRt);
        Stretch(gameplay);

        RectTransform topBar = NewRect("TopBar", gameplay);
        Place(topBar, topCenter, new Vector2(1300f, 130f), new Vector2(0f, -20f));
        AddImage(topBar.gameObject, barSprite, true, 2.5f);

        RectTransform hourglass = NewRect("IkonTimer", topBar);
        Place(hourglass, new Vector2(0f, 0.5f), new Vector2(60f, 80f), new Vector2(60f, 0f));
        AddImage(hourglass.gameObject, hourglassSprite, false, 1f);

        TextMeshProUGUI timerText = NewText("TimerText", topBar, "Waktu: 60 s", 40f, Gold);
        PlaceCentered(timerText.rectTransform, new Vector2(0f, 0.5f), new Vector2(320f, 100f), new Vector2(330f, 0f));

        TextMeshProUGUI ordersText = NewText("OrdersText", topBar, "Pesanan: 0/3   |   Rewind: 1", 36f, Cream);
        PlaceCentered(ordersText.rectTransform, new Vector2(0f, 0.5f), new Vector2(640f, 100f), new Vector2(880f, 0f));

        RectTransform levelBar = NewRect("LevelBar", gameplay);
        Place(levelBar, new Vector2(0f, 1f), new Vector2(420f, 100f), new Vector2(40f, -20f));
        AddImage(levelBar.gameObject, barSprite, true, 2.5f);
        TextMeshProUGUI levelText = NewText("LevelText", levelBar, "Level 1", 32f, Gold);
        Place(levelText.rectTransform, center, new Vector2(340f, 70f), Vector2.zero);

        RectTransform invBar = NewRect("InventoryBar", gameplay);
        Place(invBar, topCenter, new Vector2(1100f, 130f), new Vector2(0f, -160f));
        AddImage(invBar.gameObject, barSprite, true, 2.5f);
        TextMeshProUGUI inventoryText = NewText("InventoryText", invBar, "Herb: -   Crystal: -   Potion: -", 28f, Cream);
        inventoryText.richText = true;
        Place(inventoryText.rectTransform, center, new Vector2(1000f, 110f), Vector2.zero);

        RectTransform statusBar = NewRect("StatusBar", gameplay);
        Place(statusBar, bottomCenter, new Vector2(1400f, 120f), new Vector2(0f, 30f));
        AddImage(statusBar.gameObject, barSprite, true, 2.5f);
        TextMeshProUGUI statusText = NewText("StatusText", statusBar, "Status", 32f, Cream);
        Place(statusText.rectTransform, center, new Vector2(1250f, 90f), Vector2.zero);

        NewButton("Btn_Rewind", gameplay, rewindSprite, false, 1f, "", 0f,
            bottomRight, new Vector2(-60f, 190f), new Vector2(170f, 170f), new UnityAction(gm.Rewind));
        TextMeshProUGUI rewindLabel = NewText("RewindLabel", gameplay, "REWIND (R)", 26f, Cream);
        Place(rewindLabel.rectTransform, bottomRight, new Vector2(230f, 40f), new Vector2(-30f, 150f));

        // ---------------- HASIL ----------------
        RectTransform result = NewRect("ResultPanel", canvasRt);
        Stretch(result);
        RectTransform resultDim = NewRect("Dim", result);
        Stretch(resultDim);
        resultDim.gameObject.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.65f);

        RectTransform resultBox = NewRect("Panel", result);
        Place(resultBox, center, new Vector2(1200f, 600f), Vector2.zero);
        AddImage(resultBox.gameObject, panelSprite, true, 3.5f);

        TextMeshProUGUI resultText = NewText("ResultText", resultBox, "HASIL", 56f, Gold);
        Place(resultText.rectTransform, topCenter, new Vector2(1000f, 280f), new Vector2(0f, -100f));

        NewButton("Btn_Retry", resultBox, buttonSprite, true, 2.5f, "ULANGI", 40f,
            bottomCenter, new Vector2(-380f, 70f), new Vector2(340f, 110f), new UnityAction(gm.RestartGame));
        Button nextBtn = NewButton("Btn_NextLevel", resultBox, buttonSprite, true, 2.5f, "LEVEL BERIKUTNYA", 28f,
            bottomCenter, new Vector2(0f, 70f), new Vector2(380f, 110f), new UnityAction(gm.NextLevel));
        NewButton("Btn_Menu", resultBox, buttonSprite, true, 2.5f, "MENU", 40f,
            bottomCenter, new Vector2(380f, 70f), new Vector2(340f, 110f), new UnityAction(gm.ReturnToMenu));

        // ---------------- SAMBUNGKAN KE GAMEMANAGER ----------------
        SerializedObject so = new SerializedObject(gm);
        SetRef(so, "mainMenuPanel", menu.gameObject);
        SetRef(so, "gameplayPanel", gameplay.gameObject);
        SetRef(so, "resultPanel", result.gameObject);
        SetRef(so, "timerText", timerText);
        SetRef(so, "ordersText", ordersText);
        SetRef(so, "inventoryText", inventoryText);
        SetRef(so, "statusText", statusText);
        SetRef(so, "resultText", resultText);
        SetRef(so, "levelText", levelText);
        SetRef(so, "nextLevelButton", nextBtn.gameObject);
        if (inventory != null) SetRef(so, "playerInventory", inventory);
        so.ApplyModifiedProperties();

        gameplay.gameObject.SetActive(false);
        result.gameObject.SetActive(false);

        EditorSceneManager.MarkSceneDirty(gm.gameObject.scene);
        Selection.activeGameObject = canvasGO;

        Debug.Log("[Potion Paradox] UI selesai dibuat dan disambungkan ke GameManager. Simpan scene dengan Ctrl+S."
                  + (inventory == null ? " PERINGATAN: PlayerInventory tidak ditemukan, isi slot Player Inventory di GameManager secara manual." : ""));
    }

    // ---------- Helper ----------

    private static Sprite LoadSprite(string spriteName, Vector4 border)
    {
        string path = UiDir + spriteName + ".png";
        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer != null && border != Vector4.zero && importer.spriteBorder == Vector4.zero)
        {
            TextureImporterSettings settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            importer.SetTextureSettings(settings);
            importer.spriteBorder = border; // (kiri, bawah, kanan, atas) untuk 9-slice
            importer.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    private static RectTransform NewRect(string objectName, Transform parent)
    {
        GameObject go = new GameObject(objectName, typeof(RectTransform));
        go.layer = LayerMask.NameToLayer("UI");
        go.transform.SetParent(parent, false);
        return go.GetComponent<RectTransform>();
    }

    private static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    private static void Place(RectTransform rt, Vector2 anchor, Vector2 size, Vector2 position)
    {
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.pivot = anchor;
        rt.sizeDelta = size;
        rt.anchoredPosition = position;
    }

    // Anchor di tepi kiri, tetapi pusat kotak teks tepat di posisi yang diberikan.
    private static void PlaceCentered(RectTransform rt, Vector2 anchor, Vector2 size, Vector2 position)
    {
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = size;
        rt.anchoredPosition = position;
    }

    private static Image AddImage(GameObject go, Sprite sprite, bool sliced, float borderScale)
    {
        Image img = go.AddComponent<Image>();
        img.sprite = sprite;
        img.type = sliced ? Image.Type.Sliced : Image.Type.Simple;
        img.preserveAspect = !sliced;
        if (sliced) img.pixelsPerUnitMultiplier = borderScale; // makin besar, tepi 9-slice makin tipis
        return img;
    }

    private static TextMeshProUGUI NewText(string objectName, Transform parent, string text, float size, Color color)
    {
        RectTransform rt = NewRect(objectName, parent);
        TextMeshProUGUI t = rt.gameObject.AddComponent<TextMeshProUGUI>();
        t.text = text;
        t.fontSize = size;
        t.color = color;
        t.fontStyle = FontStyles.Bold;
        t.alignment = TextAlignmentOptions.Center;
        t.enableWordWrapping = true;
        t.raycastTarget = false;
        return t;
    }

    private static Button NewButton(string objectName, Transform parent, Sprite sprite, bool sliced, float borderScale,
        string label, float labelSize, Vector2 anchor, Vector2 position, Vector2 size, UnityAction onClick)
    {
        RectTransform rt = NewRect(objectName, parent);
        Place(rt, anchor, size, position);
        Image img = AddImage(rt.gameObject, sprite, sliced, borderScale);
        Button btn = rt.gameObject.AddComponent<Button>();
        btn.targetGraphic = img;
        rt.gameObject.AddComponent<ButtonClickSfx>();

        ColorBlock colors = btn.colors;
        colors.highlightedColor = new Color(1f, 0.95f, 0.80f, 1f);
        colors.pressedColor = new Color(0.78f, 0.68f, 0.50f, 1f);
        btn.colors = colors;

        if (!string.IsNullOrEmpty(label))
        {
            TextMeshProUGUI t = NewText("Label", rt, label, labelSize, Cream);
            Stretch(t.rectTransform);
        }

        if (onClick != null) UnityEventTools.AddPersistentListener(btn.onClick, onClick);
        return btn;
    }

    private static void SetRef(SerializedObject so, string field, Object value)
    {
        SerializedProperty p = so.FindProperty(field);
        if (p == null)
        {
            Debug.LogError("[Potion Paradox] Field '" + field + "' tidak ditemukan di GameManager. Pastikan GameManager.cs versi terbaru.");
            return;
        }
        p.objectReferenceValue = value;
    }
}
