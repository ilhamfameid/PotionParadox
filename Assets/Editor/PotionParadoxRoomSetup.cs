using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Menu: Potion Paradox > Setup Room
// Memasang latar ruangan isometrik (room_background), mematikan lantai datar lama,
// menata ulang stasiun dan Player di atas lantai ruangan, dan membuat batas jalan mengikuti bentuk lantai.
// Bisa dijalankan berulang kali dengan aman.
public static class PotionParadoxRoomSetup
{
    // Ukuran room_background.png (piksel) dan titik-titik penting di dalamnya (piksel, 0,0 = kiri atas).
    private const float ImgW = 804f;
    private const float ImgH = 553f;

    private const float RoomHeightUnits = 8.4f;   // tinggi ruangan di dunia Unity
    private const float RoomCenterY = 0.7f;       // posisi tengah ruangan (sumbu Y)
    private const float StationScale = 0.75f;     // stasiun dikecilkan agar sepadan dengan ruangan
    private const float StationBaseOffset = 0.85f; // jarak dasar benda ke titik tengah sprite (sebelum diskalakan)
    private const float PlayerFeetOffset = 0.45f;  // collider kaki Player berada 0,45 di bawah titik tengahnya

    // Sudut permukaan lantai pada gambar.
    private static readonly Vector2 FloorBack = new Vector2(403f, 197f);
    private static readonly Vector2 FloorRight = new Vector2(786f, 342f);
    private static readonly Vector2 FloorFront = new Vector2(403f, 547f);
    private static readonly Vector2 FloorLeft = new Vector2(21f, 342f);

    [MenuItem("Potion Paradox/Setup Room")]
    public static void Setup()
    {
        Sprite roomSprite = FindSprite("room_background");
        if (roomSprite == null)
        {
            EditorUtility.DisplayDialog("room_background tidak ditemukan",
                "Masukkan folder Room (berisi room_background.png) ke Assets/Sprites, lalu jalankan menu ini lagi.", "OK");
            return;
        }

        float aspect = roomSprite.bounds.size.x / roomSprite.bounds.size.y;
        if (Mathf.Abs(aspect - ImgW / ImgH) > 0.03f)
        {
            Debug.LogWarning("[Potion Paradox] Rasio room_background berbeda dari 804x553, posisi stasiun mungkin tidak tepat.");
        }

        // 1. Latar ruangan.
        GameObject room = GameObject.Find("RoomBackground");
        if (room == null)
        {
            room = new GameObject("RoomBackground");
            Undo.RegisterCreatedObjectUndo(room, "Setup Room");
        }
        SpriteRenderer roomSr = room.GetComponent<SpriteRenderer>();
        if (roomSr == null) roomSr = room.AddComponent<SpriteRenderer>();
        roomSr.sprite = roomSprite;
        roomSr.sortingOrder = -20;
        float scale = RoomHeightUnits / roomSprite.bounds.size.y;
        room.transform.position = new Vector3(0f, RoomCenterY, 0f);
        room.transform.localScale = new Vector3(scale, scale, 1f);

        // 2. Lantai datar lama dijadikan latar gelap di belakang ruangan (menggantikan area hitam polos).
        GameObject oldFloor = FindRoot("Floor");
        if (oldFloor != null)
        {
            oldFloor.SetActive(true);
            foreach (SpriteRenderer fr in oldFloor.GetComponentsInChildren<SpriteRenderer>(true))
            {
                Undo.RecordObject(fr, "Setup Room");
                fr.color = new Color(0.17f, 0.19f, 0.27f, 1f);
                fr.sortingOrder = -30;
            }
        }

        // 3. Latar kamera gelap supaya sisi kiri-kanan ruangan menyatu.
        Camera cam = Camera.main;
        if (cam != null)
        {
            Undo.RecordObject(cam, "Setup Room");
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.07f, 0.06f, 0.10f, 1f);
            cam.orthographicSize = 4.3f; // lebih dekat agar ruangan memenuhi layar
            cam.transform.position = new Vector3(0f, 0.4f, cam.transform.position.z);
        }

        // 4. Tata ulang stasiun dan Player (titik kaki pada gambar).
        PlaceStation("herb_station", new Vector2(230f, 285f));
        PlaceStation("crystal_station", new Vector2(255f, 410f));
        PlaceStation("Cauldron", new Vector2(403f, 375f));
        PlaceStation("delivery_station", new Vector2(590f, 330f));

        GameObject player = GameObject.Find("Player");
        if (player != null)
        {
            Undo.RecordObject(player.transform, "Setup Room");
            Vector3 feet = ToWorld(new Vector2(403f, 480f));
            player.transform.position = new Vector3(feet.x, feet.y + PlayerFeetOffset, 0f);
        }

        // 5. Batas jalan mengikuti bentuk lantai (sedikit di dalam sudut).
        BuildWalkBounds();

        EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        Debug.Log("[Potion Paradox] Setup Room selesai. Jalankan juga Potion Paradox > Polish Scene bila bayangan atau cahaya stasiun belum terpasang, lalu simpan scene (Ctrl+S).");
    }

    // GameObject.Find tidak menemukan objek yang nonaktif, jadi cari lewat objek akar scene.
    private static GameObject FindRoot(string objectName)
    {
        foreach (GameObject root in UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects())
        {
            if (root.name == objectName) return root;
        }
        return null;
    }

    private static Vector3 ToWorld(Vector2 px)
    {
        float unit = RoomHeightUnits / ImgH;
        return new Vector3((px.x - ImgW * 0.5f) * unit, RoomCenterY - (px.y - ImgH * 0.5f) * unit, 0f);
    }

    private static void PlaceStation(string objectName, Vector2 footPx)
    {
        GameObject go = GameObject.Find(objectName);
        if (go == null)
        {
            Debug.LogWarning("[Potion Paradox] Objek '" + objectName + "' tidak ditemukan, dilewati.");
            return;
        }

        Undo.RecordObject(go.transform, "Setup Room");
        Vector3 foot = ToWorld(footPx);
        go.transform.localScale = new Vector3(StationScale, StationScale, 1f);
        go.transform.position = new Vector3(foot.x, foot.y + StationBaseOffset * StationScale, 0f);
    }

    private static void BuildWalkBounds()
    {
        GameObject old = GameObject.Find("RoomWalkBounds");
        if (old != null) Undo.DestroyObjectImmediate(old);

        GameObject bounds = new GameObject("RoomWalkBounds");
        Undo.RegisterCreatedObjectUndo(bounds, "Setup Room");
        EdgeCollider2D edge = bounds.AddComponent<EdgeCollider2D>();

        Vector2 center = (FloorBack + FloorRight + FloorFront + FloorLeft) * 0.25f;
        Vector2[] corners = { FloorBack, FloorRight, FloorFront, FloorLeft, FloorBack };
        Vector2[] points = new Vector2[corners.Length];
        for (int i = 0; i < corners.Length; i++)
        {
            Vector2 inset = center + (corners[i] - center) * 0.97f;
            Vector3 world = ToWorld(inset);
            points[i] = new Vector2(world.x, world.y);
        }
        edge.points = points;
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
