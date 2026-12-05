using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Menu: Potion Paradox > Build Main Menu Scene
// Membuat scene "MainMenu" (layar judul dengan tombol MAIN, PILIH LEVEL, CARA BERMAIN, KELUAR),
// menyimpannya di Assets/Scenes, dan mendaftarkannya di Build Settings bersama scene game.
// Klik MAIN pada menu akan memuat scene game dan langsung memulai level yang dipilih.
public static class PotionParadoxBuildMainMenu
{
    private const string MenuScenePath = "Assets/Scenes/MainMenu.unity";
    private static readonly Color Cream = new Color(0.98f, 0.92f, 0.78f, 1f);
    private static readonly Color Gold = new Color(1f, 0.82f, 0.30f, 1f);

    [MenuItem("Potion Paradox/Build Main Menu Scene")]
    public static void Build()
    {
        if (TMP_Settings.instance == null || TMP_Settings.defaultFontAsset == null)
        {
            EditorUtility.DisplayDialog("TextMeshPro belum siap",
                "Import dulu lewat: Window > TextMeshPro > Import TMP Essential Resources. Lalu jalankan menu ini lagi.", "OK");
            return;
        }

        Scene current = SceneManager.GetActiveScene();
        string gamePath = current.path;
        if (string.IsNullOrEmpty(gamePath) || gamePath == MenuScenePath)
        {
            EditorUtility.DisplayDialog("Buka scene game dulu",
                "Buka scene game (misalnya SampleScene) dan pastikan sudah tersimpan, lalu jalankan menu ini lagi.", "OK");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        string gameSceneName = System.IO.Path.GetFileNameWithoutExtension(gamePath);

        Sprite roomSprite = FindSprite("room_background", Vector4.zero);
        Sprite backdropSprite = FindSprite("backdrop_void", Vector4.zero);
        Sprite panelSprite = FindSprite("ui_panel", new Vector4(190, 190, 190, 190));
        Sprite buttonSprite = FindSprite("ui_button", new Vector4(55, 55, 55, 55));
        if (roomSprite == null || backdropSprite == null || panelSprite == null || buttonSprite == null)
        {
            EditorUtility.DisplayDialog("Sprite tidak lengkap",
                "Butuh: room_background, backdrop_void, ui_panel, ui_button. Pastikan folder Room, Ambience, dan UI sudah ada di Assets/Sprites.", "OK");
            return;
        }

        AudioClip menuMusic = FindMenuMusic();
        AudioClip clickSfx = FindClip("sfx_click");

        // Scene baru.
        Scene menu = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        GameObject camGo = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
        camGo.tag = "MainCamera";
        Camera cam = camGo.GetComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.04f, 0.04f, 0.07f, 1f);
        cam.orthographic = true;

        new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

        GameObject canvasGo = new GameObject("Canvas_MainMenu", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasGo.layer = LayerMask.NameToLayer("UI");
        Canvas canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;
        RectTransform canvasRt = canvasGo.GetComponent<RectTransform>();

        GameObject controllerGo = new GameObject("MainMenuController");
        MainMenuController controller = controllerGo.AddComponent<MainMenuController>();

        Vector2 center = new Vector2(0.5f, 0.5f);
        Vector2 topCenter = new Vector2(0.5f, 1f);
        Vector2 bottomCenter = new Vector2(0.5f, 0f);

        // Latar: gradasi, ruangan (diredupkan), dan lapisan gelap agar tulisan terbaca.
        RectTransform back = NewRect("Backdrop", canvasRt);
        Stretch(back);
        AddImage(back.gameObject, backdropSprite, false, 1f, false);

        RectTransform room = NewRect("Room", canvasRt);
        Place(room, center, new Vector2(1500f, 1032f), new Vector2(0f, -20f));
        Image roomImg = AddImage(room.gameObject, roomSprite, false, 1f, true);
        roomImg.color = new Color(0.8f, 0.8f, 0.86f, 1f);

        RectTransform dim = NewRect("Dim", canvasRt);
        Stretch(dim);
        dim.gameObject.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.42f);
        dim.GetComponent<Image>().raycastTarget = false;

        // Judul.
        TextMeshProUGUI title = NewText("Judul", canvasRt, "POTION PARADOX", 112f, Gold);
        Place(title.rectTransform, topCenter, new Vector2(1500f, 150f), new Vector2(0f, -70f));
        TextMeshProUGUI subtitle = NewText("Subjudul", canvasRt, "Racik. Kirim. Ulangi waktu.", 40f, Cream);
        Place(subtitle.rectTransform, topCenter, new Vector2(1200f, 60f), new Vector2(0f, -215f));

        // Panel utama.
        RectTransform mainPanel = NewRect("MainPanel", canvasRt);
        Place(mainPanel, center, new Vector2(760f, 640f), new Vector2(0f, -95f));
        AddImage(mainPanel.gameObject, panelSprite, true, 3.5f, true);

        NewButton("Btn_Main", mainPanel, buttonSprite, "MAIN", 50f, topCenter, new Vector2(0f, -95f), new Vector2(480f, 100f), controller, new UnityAction(controller.PlayGame));
        NewButton("Btn_Level", mainPanel, buttonSprite, "PILIH LEVEL", 44f, topCenter, new Vector2(0f, -220f), new Vector2(480f, 100f), controller, new UnityAction(controller.ShowLevels));
        NewButton("Btn_HowTo", mainPanel, buttonSprite, "CARA BERMAIN", 44f, topCenter, new Vector2(0f, -345f), new Vector2(480f, 100f), controller, new UnityAction(controller.ShowHowTo));
        NewButton("Btn_Quit", mainPanel, buttonSprite, "KELUAR", 44f, topCenter, new Vector2(0f, -470f), new Vector2(480f, 100f), controller, new UnityAction(controller.QuitGame));

        // Panel pilih level.
        RectTransform levelPanel = NewRect("LevelPanel", canvasRt);
        Place(levelPanel, center, new Vector2(760f, 640f), new Vector2(0f, -95f));
        AddImage(levelPanel.gameObject, panelSprite, true, 3.5f, true);
        TextMeshProUGUI levelTitle = NewText("Header", levelPanel, "PILIH LEVEL", 54f, Gold);
        Place(levelTitle.rectTransform, topCenter, new Vector2(600f, 80f), new Vector2(0f, -75f));

        string[] levelLabels = { "LEVEL 1 - MUDAH", "LEVEL 2 - SEDANG", "LEVEL 3 - SULIT" };
        for (int i = 0; i < levelLabels.Length; i++)
        {
            Button b = NewButton("Btn_Level" + (i + 1), levelPanel, buttonSprite, levelLabels[i], 40f,
                topCenter, new Vector2(0f, -175f - 115f * i), new Vector2(560f, 95f), controller, null);
            UnityEventTools.AddIntPersistentListener(b.onClick, new UnityAction<int>(controller.StartLevel), i);
        }
        NewButton("Btn_Back", levelPanel, buttonSprite, "KEMBALI", 40f, topCenter, new Vector2(0f, -525f), new Vector2(380f, 85f), controller, new UnityAction(controller.ShowMain));

        // Panel cara bermain.
        RectTransform howPanel = NewRect("HowToPanel", canvasRt);
        Place(howPanel, center, new Vector2(1100f, 720f), new Vector2(0f, -70f));
        AddImage(howPanel.gameObject, panelSprite, true, 3.5f, true);
        TextMeshProUGUI howTitle = NewText("Header", howPanel, "CARA BERMAIN", 52f, Gold);
        Place(howTitle.rectTransform, topCenter, new Vector2(800f, 80f), new Vector2(0f, -70f));
        TextMeshProUGUI howText = NewText("Isi", howPanel,
            "Ambil dua bahan berbeda dari peti, racik di Cauldron, lalu kirim potion yang sesuai pesanan ke meja pesanan sebelum waktu habis.\n\n" +
            "WASD / Panah: bergerak     E: ambil, racik, kirim\n" +
            "R: rewind (ulangi waktu, jatahnya terbatas)     M: bisukan suara\n\n" +
            "Herb + Crystal = Potion Biru\n" +
            "Herb + Jamur = Potion Ungu\n" +
            "Crystal + Jamur = Potion Hijau", 30f, Cream);
        Place(howText.rectTransform, topCenter, new Vector2(960f, 400f), new Vector2(0f, -150f));
        NewButton("Btn_Back", howPanel, buttonSprite, "KEMBALI", 40f, bottomCenter, new Vector2(0f, 70f), new Vector2(380f, 85f), controller, new UnityAction(controller.ShowMain));

        // Tulisan kecil di bawah.
        TextMeshProUGUI footer = NewText("Footer", canvasRt, "Potion Paradox  |  M: bisukan suara", 24f, new Color(0.98f, 0.92f, 0.78f, 0.65f));
        Place(footer.rectTransform, bottomCenter, new Vector2(900f, 40f), new Vector2(0f, 24f));

        // Lapisan hitam untuk fade (paling atas).
        RectTransform fade = NewRect("Fade", canvasRt);
        Stretch(fade);
        Image fadeImg = fade.gameObject.AddComponent<Image>();
        fadeImg.color = new Color(0f, 0f, 0f, 1f);
        fadeImg.raycastTarget = false;

        // Sambungkan ke controller.
        SerializedObject so = new SerializedObject(controller);
        SetString(so, "gameSceneName", gameSceneName);
        SetObject(so, "mainPanel", mainPanel.gameObject);
        SetObject(so, "levelPanel", levelPanel.gameObject);
        SetObject(so, "howToPanel", howPanel.gameObject);
        SetObject(so, "fadeImage", fadeImg);
        SetObject(so, "titleRect", title.rectTransform);
        SetObject(so, "menuMusic", menuMusic);
        SetObject(so, "clickSfx", clickSfx);
        so.ApplyModifiedProperties();

        levelPanel.gameObject.SetActive(false);
        howPanel.gameObject.SetActive(false);
        fadeImg.color = new Color(0f, 0f, 0f, 0f);

        // Simpan scene dan daftarkan di Build Settings (menu paling depan).
        if (!AssetDatabase.IsValidFolder("Assets/Scenes")) AssetDatabase.CreateFolder("Assets", "Scenes");
        EditorSceneManager.SaveScene(menu, MenuScenePath);

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(MenuScenePath, true),
            new EditorBuildSettingsScene(gamePath, true)
        };

