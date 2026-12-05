using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public bool IsPlaying { get; private set; }

    // Pengaturan satu level. Bisa diubah langsung di Inspector (daftar Levels).
    [System.Serializable]
    public class LevelConfig
    {
        public string levelName = "Level";
        public float loopDuration = 60f;      // waktu per loop (detik)
        public int startingRewinds = 1;       // jatah rewind
        public float timeBonusPerOrder = 0f;  // tambahan waktu tiap pesanan berhasil
        public float wrongPenalty = 5f;       // pengurang waktu jika salah mengirim potion
        public PotionType[] orders = new PotionType[0]; // urutan pesanan yang harus dikirim
        public GameObject[] objectsToShow = new GameObject[0]; // objek yang hanya aktif di level ini

        public LevelConfig() { }

        public LevelConfig(string levelName, float loopDuration, int startingRewinds, float timeBonusPerOrder, float wrongPenalty, PotionType[] orders)
        {
            this.levelName = levelName;
            this.loopDuration = loopDuration;
            this.startingRewinds = startingRewinds;
            this.timeBonusPerOrder = timeBonusPerOrder;
            this.wrongPenalty = wrongPenalty;
            this.orders = orders;
        }
    }

    [Header("Levels")]
    [SerializeField] private LevelConfig[] levels = DefaultLevels();

    [Header("Panels")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject gameplayPanel;
    [SerializeField] private GameObject resultPanel;

    [Header("UI Text")]
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private TMP_Text ordersText;
    [SerializeField] private TMP_Text inventoryText;
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private TMP_Text resultText;
    [SerializeField] private TMP_Text levelText;

    [Header("UI Lainnya")]
    [Tooltip("Tombol LEVEL BERIKUTNYA di layar hasil (hanya muncul jika menang dan masih ada level).")]
    [SerializeField] private GameObject nextLevelButton;

    [Header("References")]
    [SerializeField] private PlayerInventory playerInventory;

    [Header("Testing")]
    [Tooltip("Centang untuk langsung mulai saat Play, tanpa tombol Start. Matikan setelah UI jadi.")]
    [SerializeField] private bool autoStartForTesting = false;

    private const string MainMenuSceneName = "MainMenu";

    private int currentLevel;
    private Color timerBaseColor = Color.white;
    private int lastTickSecond = -1;
    private float timeRemaining;
    private int completedOrders;
    private int rewindsRemaining;

    private LevelConfig Level
    {
        get { return levels[Mathf.Clamp(currentLevel, 0, levels.Length - 1)]; }
    }

    private int TotalOrders
    {
        get { return Level.orders != null && Level.orders.Length > 0 ? Level.orders.Length : 1; }
    }

    private PotionType CurrentOrder
    {
        get
        {
            if (Level.orders == null || Level.orders.Length == 0) return PotionType.Blue;
            return Level.orders[Mathf.Min(completedOrders, Level.orders.Length - 1)];
        }
    }

    // True jika level ini memakai Jamur (ada pesanan Ungu atau Hijau).
    public bool NeedsMushroom
    {
        get
        {
            if (Level.orders == null) return false;
            foreach (PotionType p in Level.orders)
            {
                if (p == PotionType.Purple || p == PotionType.Green) return true;
            }
            return false;
        }
    }

    private static LevelConfig[] DefaultLevels()
    {
        return new LevelConfig[]
        {
            new LevelConfig("Level 1 - Mudah", 90f, 2, 10f, 5f, new PotionType[] { PotionType.Blue, PotionType.Blue }),
            new LevelConfig("Level 2 - Sedang", 80f, 1, 6f, 5f, new PotionType[] { PotionType.Purple, PotionType.Blue, PotionType.Purple }),
            new LevelConfig("Level 3 - Sulit", 75f, 1, 4f, 8f, new PotionType[] { PotionType.Green, PotionType.Purple, PotionType.Blue, PotionType.Green })
        };
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (levels == null || levels.Length == 0) levels = DefaultLevels();

        // Data lama di scene mungkin belum punya daftar pesanan: isi dari bawaan.
        LevelConfig[] defaults = DefaultLevels();
        for (int i = 0; i < levels.Length; i++)
        {
            if (levels[i].orders == null || levels[i].orders.Length == 0)
                levels[i].orders = defaults[Mathf.Min(i, defaults.Length - 1)].orders;
        }
    }

    private void Start()
    {
        if (timerText != null) timerBaseColor = timerText.color;
        currentLevel = 0;
        ResetRunState();
        IsPlaying = false;

        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
        if (gameplayPanel != null) gameplayPanel.SetActive(false);
        if (resultPanel != null) resultPanel.SetActive(false);

        ApplyLevelObjects();

        bool fromMenu = GameSession.PendingLevel >= 0;
        if (!fromMenu) AudioManager.Instance?.PlayMenu();
        SetStatus("Siap meracik potion! Pilih level untuk bermain.");
        UpdateUI();

        if (fromMenu)
        {
            // Datang dari scene menu utama: langsung mulai level yang dipilih.
            int index = GameSession.PendingLevel;
            GameSession.PendingLevel = -1;
            StartLevel(index);
        }
        else if (autoStartForTesting)
        {
            StartGame();
        }
    }

    private void Update()
    {
        if (!IsPlaying) return;

        if (Input.GetKeyDown(KeyCode.R))
        {
            Rewind();
        }

        if (!IsPlaying) return;

        timeRemaining -= Time.deltaTime;
        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            EndGame(false);
        }

        // Peringatan waktu: detak tiap detik pada 10 detik terakhir.
        int second = Mathf.CeilToInt(timeRemaining);
        if (second != lastTickSecond)
        {
            lastTickSecond = second;
            if (second > 0 && second <= 10) AudioManager.Instance?.PlaySfx(Sfx.TimerTick);
        }

        UpdateUI();
    }

    private void ResetRunState()
    {
        completedOrders = 0;
        timeRemaining = Level.loopDuration;
        rewindsRemaining = Level.startingRewinds;
    }

    // Dipanggil tombol MULAI dan tombol pilih level di menu (index 0 = Level 1).
    public void StartLevel(int index)
    {
        currentLevel = Mathf.Clamp(index, 0, levels.Length - 1);
        StartGame();
    }

    public void StartGame()
    {
        ResetRunState();
        IsPlaying = true;

        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
        if (gameplayPanel != null) gameplayPanel.SetActive(true);
        if (resultPanel != null) resultPanel.SetActive(false);

        ApplyLevelObjects();
        if (playerInventory != null) playerInventory.ResetForLoop();

        lastTickSecond = -1;
        AudioManager.Instance?.PlayGameplay();
        AudioManager.Instance?.PlaySfx(Sfx.LevelStart);
        SetStatus(Level.levelName + ": ambil dua bahan, racik di Cauldron, lalu kirim " + TotalOrders + " pesanan!");
        UpdateUI();
    }

    // Mengulang level yang sama.
    public void RestartGame()
    {
        StartGame();
    }

    // Lanjut ke level berikutnya (atau kembali ke menu jika sudah level terakhir).
    public void NextLevel()
    {
        if (currentLevel + 1 < levels.Length)
        {
            currentLevel++;
            StartGame();
        }
        else
        {
            ReturnToMenu();
        }
    }

    public void ReturnToMenu()
    {
        // Jika scene menu utama ada di Build Settings, kembali ke sana.
        if (Application.CanStreamedLevelBeLoaded(MainMenuSceneName))
        {
            SceneManager.LoadScene(MainMenuSceneName);
            return;
        }

        IsPlaying = false;
        currentLevel = 0;
        ResetRunState();

        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
        if (gameplayPanel != null) gameplayPanel.SetActive(false);
        if (resultPanel != null) resultPanel.SetActive(false);

        ApplyLevelObjects();
        if (playerInventory != null) playerInventory.ResetForLoop();
        AudioManager.Instance?.PlayMenu();
        SetStatus("Siap meracik potion! Pilih level untuk bermain.");
        UpdateUI();
    }

    public void Rewind()
    {
        if (!IsPlaying) return;

        if (rewindsRemaining <= 0)
        {
            SetStatus("Kesempatan rewind sudah habis!");
            AudioManager.Instance?.PlaySfx(Sfx.PickupFail);
            return;
        }

        rewindsRemaining--;
        timeRemaining = Level.loopDuration;
        lastTickSecond = -1;
        AudioManager.Instance?.PlaySfx(Sfx.Rewind);

        if (playerInventory != null) playerInventory.ResetForLoop();

        // Pesanan yang sudah selesai tetap tersimpan, tetapi bahan dan potion di tangan di-reset.
        SetStatus("Loop diulang! Pesanan yang selesai tetap tercatat.");
        UpdateUI();
    }

    // Dipanggil DeliveryStation saat pemain mengirim potion.
    public void SubmitPotion(PotionType potion)
    {
        if (!IsPlaying) return;

        PotionType required = CurrentOrder;
        if (potion != required)
        {
            float penalty = Level.wrongPenalty;
            timeRemaining = Mathf.Max(0f, timeRemaining - penalty);
            AudioManager.Instance?.PlaySfx(Sfx.DeliverWrong);
            SetStatus("Pesanan salah! Yang diminta: Potion " + Recipes.PotionName(required) + ". Waktu -" + Mathf.RoundToInt(penalty) + " detik");
            UpdateUI();
            return;
        }

        AudioManager.Instance?.PlaySfx(Sfx.DeliverOk);
        completedOrders++;
        if (completedOrders >= TotalOrders)
        {
            EndGame(true);
            return;
        }

        float bonus = Level.timeBonusPerOrder;
        if (bonus > 0f)
        {
            timeRemaining = Mathf.Min(timeRemaining + bonus, Level.loopDuration);
            SetStatus("Pesanan berhasil! " + completedOrders + "/" + TotalOrders + "  (+" + Mathf.RoundToInt(bonus) + " detik)");
        }
        else
        {
            SetStatus("Pesanan berhasil! " + completedOrders + "/" + TotalOrders);
        }

        UpdateUI();
    }

    // Teks pesanan yang sedang diminta (ditampilkan di bar inventori).
    public string GetOrderHint()
    {
        if (!IsPlaying) return "";

        PotionType order = CurrentOrder;
        return "Pesanan " + (completedOrders + 1) + "/" + TotalOrders + ": " + Recipes.Colored(order) + " = " + Recipes.RecipeText(order);
    }

    // Objek tambahan (stasiun baru, rintangan) hanya aktif di level yang memintanya.
    private void ApplyLevelObjects()
    {
        foreach (LevelConfig config in levels)
        {
            if (config.objectsToShow == null) continue;
            foreach (GameObject go in config.objectsToShow)
            {
                if (go != null) go.SetActive(false);
            }
        }

        if (Level.objectsToShow == null) return;
        foreach (GameObject go in Level.objectsToShow)
        {
            if (go != null) go.SetActive(true);
        }
    }

    private void EndGame(bool won)
    {
        if (!IsPlaying) return;

        IsPlaying = false;
        if (gameplayPanel != null) gameplayPanel.SetActive(false);
        if (resultPanel != null) resultPanel.SetActive(true);

        bool hasNext = won && currentLevel + 1 < levels.Length;
        if (nextLevelButton != null) nextLevelButton.SetActive(hasNext);

        if (resultText != null)
        {
            // Bintang berdasarkan sisa waktu: lebih dari separuh = 3, seperempat = 2, selain itu 1.
            float ratio = Level.loopDuration > 0f ? Mathf.Clamp01(timeRemaining / Level.loopDuration) : 0f;
            int stars = ratio >= 0.5f ? 3 : (ratio >= 0.25f ? 2 : 1);
            string starText = "\nBintang: " + stars + "/3";

            if (!won) resultText.text = "KALAH!\nWaktu habis. Coba lagi!";
            else if (hasNext) resultText.text = "MENANG!\n" + Level.levelName + " selesai!" + starText;
            else resultText.text = "TAMAT!\nSemua level berhasil diselesaikan!" + starText;
        }

        if (won)
        {
            // Level terakhir memakai musik kemenangan penuh; level lain memakai versi pendek.
            if (hasNext) AudioManager.Instance?.PlayVictory();
            else AudioManager.Instance?.PlayFinalVictory();
        }
        else AudioManager.Instance?.PlayDefeat();

        UpdateUI();
    }

    public void SetStatus(string message)
    {
        if (statusText != null) statusText.text = message;
    }

    public void UpdateInventoryUI(string message)
    {
        if (inventoryText != null) inventoryText.text = message;
    }

    private void UpdateUI()
    {
        if (timerText != null)
        {
            timerText.text = "Waktu: " + Mathf.CeilToInt(Mathf.Max(0f, timeRemaining)) + " s";

            // 10 detik terakhir: teks waktu berdenyut merah.
            bool danger = IsPlaying && timeRemaining <= 10f;
            float pulse = danger ? (Mathf.Sin(Time.time * 8f) * 0.5f + 0.5f) : 0f;
            timerText.color = Color.Lerp(timerBaseColor, new Color(1f, 0.30f, 0.25f, 1f), pulse);
        }

        if (ordersText != null)
            ordersText.text = "Pesanan: " + completedOrders + "/" + TotalOrders + "   |   Rewind: " + rewindsRemaining;

        if (levelText != null)
            levelText.text = Level.levelName;

        if (inventoryText != null && playerInventory != null)
            inventoryText.text = playerInventory.GetInventoryText();
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