        string note = "";
        if (menuMusic == null) note += " Musik menu tidak ditemukan (isi slot Menu Music di MainMenuController).";
        if (clickSfx == null) note += " Suara klik tidak ditemukan (isi slot Click Sfx).";
        Debug.Log("[Potion Paradox] Scene MainMenu dibuat di " + MenuScenePath + " dan didaftarkan di Build Settings bersama '" + gameSceneName + "'." + note
                  + " Tekan Play dari scene MainMenu untuk mencoba alurnya.");
    }

    // ---------- Helper ----------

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

    private static Image AddImage(GameObject go, Sprite sprite, bool sliced, float borderScale, bool raycast)
    {
        Image img = go.AddComponent<Image>();
        img.sprite = sprite;
        img.type = sliced ? Image.Type.Sliced : Image.Type.Simple;
        img.preserveAspect = !sliced;
        img.raycastTarget = raycast;
        if (sliced) img.pixelsPerUnitMultiplier = borderScale;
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

    // Tombol: suara klik dulu, lalu aksi (jika ada).
    private static Button NewButton(string objectName, Transform parent, Sprite sprite, string label, float labelSize,
        Vector2 anchor, Vector2 position, Vector2 size, MainMenuController controller, UnityAction onClick)
    {
        RectTransform rt = NewRect(objectName, parent);
        Place(rt, anchor, size, position);
        Image img = AddImage(rt.gameObject, sprite, true, 2.5f, true);
        Button btn = rt.gameObject.AddComponent<Button>();
        btn.targetGraphic = img;

        ColorBlock colors = btn.colors;
        colors.highlightedColor = new Color(1f, 0.95f, 0.80f, 1f);
        colors.pressedColor = new Color(0.78f, 0.68f, 0.50f, 1f);
        btn.colors = colors;

        TextMeshProUGUI t = NewText("Label", rt, label, labelSize, Cream);
        Stretch(t.rectTransform);

        UnityEventTools.AddPersistentListener(btn.onClick, new UnityAction(controller.PlayClick));
        if (onClick != null) UnityEventTools.AddPersistentListener(btn.onClick, onClick);
        return btn;
    }

    private static void SetObject(SerializedObject so, string field, Object value)
    {
        SerializedProperty p = so.FindProperty(field);
        if (p == null) Debug.LogError("[Potion Paradox] Field '" + field + "' tidak ditemukan di MainMenuController.");
        else p.objectReferenceValue = value;
    }

    private static void SetString(SerializedObject so, string field, string value)
    {
        SerializedProperty p = so.FindProperty(field);
        if (p != null) p.stringValue = value;
    }

    private static Sprite FindSprite(string spriteName, Vector4 border)
    {
        foreach (string guid in AssetDatabase.FindAssets(spriteName + " t:Texture2D"))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (System.IO.Path.GetFileNameWithoutExtension(path) != spriteName) continue;

            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer != null)
            {
                bool changed = false;
                if (importer.textureType != TextureImporterType.Sprite)
                {
                    importer.textureType = TextureImporterType.Sprite;
                    importer.spriteImportMode = SpriteImportMode.Single;
                    changed = true;
                }
                if (border != Vector4.zero && importer.spriteBorder == Vector4.zero)
                {
                    TextureImporterSettings settings = new TextureImporterSettings();
                    importer.ReadTextureSettings(settings);
                    settings.spriteMeshType = SpriteMeshType.FullRect;
                    importer.SetTextureSettings(settings);
                    importer.spriteBorder = border;
                    changed = true;
                }
                if (changed) importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }
        return null;
    }

    // Musik menu: berkas audio yang namanya memuat "menu" (bukan efek suara).
    private static AudioClip FindMenuMusic()
    {
        foreach (string guid in AssetDatabase.FindAssets("t:AudioClip"))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            string name = System.IO.Path.GetFileNameWithoutExtension(path).ToLowerInvariant();
            if (name.StartsWith("sfx_") || name.StartsWith("amb_")) continue;
            if (name.Contains("menu")) return AssetDatabase.LoadAssetAtPath<AudioClip>(path);
        }
        return null;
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
